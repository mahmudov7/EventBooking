using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IVenueRepository
{
    Task AddAsync(Venue venue);
    Task<Venue?> GetAsync(int id);
    Task<List<T>> ListAsync<T>(Expression<Func<Venue, T>> selector);
    Task<bool> HasEventsAsync(int id);
    void Remove(Venue venue);
}
