using ECommerce.Domain.Entities;

namespace ECommerce.Data;

public interface IOrderRepository
{
    Task<Order?> GetByIdWithItemsForUpdateAsync(int id, CancellationToken cancellationToken);
    Task<Order?> GetByIdWithItemsForReadOnlyAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
