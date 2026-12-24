using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrganizerRepository(ApplicationDbContext context) : IOrganizerRepository
{
    public async Task AddAsync(Organizer organizer) => await context.Organizers.AddAsync(organizer);
    public Task<bool> ExistsAsync(int id) => context.Organizers.AnyAsync(x => x.Id == id);
    public Task<List<T>> ListAsync<T>(Expression<Func<Organizer, T>> selector) =>
        context.Organizers.AsNoTracking().OrderBy(x => x.Id).Select(selector).ToListAsync();
}
