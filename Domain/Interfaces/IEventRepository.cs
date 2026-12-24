using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IEventRepository
{
    Task AddAsync(Event ev);
    Task<bool> ExistsAsync(int id);
    Task<Event?> GetAsync(int id);
    Task<Event?> GetForEditAsync(int id);
    Task<Event?> GetDetailsAsync(int id);
    Task<List<T>> ListByOrganizerAsync<T>(int organizerId, Expression<Func<Event, T>> selector);
    Task<(List<T> Items, int Total)> SearchAsync<T>(EventFilter filter, Expression<Func<Event, T>> selector);
    Task AddTicketTypeAsync(TicketType ticketType);
    Task<List<TicketType>> GetTicketTypesAsync(List<int> ids);
    Task<List<TicketType>> GetEventTicketTypesAsync(int eventId);
    Task AddReviewAsync(Review review);
    Task<bool> HasReviewAsync(int eventId, int attendeeId);
    Task<(List<T> Items, int Total)> PageReviewsAsync<T>(int eventId, int page, int size, Expression<Func<Review, T>> selector);
}
