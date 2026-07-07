using Microsoft.EntityFrameworkCore;
using ShopMicro.Cart.API.Entities;

namespace ShopMicro.Cart.API.Data;

public class CartDbContext : DbContext
{
    public CartDbContext(DbContextOptions<CartDbContext> options)
        : base(options) { }

    public DbSet<CartItem> CartItems => Set<CartItem>();
}