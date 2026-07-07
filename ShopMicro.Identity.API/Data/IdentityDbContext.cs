    using Microsoft.EntityFrameworkCore;
    using Microsoft.Identity.Client;
    using ShopMicro.Identity.API.Entities;

    namespace ShopMicro.Identity.API.Data
    {
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(
            DbContextOptions<IdentityDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
    }
}
