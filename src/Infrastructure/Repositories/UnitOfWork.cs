using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IGenericRepository<Product>? _products;
    private IGenericRepository<User>? _users;
    private IGenericRepository<Item>? _items;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Product> Products => _products ??= new Repository<Product>(_context);
    public IGenericRepository<User> Users => _users ??= new Repository<User>(_context);
    public IGenericRepository<Item> Items => _items ??= new Repository<Item>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
