using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<List<T>> ListAsync<T>(Expression<Func<Category, T>> selector);
    Task<List<Category>> GetByIdsAsync(List<int> ids);
}
