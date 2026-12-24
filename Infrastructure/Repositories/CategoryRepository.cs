using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    public Task<List<T>> ListAsync<T>(Expression<Func<Category, T>> selector)
    {
        return context.Categories.AsNoTracking().OrderBy(x => x.Id).Select(selector).ToListAsync();
    }
    public Task<List<Category>> GetByIdsAsync(List<int> ids) =>
        context.Categories.Where(x => ids.Contains(x.Id)).ToListAsync();
}
