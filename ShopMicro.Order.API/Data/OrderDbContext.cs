using Microsoft.EntityFrameworkCore;
using ShopMicro.Order.API.Entities;

namespace ShopMicro.Order.API.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options)
     : base(options) { }

    public DbSet<Orderr> Orders => Set<Orderr>();
    
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

}