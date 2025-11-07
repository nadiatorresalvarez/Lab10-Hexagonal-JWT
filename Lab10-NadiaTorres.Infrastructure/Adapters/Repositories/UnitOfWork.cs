using Lab11_NadiaTorres.Application.Interfaces;
using Lab11_NadiaTorres.Infrastructure.Models;

namespace Lab11_NadiaTorres.Infrastructure.Adapters.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly dbContextnLab11 _context;

    public UnitOfWork(dbContextnLab11 context)
    {
        _context = context;
    }

    public IRepository<T> Repository<T>() where T : class
    {
        return new Repository<T>(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}