using LoginBridge.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoginBridge.Api.Persistense
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<LoginProvider> LoginProviders { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasMany(u => u.LoginProviders)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<LoginProvider>()
                .HasIndex(p => new { p.ProviderName, p.ProviderUserId })
                .IsUnique();
        }
    }
}
