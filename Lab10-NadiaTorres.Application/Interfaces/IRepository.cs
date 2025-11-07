using System.Linq.Expressions;

namespace Lab11_NadiaTorres.Application.Interfaces;

public interface IRepository<T> where T : class
{
    void AddEntity(T entity);
    Task<T?> GetByIdAsync(Guid id);
    Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
}