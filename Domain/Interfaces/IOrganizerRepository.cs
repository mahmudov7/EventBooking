using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IOrganizerRepository
{
    Task AddAsync(Organizer organizer);
    Task<bool> ExistsAsync(int id);
    Task<List<T>> ListAsync<T>(Expression<Func<Organizer, T>> selector);
}
