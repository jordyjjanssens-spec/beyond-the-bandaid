using Bandaid.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bandaid.Data;

/// <summary>LedgerMaster 98's database: its own vendor master (deliberately
/// duplicated from VeteranERP — that's how legacy landscapes look), purchase
/// orders and the approval audit trail.</summary>
public class LedgerMasterContext(DbContextOptions<LedgerMasterContext> options) : DbContext(options)
{
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<Approval> Approvals => Set<Approval>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vendor>(e =>
        {
            e.ToTable("vendors");
            e.HasIndex(v => v.VendorCode).IsUnique();
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("orders");
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.HasMany(o => o.Lines).WithOne().HasForeignKey(l => l.OrderId);
        });

        modelBuilder.Entity<OrderLine>(e => e.ToTable("order_lines"));

        modelBuilder.Entity<Approval>(e => e.ToTable("approvals"));
    }
}
