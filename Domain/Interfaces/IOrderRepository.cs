using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetForUpdateAsync(int id);
    Task<List<Order>> GetActiveByEventAsync(int eventId);
    Task<List<Order>> GetPendingBeforeAsync(DateTime limit);
    Task<int> CountActiveTicketsAsync(int attendeeId, int eventId);
    Task<T?> GetAsync<T>(int id, Expression<Func<Order, T>> selector);
    Task<(List<T> Items, int Total)> PageByAttendeeAsync<T>(int attendeeId, int page, int size, Expression<Func<Order, T>> selector);
}
