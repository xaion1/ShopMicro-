using Microsoft.EntityFrameworkCore;
using ShopMicro.Cart.API.Data;
using ShopMicro.Cart.API.DTOs;
using ShopMicro.Cart.API.Entities;

namespace ShopMicro.Cart.API.Services;

public class CartService
{
    private readonly CartDbContext _db;

    public CartService(CartDbContext db)
    {
        _db = db;
    }

    public async Task<CartSummaryResponse> GetCartAsync(int userId)
    {
        var items = await _db.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var itemResponses = items.Select(i => new CartItemResponse(
            i.Id, i.ProductId, i.ProductName,
            i.ProductPrice, i.ProductImageUrl,
            i.Quantity, i.ProductPrice * i.Quantity
        )).ToList();

        return new CartSummaryResponse(
            itemResponses,
            itemResponses.Sum(i => i.Quantity),
            itemResponses.Sum(i => i.TotalPrice)
        );
    }

    public async Task<CartItemResponse> AddToCartAsync(int userId, AddToCartRequest request)
    {
       
        var existing = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId
                                   && c.ProductId == request.ProductId);

        if (existing != null)
        {
            existing.Quantity += request.Quantity;
            await _db.SaveChangesAsync();

            return new CartItemResponse(
                existing.Id, existing.ProductId, existing.ProductName,
                existing.ProductPrice, existing.ProductImageUrl,
                existing.Quantity, existing.ProductPrice * existing.Quantity
            );
        }

        var item = new CartItem
        {
            UserId = userId,
            ProductId = request.ProductId,
            ProductName = request.ProductName,
            ProductPrice = request.ProductPrice,
            ProductImageUrl = request.ProductImageUrl,
            Quantity = request.Quantity
        };

        _db.CartItems.Add(item);
        await _db.SaveChangesAsync();

        return new CartItemResponse(
            item.Id, item.ProductId, item.ProductName,
            item.ProductPrice, item.ProductImageUrl,
            item.Quantity, item.ProductPrice * item.Quantity
        );
    }

    public async Task<bool> UpdateQuantityAsync(int userId, int itemId, int quantity)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == itemId && c.UserId == userId);

        if (item == null) return false;

        item.Quantity = quantity;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveItemAsync(int userId, int itemId)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == itemId && c.UserId == userId);

        if (item == null) return false;

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task ClearCartAsync(int userId)
    {
        var items = await _db.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
    }
}