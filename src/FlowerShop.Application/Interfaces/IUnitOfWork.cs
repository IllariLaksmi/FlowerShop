namespace FlowerShop.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Domain.Entities.Product> Products { get; }
    IRepository<Domain.Entities.Category> Categories { get; }
    IRepository<Domain.Entities.Customer> Customers { get; }
    IRepository<Domain.Entities.Order> Orders { get; }
    IRepository<Domain.Entities.OrderItem> OrderItems { get; }
    IRepository<Domain.Entities.Payment> Payments { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
