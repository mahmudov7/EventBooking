using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<T> InTransactionAsync<T>(Func<Task<T>> action);
}
