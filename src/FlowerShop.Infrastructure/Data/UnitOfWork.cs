using Microsoft.EntityFrameworkCore;
using FlowerShop.Application.Interfaces;
using FlowerShop.Infrastructure.Data;

namespace FlowerShop.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly FlowerShopDbContext _context;
    private readonly Dictionary<Type, object> _repositories;

    public UnitOfWork(FlowerShopDbContext context)
    {
        _context = context;
        _repositories = new Dictionary<Type, object>();
    }

    public IRepository<Domain.Entities.Product> Products => GetRepository<Domain.Entities.Product>();
    public IRepository<Domain.Entities.Category> Categories => GetRepository<Domain.Entities.Category>();
    public IRepository<Domain.Entities.Customer> Customers => GetRepository<Domain.Entities.Customer>();
    public IRepository<Domain.Entities.Order> Orders => GetRepository<Domain.Entities.Order>();
    public IRepository<Domain.Entities.OrderItem> OrderItems => GetRepository<Domain.Entities.OrderItem>();
    public IRepository<Domain.Entities.Payment> Payments => GetRepository<Domain.Entities.Payment>();

    private IRepository<T> GetRepository<T>() where T : class
    {
        var type = typeof(T);
        if (!_repositories.ContainsKey(type))
        {
            _repositories[type] = new Repository<T>(_context);
        }
        return (IRepository<T>)_repositories[type];
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        await _context.Database.CommitTransactionAsync();
    }

    public async Task RollbackTransactionAsync()
    {
        await _context.Database.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
