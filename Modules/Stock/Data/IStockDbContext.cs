using Microsoft.EntityFrameworkCore;
using Modules.Stock.Models;

namespace Modules.Stock.Data;

public interface IStockDbContext
{
    DbSet<StockData> StockDatas { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
