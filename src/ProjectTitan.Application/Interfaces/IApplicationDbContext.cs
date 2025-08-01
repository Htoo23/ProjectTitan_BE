using Microsoft.EntityFrameworkCore;
using ProjectTitan.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectTitan.Application.Interfaces
{
    /// <summary>
    /// Abstraction of the database context used by the application layer.  By
    /// depending on this interface rather than a concrete DbContext, the
    /// application layer can be unit tested using in-memory implementations.
    /// </summary>
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Role> Roles { get; }
        DbSet<Product> Products { get; }
        DbSet<Category> Categories { get; }
        DbSet<InventoryRecord> InventoryRecords { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}