using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EventRepository(ApplicationDbContext context) : IEventRepository
{
    public async Task AddAsync(Event ev)
    {
        await context.Events.AddAsync(ev);
    }
    public Task<bool> ExistsAsync(int id)
    {
        return context.Events.AnyAsync(x => x.Id == id);
    }
    public Task<Event?> GetAsync(int id)
    {
        return context.Events.SingleOrDefaultAsync(x => x.Id == id);
    }
    public Task<Event?> GetForEditAsync(int id)
    {
        return context.Events.Include(x => x.Categories).SingleOrDefaultAsync(x => x.Id == id);
    }
    
    public Task<Event?> GetDetailsAsync(int id)
    {
        return context.Events
        .Include(x => x.Venue)
        .Include(x => x.Organizer)
        .Include(x => x.Categories)
        .Include(x => x.TicketTypes)
        .Include(x => x.Reviews).ThenInclude(x => x.Attendee)
        .AsSplitQuery()
        .SingleOrDefaultAsync(x => x.Id == id);
    }

    public Task<List<T>> ListByOrganizerAsync<T>(int organizerId, Expression<Func<Event, T>> selector)
    {
        return context.Events.AsNoTracking().Where(x => x.OrganizerId == organizerId)
            .OrderBy(x => x.StartDate).Select(selector).ToListAsync();
    }
    public async Task<(List<T> Items, int Total)> SearchAsync<T>(EventFilter f, Expression<Func<Event, T>> selector)
    {
        var query = context.Events.AsNoTracking().Where(x => x.Status == EventStatus.Published);

        if (!string.IsNullOrWhiteSpace(f.City))
        {
            var city = f.City.Trim().ToLower();
            query = query.Where(x => x.Venue!.City.ToLower() == city);
        }
        if (f.CategoryId is not null) query = query.Where(x => x.Categories.Any(c => c.Id == f.CategoryId));
        if (f.DateFrom is not null) query = query.Where(x => x.StartDate >= f.DateFrom);
        if (f.DateTo is not null) query = query.Where(x => x.StartDate <= f.DateTo);
        if (f.MaxPrice is not null) query = query.Where(x => x.TicketTypes.Any(t => t.Price <= f.MaxPrice));
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var search = f.Search.Trim().ToLower();
            query = query.Where(x => x.Title.ToLower().Contains(search));
        }

        var total = await query.CountAsync();
        var desc = f.SortDir == "desc";
        var ordered = f.SortBy switch
        {
            "price" => desc
                ? query.OrderByDescending(x => x.TicketTypes.Min(t => (decimal?)t.Price))
                : query.OrderBy(x => x.TicketTypes.Min(t => (decimal?)t.Price)),
            "title" => desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            _ => desc ? query.OrderByDescending(x => x.StartDate) : query.OrderBy(x => x.StartDate)
        };
        var items = await ordered.ThenBy(x => x.Id)
            .Skip((f.Page - 1) * f.PageSize).Take(f.PageSize).Select(selector).ToListAsync();
        return (items, total);
    }

    public async Task AddTicketTypeAsync(TicketType ticketType) => await context.TicketTypes.AddAsync(ticketType);
    public Task<List<TicketType>> GetTicketTypesAsync(List<int> ids) =>
        context.TicketTypes.Include(x => x.Event).Where(x => ids.Contains(x.Id)).ToListAsync();
    public Task<List<TicketType>> GetEventTicketTypesAsync(int eventId) =>
        context.TicketTypes.Where(x => x.EventId == eventId).OrderBy(x => x.Id).ToListAsync();
    public async Task AddReviewAsync(Review review) => await context.Reviews.AddAsync(review);
    public Task<bool> HasReviewAsync(int eventId, int attendeeId) =>
        context.Reviews.AnyAsync(x => x.EventId == eventId && x.AttendeeId == attendeeId);

    public async Task<(List<T> Items, int Total)> PageReviewsAsync<T>(int eventId, int page, int size,
        Expression<Func<Review, T>> selector)
    {
        var query = context.Reviews.AsNoTracking().Where(x => x.EventId == eventId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size).Take(size).Select(selector).ToListAsync();
        return (items, total);
    }
}
