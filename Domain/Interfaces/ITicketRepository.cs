using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetForUpdateAsync(Guid code);
    Task<T?> GetAsync<T>(Guid code, Expression<Func<Ticket, T>> selector);
    Task<List<T>> ListByAttendeeAsync<T>(int attendeeId, Expression<Func<Ticket, T>> selector);
    Task<bool> HasCheckedInAsync(int attendeeId, int eventId);
    Task<List<SalesRow>> SalesByEventAsync(int eventId);
    Task<List<TopEventRow>> TopEventsAsync(int count);
}
