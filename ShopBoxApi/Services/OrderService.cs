using Microsoft.EntityFrameworkCore;
using ShopBoxApi.Data;
using ShopBoxApi.DTOs;
using ShopBoxApi.Entities;
using ShopBoxApi.Logging;


namespace ShopBoxApi.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ILogService _log;

    public OrderService(AppDbContext db, ILogService log)
    {
        _db = db;
        _log = log;
    }

    public async Task<OrderResponseDTO> CreateOrderAsync(int userId, OrderCreateDTO dto)
    {
        if (dto.Items == null || !dto.Items.Any())
            throw new ArgumentException("Order must contain at least one item");

        // Validate products & stock
        var productIds = dto.Items.Select(i => i.ProductId).Distinct();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();

        foreach (var item in dto.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product == null) throw new Exception($"Product {item.ProductId} not found");
            if (product.Stock < item.Quantity) throw new Exception($"Insufficient stock for {product.Name}");
        }

        var order = new Order { UserId = userId };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(); // ensure order.Id

        var orderItems = dto.Items.Select(i => new OrderItem
        {
            OrderId = order.Id,
            ProductId = i.ProductId,
            Quantity = i.Quantity
        }).ToList();

        _db.OrderItems.AddRange(orderItems);

        // Deduct stock
        foreach (var it in orderItems)
        {
            var product = products.First(p => p.Id == it.ProductId);
            product.Stock -= it.Quantity;
        }

        await _db.SaveChangesAsync();

        _log.Log($"Order created: {order.Id} by user {userId}");

        var responseItems = orderItems.Select(i => new OrderItemDTO(i.ProductId, i.Quantity)).ToList();
        return new OrderResponseDTO(order.Id, order.UserId, order.CreatedAt, responseItems);
    }

    public async Task<IEnumerable<OrderResponseDTO>> GetOrdersByUserAsync(int userId)
    {
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .ToListAsync();

        return orders.Select(o => new OrderResponseDTO(
            o.Id,
            o.UserId,
            o.CreatedAt,
            o.Items.Select(i => new OrderItemDTO(i.ProductId, i.Quantity)).ToList()
        ));
    }
}
