using System.Linq.Expressions;
using Lab11_NadiaTorres.Infrastructure.Models;
using Lab11_NadiaTorres.Application.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Lab11_NadiaTorres.Infrastructure.Adapters.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly dbContextnLab11 _context;

    public Repository(dbContextnLab11 context)
    {
        _context = context;
    }

    public void AddEntity(T entity)
    {
        _context.Set<T>().Add(entity);
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _context.Set<T>().FindAsync(id);
    }
    
    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(predicate);
    }
}