using Bandaid.Data.Entities;

namespace Bandaid.Data.Seeding;

/// <summary>The shared seed set. Both legacy databases are seeded from this
/// single source so Acts 1-3 always face identical master data.
/// Vendor item-code mappings are deliberately incomplete (see remarks on
/// <see cref="VendorItemCodes"/>).</summary>
public static class SeedData
{
    public static IReadOnlyList<Vendor> Vendors =>
    [
        new() { VendorCode = "V-1001", Name = "Bevestigingstechniek De Clercq BV",  Country = "BE", PaymentTerms = "30D" },
        new() { VendorCode = "V-1002", Name = "ElektroGroothandel Maes NV",         Country = "BE", PaymentTerms = "30D" },
        new() { VendorCode = "V-1003", Name = "Van Dijk Industrial Supplies B.V.",  Country = "NL", PaymentTerms = "45D" },
        new() { VendorCode = "V-1004", Name = "Werkzeughaus Brandt GmbH",           Country = "DE", PaymentTerms = "30D" },
        new() { VendorCode = "V-1005", Name = "OfficePoint Belgium BVBA",           Country = "BE", PaymentTerms = "14D" },
    ];

    public static IReadOnlyList<Item> Items =>
    [
        // FAST — fasteners
        new() { InternalItemNumber = "ITM-10001", Description = "Bolt, hex, M8x40, RVS A2",            Category = "FAST", GlAccount = "600100", ContractPrice = 0.18m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-10002", Description = "Bolt, hex, M10x60, RVS A2",           Category = "FAST", GlAccount = "600100", ContractPrice = 0.32m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-10003", Description = "Nut, hex, M8, RVS A2",                Category = "FAST", GlAccount = "600100", ContractPrice = 0.06m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-10004", Description = "Washer, flat, M8, DIN 125",           Category = "FAST", GlAccount = "600100", ContractPrice = 0.02m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-10005", Description = "Threaded rod, M10x1000, 8.8 zinc",    Category = "FAST", GlAccount = "600100", ContractPrice = 2.85m,   Unit = "PCE" },
        // ELEC — electrical
        new() { InternalItemNumber = "ITM-20001", Description = "Cable, XVB 3G2.5, per meter",         Category = "ELEC", GlAccount = "600200", ContractPrice = 1.42m,   Unit = "MTR" },
        new() { InternalItemNumber = "ITM-20002", Description = "Circuit breaker, 2P 16A C-curve",     Category = "ELEC", GlAccount = "600200", ContractPrice = 12.50m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-20003", Description = "LED tube, T8 120cm 18W 4000K",        Category = "ELEC", GlAccount = "600200", ContractPrice = 6.90m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-20004", Description = "Contactor, 3P 25A 230V coil",         Category = "ELEC", GlAccount = "600200", ContractPrice = 28.75m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-20005", Description = "Frequency drive, 2.2kW 400V IP20",    Category = "ELEC", GlAccount = "600200", ContractPrice = 412.00m, Unit = "PCE" },
        // SAFE — safety / PPE
        new() { InternalItemNumber = "ITM-30001", Description = "Safety glasses, clear, anti-fog",     Category = "SAFE", GlAccount = "600300", ContractPrice = 3.20m,   Unit = "PCE" },
        new() { InternalItemNumber = "ITM-30002", Description = "Gloves, nitrile, cut level C, sz 10", Category = "SAFE", GlAccount = "600300", ContractPrice = 4.85m,   Unit = "PAIR" },
        new() { InternalItemNumber = "ITM-30003", Description = "Helmet, industrial, white, EN 397",   Category = "SAFE", GlAccount = "600300", ContractPrice = 11.40m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-30004", Description = "Ear plugs, foam, SNR 37dB, box 200",  Category = "SAFE", GlAccount = "600300", ContractPrice = 21.00m,  Unit = "BOX" },
        // TOOL — tools
        new() { InternalItemNumber = "ITM-40001", Description = "Drill bit set, HSS-G, 1-13mm 25pc",   Category = "TOOL", GlAccount = "600400", ContractPrice = 34.50m,  Unit = "SET" },
        new() { InternalItemNumber = "ITM-40002", Description = "Angle grinder, 125mm 1100W",          Category = "TOOL", GlAccount = "600400", ContractPrice = 89.00m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-40003", Description = "Torque wrench, 1/2 inch, 40-200Nm",   Category = "TOOL", GlAccount = "600400", ContractPrice = 76.30m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-40004", Description = "Workbench, steel, 1500x750, drawer",  Category = "TOOL", GlAccount = "600400", ContractPrice = 638.00m, Unit = "PCE" },
        // OFFC — office supplies
        new() { InternalItemNumber = "ITM-50001", Description = "Copy paper, A4 80g, box 5x500",       Category = "OFFC", GlAccount = "600500", ContractPrice = 24.90m,  Unit = "BOX" },
        new() { InternalItemNumber = "ITM-50002", Description = "Toner cartridge, black, high yield",  Category = "OFFC", GlAccount = "600500", ContractPrice = 84.00m,  Unit = "PCE" },
        new() { InternalItemNumber = "ITM-50003", Description = "Whiteboard marker, asst, box 10",     Category = "OFFC", GlAccount = "600500", ContractPrice = 8.60m,   Unit = "BOX" },
        new() { InternalItemNumber = "ITM-50004", Description = "Ergonomic office chair, black mesh",  Category = "OFFC", GlAccount = "600500", ContractPrice = 289.00m, Unit = "PCE" },
    ];

    /// <summary>Vendor item-code mappings, keyed (vendor code, vendor's item code)
    /// → internal item number. Deliberately incomplete:
    /// ITM-10005, ITM-20004 and ITM-40003 have no mapping at all (description-only
    /// invoice lines → the Act 3 fuzzy-matching hero cases), and most items are
    /// mapped for only one or two vendors.</summary>
    public static IReadOnlyList<(string VendorCode, string Code, string InternalItemNumber)> VendorItemCodes =>
    [
        ("V-1001", "DC-8840",    "ITM-10001"),
        ("V-1001", "DC-1060",    "ITM-10002"),
        ("V-1001", "DC-NM8",     "ITM-10003"),
        ("V-1001", "DC-WF8",     "ITM-10004"),
        ("V-1003", "VD-55812",   "ITM-10001"),
        ("V-1002", "EM-XVB325",  "ITM-20001"),
        ("V-1002", "EM-CB216",   "ITM-20002"),
        ("V-1002", "EM-LT812",   "ITM-20003"),
        ("V-1002", "EM-FD22",    "ITM-20005"),
        ("V-1003", "VD-SG-100",  "ITM-30001"),
        ("V-1003", "VD-GL-NC10", "ITM-30002"),
        ("V-1003", "VD-HM-EN397","ITM-30003"),
        ("V-1003", "VD-EP-200",  "ITM-30004"),
        ("V-1004", "WB-BS25",    "ITM-40001"),
        ("V-1004", "WB-WS125",   "ITM-40002"),
        ("V-1004", "WB-WB1575",  "ITM-40004"),
        ("V-1005", "OP-A4-80",   "ITM-50001"),
        ("V-1005", "OP-TNR-BK",  "ITM-50002"),
        ("V-1005", "OP-WBM-10",  "ITM-50003"),
        ("V-1005", "OP-CHR-ERG", "ITM-50004"),
    ];

    public static IReadOnlyList<CostCenter> CostCenters =>
    [
        new() { Code = "CC-100", Name = "Production" },
        new() { Code = "CC-200", Name = "Maintenance" },
        new() { Code = "CC-300", Name = "Facilities" },
        new() { Code = "CC-400", Name = "Office & Administration" },
    ];

    public static IReadOnlyList<TaxCode> TaxCodes =>
    [
        new() { Code = "V21", Description = "Domestic VAT 21% (BE)",         RatePercent = 21m },
        new() { Code = "V06", Description = "Domestic VAT 6% (BE, reduced)", RatePercent = 6m },
        new() { Code = "ICV", Description = "Intra-community acquisition, 0% + reverse charge", RatePercent = 0m },
    ];

    public static IReadOnlyList<DecisionTableRow> DecisionTableRows =>
    [
        // DT1 — cost center: (item category, ordering department) → cost center.
        new() { TableCode = "DT1", RowOrder = 1, Key1 = "FAST", Key2 = "PROD",  Output = "CC-100" },
        new() { TableCode = "DT1", RowOrder = 2, Key1 = "FAST", Key2 = "MAINT", Output = "CC-200" },
        new() { TableCode = "DT1", RowOrder = 3, Key1 = "ELEC", Key2 = "PROD",  Output = "CC-100" },
        new() { TableCode = "DT1", RowOrder = 4, Key1 = "ELEC", Key2 = "MAINT", Output = "CC-200" },
        new() { TableCode = "DT1", RowOrder = 5, Key1 = "SAFE", Key2 = "*",     Output = "CC-300" },
        new() { TableCode = "DT1", RowOrder = 6, Key1 = "TOOL", Key2 = "MAINT", Output = "CC-200" },
        new() { TableCode = "DT1", RowOrder = 7, Key1 = "TOOL", Key2 = "PROD",  Output = "CC-100" },
        new() { TableCode = "DT1", RowOrder = 8, Key1 = "OFFC", Key2 = "*",     Output = "CC-400" },

        // DT2 — tax code: (item category, vendor country) → tax code.
        new() { TableCode = "DT2", RowOrder = 1, Key1 = "*", Key2 = "BE", Output = "V21" },
        new() { TableCode = "DT2", RowOrder = 2, Key1 = "*", Key2 = "NL", Output = "ICV" },
        new() { TableCode = "DT2", RowOrder = 3, Key1 = "*", Key2 = "DE", Output = "ICV" },

        // DT3 — approval routing, first match wins.
        new() { TableCode = "DT3", RowOrder = 1, MaxLineValue = 500m,  MaxPriceDeviationPct = 2m, Output = "AUTO_APPROVE" },
        new() { TableCode = "DT3", RowOrder = 2, MaxLineValue = 5000m, Output = "TEAM_MANAGER" },
        new() { TableCode = "DT3", RowOrder = 3, MinLineValue = 5000m, Output = "SENIOR_MANAGER" },
        new() { TableCode = "DT3", RowOrder = 4, Output = "EXCEPTION" }, // unknown item / unreadable line
    ];
}
