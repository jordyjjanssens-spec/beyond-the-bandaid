using Bandaid.Data;
using Bandaid.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bandaid.Data.Tests;

public class DatabaseSeederTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"bandaid-test-{Guid.NewGuid():N}.db");

    private VeteranErpContext CreateVeteranErpContext() => new(
        new DbContextOptionsBuilder<VeteranErpContext>()
            .UseSqlite($"Data Source={_dbPath}").Options);

    [Fact]
    public void Seeding_populates_all_master_data()
    {
        using var db = CreateVeteranErpContext();
        DatabaseSeeder.SeedVeteranErp(db);

        Assert.Equal(SeedData.Vendors.Count, db.Vendors.Count());
        Assert.Equal(SeedData.Items.Count, db.Items.Count());
        Assert.Equal(SeedData.VendorItemCodes.Count, db.VendorItemCodes.Count());
        Assert.Equal(SeedData.CostCenters.Count, db.CostCenters.Count());
        Assert.Equal(SeedData.TaxCodes.Count, db.TaxCodes.Count());
        Assert.Equal(SeedData.DecisionTableRows.Count, db.DecisionTableRows.Count());
    }

    [Fact]
    public void Seeding_twice_adds_nothing_the_second_time()
    {
        using (var db = CreateVeteranErpContext())
        {
            var first = DatabaseSeeder.SeedVeteranErp(db);
            Assert.True(first.RowsAdded > 0);
        }

        using (var db = CreateVeteranErpContext())
        {
            var second = DatabaseSeeder.SeedVeteranErp(db);
            Assert.Equal(0, second.RowsAdded);
        }
    }

    [Fact]
    public void Some_items_have_no_vendor_item_code_mapping()
    {
        // The gap is deliberate: these are the Act 3 fuzzy-matching cases.
        using var db = CreateVeteranErpContext();
        DatabaseSeeder.SeedVeteranErp(db);

        var mappedItems = db.VendorItemCodes.Select(m => m.InternalItemNumber).Distinct().ToList();
        var unmapped = db.Items.Where(i => !mappedItems.Contains(i.InternalItemNumber)).ToList();

        Assert.NotEmpty(unmapped);
        Assert.Contains(unmapped, i => i.InternalItemNumber == "ITM-40003");
    }

    [Fact]
    public void Dt3_has_a_catch_all_exception_row()
    {
        using var db = CreateVeteranErpContext();
        DatabaseSeeder.SeedVeteranErp(db);

        var lastRow = db.DecisionTableRows
            .Where(r => r.TableCode == "DT3")
            .OrderByDescending(r => r.RowOrder)
            .First();

        Assert.Equal("EXCEPTION", lastRow.Output);
        Assert.Null(lastRow.MinLineValue);
        Assert.Null(lastRow.MaxLineValue);
    }

    public void Dispose()
    {
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }
}
