using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class OrderService(IOrderRepository orders, IEventRepository events, IAttendeeRepository attendees, IUnitOfWork uow) : IOrderService
{
    private const int MaxTicketsPerEvent = 5;
    private static readonly TimeSpan PaymentTime = TimeSpan.FromMinutes(15);

    public async Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderDto dto)
    {
        var result = await uow.InTransactionAsync<ApiResponse<int>>(async () =>
        {
            if (!await attendees.ExistsAsync(dto.AttendeeId)) return new(HttpStatusCode.NotFound, "Attendee not found.");

            var items = dto.Items.GroupBy(i => i.TicketTypeId)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
            var types = await events.GetTicketTypesAsync(items.Keys.ToList());
            if (types.Count != items.Count) return new(HttpStatusCode.NotFound, "Ticket type not found.");

            foreach (var type in types)
            {
                if (type.Event is null || type.Event.Status != EventStatus.Published || type.Event.StartDate <= DateTime.UtcNow)
                    return new(HttpStatusCode.Conflict, "Event is not on sale.");
                if (items[type.Id] > type.Quantity - type.SoldCount)
                    return new(HttpStatusCode.Conflict, $"Not enough tickets: {type.Name}.");
            }

            foreach (var group in types.GroupBy(t => t.EventId))
            {
                var bought = await orders.CountActiveTicketsAsync(dto.AttendeeId, group.Key);
                if (bought + group.Sum(t => items[t.Id]) > MaxTicketsPerEvent)
                    return new(HttpStatusCode.Conflict, "Maximum 5 tickets per event.");
            }

            var now = DateTime.UtcNow;
            var order = new Order { AttendeeId = dto.AttendeeId, Status = OrderStatus.Pending };
            foreach (var type in types)
            {
                for (var i = 0; i < items[type.Id]; i++)
                    order.Tickets.Add(new Ticket
                    {
                        TicketTypeId = type.Id, AttendeeId = dto.AttendeeId,
                        Code = Guid.NewGuid(), Price = type.Price, PurchasedAt = now
                    });
                type.SoldCount += items[type.Id];
            }
            order.TotalAmount = order.Tickets.Sum(t => t.Price);
            await orders.AddAsync(order);
            await uow.SaveChangesAsync();
            return new(HttpStatusCode.Created, "Order created.", order.Id);
        });

        if (result.StatusCode != HttpStatusCode.Created) return new(result.StatusCode, result.Message);
        var created = await orders.GetAsync(result.Data, Mappings.Order);
        return new(HttpStatusCode.Created, result.Message, created!);
    }

    public async Task<ApiResponse<OrderDto>> GetAsync(int id)
    {
        var order = await orders.GetAsync(id, Mappings.Order);
        return order is null
            ? new(HttpStatusCode.NotFound, "Order not found.")
            : new(HttpStatusCode.OK, "Order.", order);
    }

    public Task<ApiResponse<bool>> PayAsync(int id) => uow.InTransactionAsync<ApiResponse<bool>>(async () =>
    {
        var order = await orders.GetForUpdateAsync(id);
        if (order is null) return new(HttpStatusCode.NotFound, "Order not found.");
        if (order.Status != OrderStatus.Pending || order.CreatedAt <= DateTime.UtcNow - PaymentTime)
            return new(HttpStatusCode.Conflict, "Order cannot be paid.");
        if (order.Tickets.Any(t => t.TicketType!.Event!.IsDeleted || t.TicketType.Event.Status != EventStatus.Published))
            return new(HttpStatusCode.Conflict, "Event is not available.");
        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Order paid.", true);
    });

    public Task<ApiResponse<bool>> CancelAsync(int id) => uow.InTransactionAsync<ApiResponse<bool>>(async () =>
    {
        var order = await orders.GetForUpdateAsync(id);
        if (order is null) return new(HttpStatusCode.NotFound, "Order not found.");
        if (order.Status is OrderStatus.Cancelled or OrderStatus.Expired)
            return new(HttpStatusCode.Conflict, "Order is already closed.");
        if (order.Tickets.Any(t => t.IsCheckedIn))
            return new(HttpStatusCode.Conflict, "Ticket is already checked in.");
        order.Release(OrderStatus.Cancelled);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Order cancelled.", true);
    });

    public Task<int> ExpireAsync() => uow.InTransactionAsync<int>(async () =>
    {
        var list = await orders.GetPendingBeforeAsync(DateTime.UtcNow - PaymentTime);
        foreach (var order in list) order.Release(OrderStatus.Expired);
        await uow.SaveChangesAsync();
        return list.Count;
    });
}
