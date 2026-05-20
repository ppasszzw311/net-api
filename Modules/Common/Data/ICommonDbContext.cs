using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Modules.Common.Models;

namespace Modules.Common.Data;

public interface ICommonDbContext
{
    DbSet<WeatherForecast> WeatherForecasts { get; set; }
    DbSet<UserModel> Users { get; set; }
    DbSet<RoleModel> Roles { get; set; }
    DbSet<UserHasRole> UserHasRoles { get; set; }

    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
