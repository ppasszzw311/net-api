using Microsoft.EntityFrameworkCore;
using Modules.Common.Data;
using Modules.Common.Models;
using Modules.Nug.Data;
using Modules.Nug.Models;
using Modules.Stock.Data;
using Modules.Stock.Models;
using Modules.TaiPower.Data;
using Modules.TaiPower.Models;

namespace NET_API.Data;

public class ApplicationDbContext : DbContext, ICommonDbContext, IStockDbContext, INugDbContext, ITaiPowerDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<WeatherForecast> WeatherForecasts { get; set; }

    public DbSet<UserModel> Users { get; set; }
    public DbSet<RoleModel> Roles { get; set; }
    public DbSet<UserHasRole> UserHasRoles { get; set; }

    public DbSet<StockData> StockDatas { get; set; }

    public DbSet<NugUser> NugUsers { get; set; }
    public DbSet<NugStore> NugStores { get; set; }
    public DbSet<NugProduct> NugProducts { get; set; }
    public DbSet<NugRefreshToken> NugRefreshTokens { get; set; }

    public DbSet<TaiPower> TaiPowers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NugStore>()
            .HasOne(s => s.Owner)
            .WithMany()
            .HasForeignKey(s => s.OwnerId)
            .HasPrincipalKey(u => u.Id);

        modelBuilder.Entity<NugProduct>()
            .HasOne(p => p.Store)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.StoreId)
            .HasPrincipalKey(s => s.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NugRefreshToken>()
            .HasIndex(t => t.TokenHash)
            .IsUnique();

        modelBuilder.Entity<NugRefreshToken>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .HasPrincipalKey(u => u.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
