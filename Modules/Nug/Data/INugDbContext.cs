using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Modules.Nug.Models;

namespace Modules.Nug.Data;

public interface INugDbContext
{
    DbSet<NugUser> NugUsers { get; set; }
    DbSet<NugStore> NugStores { get; set; }
    DbSet<NugProduct> NugProducts { get; set; }
    DbSet<NugRefreshToken> NugRefreshTokens { get; set; }

    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
