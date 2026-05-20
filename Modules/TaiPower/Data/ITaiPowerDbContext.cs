using Microsoft.EntityFrameworkCore;
using TaiPowerEntity = Modules.TaiPower.Models.TaiPower;

namespace Modules.TaiPower.Data;

public interface ITaiPowerDbContext
{
    DbSet<TaiPowerEntity> TaiPowers { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

