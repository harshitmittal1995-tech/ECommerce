using ECommerce.Data;
using ECommerce.Domain.Entities;
using ECommerce.DTOs.Requests;
using ECommerce.DTOs.Responses;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace ECommerce.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<OrderService> _logger;
    private const string CacheKeyPrefix = "order_";

    public OrderService(IOrderRepository repository, IMemoryCache cache, ILogger<OrderService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating order for customer: {CustomerName}", request.CustomerName);

        var order = new Order
        {
            CustomerName = request.CustomerName,
            Status = request.Status,
            OrderDate = DateTime.UtcNow,
            OrderItems = request.OrderItems
                .Select(oi => new OrderItem
                {
                    ProductName = oi.ProductName,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                })
                .ToList()
        };

        await _repository.AddAsync(order, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order created successfully with ID: {OrderId}", order.Id);

        return MapToResponse(order);
    }

    public async Task<OrderResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{CacheKeyPrefix}{id}";

        if (_cache.TryGetValue(cacheKey, out OrderResponse? cachedOrder))
        {
            _logger.LogInformation("Order {OrderId} retrieved from cache", id);
            return cachedOrder;
        }

        _logger.LogInformation("Fetching order {OrderId} from database", id);

        var order = await _repository.GetByIdWithItemsForReadOnlyAsync(id, cancellationToken);

        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found", id);
            return null;
        }

        var response = MapToResponse(order);

        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            SlidingExpiration = TimeSpan.FromMinutes(1)
        };

        _cache.Set(cacheKey, response, options);

        return response;
    }

    public async Task<OrderResponse?> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating order {OrderId}", id);

        var order = await _repository.GetByIdWithItemsForUpdateAsync(id, cancellationToken);

        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found for update", id);
            return null;
        }

        if (request.CustomerName is not null)
        {
            order.CustomerName = request.CustomerName;
        }

        if (request.Status is not null)
        {
            order.Status = request.Status;
        }

        if (request.RowVersion is not null)
        {
            order.RowVersion = request.RowVersion;
        }

        await _repository.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        var cacheKey = $"{CacheKeyPrefix}{id}";
        _cache.Remove(cacheKey);

        _logger.LogInformation("Order {OrderId} updated successfully", id);

        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            OrderDate = order.OrderDate,
            Status = order.Status,
            RowVersion = order.RowVersion,
            TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice),
            OrderItems = order.OrderItems.Select(oi => new OrderItemResponse
            {
                Id = oi.Id,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.Quantity * oi.UnitPrice
            }).ToList()
        };
    }
}
