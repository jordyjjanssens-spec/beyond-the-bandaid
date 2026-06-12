using Bandaid.Data;
using Bandaid.Data.Seeding;
using Microsoft.EntityFrameworkCore;

// Idempotent seeder for both legacy databases.
// Usage: dotnet run --project seed/Bandaid.Seeder [-- <data-directory>]
// Default data directory: ./data (created if missing).

var dataDir = args.Length > 0 ? args[0] : "data";
Directory.CreateDirectory(dataDir);

var veteranDbPath = Path.Combine(dataDir, "veteran-erp.db");
var ledgerDbPath = Path.Combine(dataDir, "ledgermaster98.db");

using (var db = new VeteranErpContext(
    new DbContextOptionsBuilder<VeteranErpContext>()
        .UseSqlite($"Data Source={veteranDbPath}").Options))
{
    var result = DatabaseSeeder.SeedVeteranErp(db);
    Console.WriteLine($"VeteranERP      {veteranDbPath}: {result.RowsAdded} row(s) added.");
}

using (var db = new LedgerMasterContext(
    new DbContextOptionsBuilder<LedgerMasterContext>()
        .UseSqlite($"Data Source={ledgerDbPath}").Options))
{
    var result = DatabaseSeeder.SeedLedgerMaster(db);
    Console.WriteLine($"LedgerMaster 98 {ledgerDbPath}: {result.RowsAdded} row(s) added.");
}

Console.WriteLine("Seeding complete (idempotent — safe to run again).");
