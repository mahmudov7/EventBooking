using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IAttendeeRepository
{
    Task AddAsync(Attendee attendee);
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task<Attendee?> GetWithProfileAsync(int id);
    Task<(List<T> Items, int Total)> PageAsync<T>(int page, int size, Expression<Func<Attendee, T>> selector);
}
