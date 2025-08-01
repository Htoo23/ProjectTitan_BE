using Microsoft.EntityFrameworkCore;
using ProjectTitan.Domain.Entities;
using ProjectTitan.Application.Interfaces;

namespace ProjectTitan.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework Core DbContext for the Project Titan backend.  It
    /// implements <see cref="IApplicationDbContext"/> to expose DbSet properties to
    /// the application layer.  In a production environment this class would be
    /// configured with connection strings pointing at PostgreSQL.
    /// </summary>
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<InventoryRecord> InventoryRecords => Set<InventoryRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entities
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.UserName).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.SKU).IsUnique();
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                // Many-to-many between products and categories is configured via a
                // join table.  EF Core handles this automatically when using
                // ICollection<Category>.
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(c => c.ParentCategory)
                      .WithMany(c => c.Children)
                      .HasForeignKey(c => c.ParentCategoryId);
            });

            // Seed initial roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = RoleType.Administrator },
                new Role { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = RoleType.Manager },
                new Role { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = RoleType.Staff }
            );
        }
    }
}