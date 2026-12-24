using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TicketRepository(ApplicationDbContext context) : ITicketRepository
{
    public Task<Ticket?> GetForUpdateAsync(Guid code)
    {
        return context.Tickets.IgnoreQueryFilters()
        .Include(x => x.Order)
        .Include(x => x.TicketType).ThenInclude(x => x!.Event)
        .SingleOrDefaultAsync(x => x.Code == code);
    }

    public Task<T?> GetAsync<T>(Guid code, Expression<Func<Ticket, T>> selector)
    {
        return context.Tickets
        .IgnoreQueryFilters().AsNoTracking().Where(x => x.Code == code).Select(selector).SingleOrDefaultAsync();
    }

    public Task<List<T>> ListByAttendeeAsync<T>(int attendeeId, Expression<Func<Ticket, T>> selector)
    {
        return context.Tickets
        .IgnoreQueryFilters().AsNoTracking().Where(x => x.AttendeeId == attendeeId)
        .OrderByDescending(x => x.PurchasedAt).Select(selector).ToListAsync();
    }

    public Task<bool> HasCheckedInAsync(int attendeeId, int eventId)
    {
        return context.Tickets
        .AnyAsync(x => x.AttendeeId == attendeeId && x.IsCheckedIn && x.TicketType!.EventId == eventId);
    }

    public Task<List<SalesRow>> SalesByEventAsync(int eventId) => context.Tickets
        .Where(x => x.TicketType!.EventId == eventId && x.Order!.Status == OrderStatus.Paid)
        .GroupBy(x => x.TicketTypeId)
        .Select(g => new SalesRow
        {
            TicketTypeId = g.Key,
            Sold = g.Count(),
            Revenue = g.Sum(x => x.Price),
            CheckedIn = g.Count(x => x.IsCheckedIn)
        })
        .ToListAsync();

    public Task<List<TopEventRow>> TopEventsAsync(int count) => context.Tickets
        .Where(x => x.Order!.Status == OrderStatus.Paid && !x.TicketType!.Event!.IsDeleted)
        .GroupBy(x => new { x.TicketType!.EventId, x.TicketType.Event!.Title })
        .OrderByDescending(g => g.Sum(x => x.Price))
        .Take(count)
        .Select(g => new TopEventRow
        {
            EventId = g.Key.EventId,
            Title = g.Key.Title,
            Revenue = g.Sum(x => x.Price),
            Sold = g.Count()
        })
        .ToListAsync();
}
