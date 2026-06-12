using Microsoft.EntityFrameworkCore;

namespace Bandaid.Data.Seeding;

/// <summary>Idempotent seeding: inserts what is missing (matched on natural
/// keys), never duplicates, never deletes. Safe to run any number of times.</summary>
public static class DatabaseSeeder
{
    public static SeedResult SeedVeteranErp(VeteranErpContext db)
    {
        db.Database.EnsureCreated();
        var added = 0;

        added += AddVendors(db.Vendors, db);

        foreach (var item in SeedData.Items)
            if (!db.Items.Any(i => i.InternalItemNumber == item.InternalItemNumber))
            {
                db.Items.Add(item);
                added++;
            }
        db.SaveChanges();

        var vendorIdByCode = db.Vendors.ToDictionary(v => v.VendorCode, v => v.Id);
        foreach (var (vendorCode, code, internalItemNumber) in SeedData.VendorItemCodes)
        {
            var vendorId = vendorIdByCode[vendorCode];
            if (!db.VendorItemCodes.Any(m => m.VendorId == vendorId && m.Code == code))
            {
                db.VendorItemCodes.Add(new() { VendorId = vendorId, Code = code, InternalItemNumber = internalItemNumber });
                added++;
            }
        }

        foreach (var cc in SeedData.CostCenters)
            if (!db.CostCenters.Any(c => c.Code == cc.Code))
            {
                db.CostCenters.Add(cc);
                added++;
            }

        foreach (var tc in SeedData.TaxCodes)
            if (!db.TaxCodes.Any(t => t.Code == tc.Code))
            {
                db.TaxCodes.Add(tc);
                added++;
            }

        foreach (var row in SeedData.DecisionTableRows)
            if (!db.DecisionTableRows.Any(d => d.TableCode == row.TableCode && d.RowOrder == row.RowOrder))
            {
                db.DecisionTableRows.Add(row);
                added++;
            }

        db.SaveChanges();
        return new SeedResult(added);
    }

    public static SeedResult SeedLedgerMaster(LedgerMasterContext db)
    {
        db.Database.EnsureCreated();
        // LedgerMaster starts with only its own copy of the vendor master;
        // orders and approvals are created by using the system.
        var added = AddVendors(db.Vendors, db);
        return new SeedResult(added);
    }

    private static int AddVendors(DbSet<Entities.Vendor> vendors, DbContext db)
    {
        var added = 0;
        foreach (var vendor in SeedData.Vendors)
            if (!vendors.Any(v => v.VendorCode == vendor.VendorCode))
            {
                // New instance per context: entities must not be shared across DbContexts.
                vendors.Add(new()
                {
                    VendorCode = vendor.VendorCode,
                    Name = vendor.Name,
                    Country = vendor.Country,
                    PaymentTerms = vendor.PaymentTerms,
                });
                added++;
            }
        db.SaveChanges();
        return added;
    }
}

public readonly record struct SeedResult(int RowsAdded);
