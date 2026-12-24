using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class TicketService(ITicketRepository tickets, IUnitOfWork uow) : ITicketService
{
    public async Task<ApiResponse<TicketDto>> GetAsync(Guid code)
    {
        var ticket = await tickets.GetAsync(code, Mappings.Ticket);
        return ticket is null
            ? new(HttpStatusCode.NotFound, "Ticket not found.")
            : new(HttpStatusCode.OK, "Ticket.", ticket);
    }

    public Task<ApiResponse<bool>> CheckInAsync(Guid code) => uow.InTransactionAsync<ApiResponse<bool>>(async () =>
    {
        var t = await tickets.GetForUpdateAsync(code);
        if (t is null) return new(HttpStatusCode.NotFound, "Ticket not found.");
        var ev = t.TicketType!.Event!;
        if (t.Order!.Status != OrderStatus.Paid) return new(HttpStatusCode.Conflict, "Ticket is not paid.");
        if (ev.IsDeleted || ev.Status == EventStatus.Cancelled) return new(HttpStatusCode.Conflict, "Event is not available.");
        if (t.IsCheckedIn) return new(HttpStatusCode.Conflict, "Already checked in.");
        if (DateTime.UtcNow < ev.StartDate.AddHours(-2)) return new(HttpStatusCode.Conflict, "Too early for check-in.");
        t.IsCheckedIn = true;
        t.CheckedInAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Checked in.", true);
    });
}
