using Bandaid.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bandaid.Data;

/// <summary>VeteranERP's database: item master, vendor master and the
/// decision-table configuration the clerk works from.</summary>
public class VeteranErpContext(DbContextOptions<VeteranErpContext> options) : DbContext(options)
{
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<VendorItemCode> VendorItemCodes => Set<VendorItemCode>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<TaxCode> TaxCodes => Set<TaxCode>();
    public DbSet<DecisionTableRow> DecisionTableRows => Set<DecisionTableRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vendor>(e =>
        {
            e.ToTable("vendors");
            e.HasIndex(v => v.VendorCode).IsUnique();
        });

        modelBuilder.Entity<Item>(e =>
        {
            e.ToTable("items");
            e.HasKey(i => i.InternalItemNumber);
        });

        modelBuilder.Entity<VendorItemCode>(e =>
        {
            e.ToTable("vendor_item_codes");
            e.HasKey(v => new { v.VendorId, v.Code });
        });

        modelBuilder.Entity<CostCenter>(e =>
        {
            e.ToTable("cost_centers");
            e.HasKey(c => c.Code);
        });

        modelBuilder.Entity<TaxCode>(e =>
        {
            e.ToTable("tax_codes");
            e.HasKey(t => t.Code);
        });

        modelBuilder.Entity<DecisionTableRow>(e =>
        {
            e.ToTable("decision_table_rows");
            e.HasIndex(d => new { d.TableCode, d.RowOrder }).IsUnique();
        });
    }
}
