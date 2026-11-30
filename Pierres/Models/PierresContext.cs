using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Pierres.Models
{
  public class PierresContext : IdentityDbContext<ApplicationUser>
  
  {
    public DbSet<Treat> Treats => Set<Treat>();
    public DbSet<Flavor> Flavors => Set<Flavor>();
    public DbSet<TreatFlavor> TreatFlavor => Set<TreatFlavor>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<BakeryOrder> BakeryOrders => Set<BakeryOrder>();
    public DbSet<BakeryOrderItem> BakeryOrderItems => Set<BakeryOrderItem>();

    public PierresContext(DbContextOptions<PierresContext> options) : base(options){ }

    protected override void OnModelCreating(ModelBuilder builder)
    {
      base.OnModelCreating(builder);
      builder.Entity<CartItem>().HasIndex(item => new { item.UserId, item.TreatId }).IsUnique();
      builder.Entity<TreatFlavor>()
        .HasIndex(join => new { join.TreatId, join.FlavorId })
        .IsUnique();
    }
  }
}
