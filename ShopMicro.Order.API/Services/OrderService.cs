using MassTransit;
using Microsoft.EntityFrameworkCore;
using ShopMicro.Order.API.Data;
using ShopMicro.Order.API.DTOs;
using ShopMicro.Order.API.Entities;
using ShopMicro.Order.API.Events;

namespace ShopMicro.Order.API.Services;

public class OrderService
{
    private readonly OrderDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderService(OrderDbContext db, IPublishEndpoint publishEndpoint)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<OrderResponse> CreateOrderAsync(int userId, string userEmail, CreateOrderRequest request)
    {
        var order = new Orderr
        {
            UserId = userId,
            UserEmail = userEmail,
            ShippingAddress = request.ShippingAddress,
            TotalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity),
            Items = request.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _publishEndpoint.Publish(new OrderCreatedEvent
        {
            OrderId = order.Id,
            UserId = order.UserId,
            UserEmail = order.UserEmail,
            TotalAmount = order.TotalAmount,
            OrderDate = order.OrderDate,
            Items = order.Items.Select(i => new OrderCreatedEventItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        });

        return MapToResponse(order);
    }

    public async Task<List<OrderResponse>> GetMyOrdersAsync(int userId)
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(int orderId, int userId)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        return order == null ? null : MapToResponse(order);
    }

    public async Task<bool> UpdateStatusAsync(int orderId, string status)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order == null) return false;

        order.Status = status;
        await _db.SaveChangesAsync();
        return true;
    }

    private static OrderResponse MapToResponse(Orderr order) => new(
        order.Id,
        order.Status,
        order.TotalAmount,
        order.ShippingAddress,
        order.OrderDate,
        order.Items.Select(i => new OrderItemResponse(
            i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.TotalPrice
        )).ToList()
    );
}