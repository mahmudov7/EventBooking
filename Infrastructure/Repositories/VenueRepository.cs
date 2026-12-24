using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VenueRepository(ApplicationDbContext context) : IVenueRepository
{
    public async Task AddAsync(Venue venue)
    {
        await context.Venues.AddAsync(venue);
    }
    public Task<Venue?> GetAsync(int id)
    {
        return context.Venues.SingleOrDefaultAsync(x => x.Id == id);
    }
    public Task<List<T>> ListAsync<T>(Expression<Func<Venue, T>> selector)
    {
        return context.Venues.AsNoTracking().OrderBy(x => x.Id).Select(selector).ToListAsync();
    }
    public Task<bool> HasEventsAsync(int id)
    {
        return context.Events.IgnoreQueryFilters().AnyAsync(x => x.VenueId == id);
    }
    public void Remove(Venue venue)
    {
        context.Venues.Remove(venue);
    }
}
