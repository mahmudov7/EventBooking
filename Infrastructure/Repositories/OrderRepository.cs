using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrderRepository(ApplicationDbContext context) : IOrderRepository
{
    private IQueryable<Order> WithTickets => context.Orders.IgnoreQueryFilters()
        .Include(x => x.Tickets).ThenInclude(x => x.TicketType).ThenInclude(x => x!.Event);

    public async Task AddAsync(Order order)
    {
        await context.Orders.AddAsync(order);
    }
    public Task<Order?> GetForUpdateAsync(int id)
    {
        return WithTickets.SingleOrDefaultAsync(x => x.Id == id);
    }

    public Task<List<Order>> GetActiveByEventAsync(int eventId)
    {
        return WithTickets
        .Where(x => (x.Status == OrderStatus.Pending || x.Status == OrderStatus.Paid)
            && x.Tickets.Any(t => t.TicketType!.EventId == eventId))
        .ToListAsync();
    }

    public Task<List<Order>> GetPendingBeforeAsync(DateTime limit)
    {
        return WithTickets
        .Where(x => x.Status == OrderStatus.Pending && x.CreatedAt <= limit).ToListAsync();
    }
    public Task<int> CountActiveTicketsAsync(int attendeeId, int eventId)
    {
        return context.Tickets
        .CountAsync(x => x.AttendeeId == attendeeId && x.TicketType!.EventId == eventId
            && (x.Order!.Status == OrderStatus.Pending || x.Order.Status == OrderStatus.Paid));
    }

    public Task<T?> GetAsync<T>(int id, Expression<Func<Order, T>> selector)
    {
        return context.Orders
        .IgnoreQueryFilters().AsNoTracking().Where(x => x.Id == id).Select(selector).SingleOrDefaultAsync();
    }

    public async Task<(List<T> Items, int Total)> PageByAttendeeAsync<T>(int attendeeId, int page, int size,
        Expression<Func<Order, T>> selector)
    {
        var query = context.Orders.IgnoreQueryFilters().AsNoTracking().Where(x => x.AttendeeId == attendeeId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size).Take(size).Select(selector).ToListAsync();
        return (items, total);
    }
}
