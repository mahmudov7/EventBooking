using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AttendeeRepository(ApplicationDbContext context) : IAttendeeRepository
{
    public async Task AddAsync(Attendee attendee) => await context.Attendees.AddAsync(attendee);
    public Task<bool> ExistsAsync(int id) => context.Attendees.AnyAsync(x => x.Id == id);
    public Task<bool> EmailExistsAsync(string email) => context.Attendees.AnyAsync(x => x.Email == email);
    public Task<Attendee?> GetWithProfileAsync(int id) =>
        context.Attendees.Include(x => x.Profile).SingleOrDefaultAsync(x => x.Id == id);

    public async Task<(List<T> Items, int Total)> PageAsync<T>(int page, int size, Expression<Func<Attendee, T>> selector)
    {
        var total = await context.Attendees.CountAsync();
        var items = await context.Attendees.AsNoTracking().OrderBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).Select(selector).ToListAsync();
        return (items, total);
    }
}
