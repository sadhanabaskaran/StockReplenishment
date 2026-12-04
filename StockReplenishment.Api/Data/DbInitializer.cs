using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Domain;
using StockReplenishment.Api.Domain.Enums;

namespace StockReplenishment.Api.Data;

/// <summary>
/// Initializes the database with default stock locations, stock items,
/// and a sample replenishment request.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Seeds the database with initial data if stock locations do not already exist.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public static async Task SeedAsync(AppDbContext context)
    {
        // Check whether stock locations already exist to avoid duplicate seed data.
        if (await context.StockLocations.AnyAsync())
            return;

        // Create the default stock locations used in the replenishment system.
        var locations = new List<StockLocation>
        {
            new() { Code = "LINE-A1", Name = "Assembly Line" },
            new() { Code = "WELD-C1", Name = "Welding & Fabrication" },
            new() { Code = "CNC-D4", Name = "CNC Machining" },
            new() { Code = "LINE-B2", Name = "Packaging & Dispatch" }
        };

        // Save locations first to generate their database IDs.
        context.StockLocations.AddRange(locations);
        await context.SaveChangesAsync();

        // Create sample stock items and associate each item with its stock location.
        var materials = new List<StockItem>
        {
            // Assembly Line - LINE-A1
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1001", Description = "M8 Stainless Hex Bolts (Box of 100)", AvailableQuantity = 500 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1002", Description = "M8 Nylon-Insert Lock Nuts (Box of 100)", AvailableQuantity = 300 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1015", Description = "M8 Flat Washers Zinc-Plated (Box of 200)", AvailableQuantity = 400 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1042", Description = "Industrial Threadlocker 243 (50ml Bottle)", AvailableQuantity = 150 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1088", Description = "24V DC Proximity Sensor M12 Inductive", AvailableQuantity = 100 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1104", Description = "Shielded Control Cable 4-Core (50m Spool)", AvailableQuantity = 200 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1120", Description = "Heat-Shrink Tubing Assortment Kit (Black)", AvailableQuantity = 250 },
            new() { StockLocationId = locations[0].Id, ArticleNumber = "MAT-1155", Description = "Nitrile Coated Assembly Gloves (Box of 50 Pairs)", AvailableQuantity = 180 },

            // Welding & Fabrication - WELD-C1
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-309", Description = "ER70S-6 Mild Steel Welding Wire Spool (15kg)", AvailableQuantity = 100 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-315", Description = "ER308L Stainless Welding Wire Spool (15kg)", AvailableQuantity = 80 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-410", Description = "Argon/CO2 Shielding Gas Cylinder (50L)", AvailableQuantity = 60 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-422", Description = "Copper Contact Tips 1.0mm M6 (Pack of 25)", AvailableQuantity = 200 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-430", Description = "Conical Gas Nozzle for MIG Torch (Pack of 5)", AvailableQuantity = 120 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-455", Description = "Anti-Spatter Welding Spray (400ml Aerosol)", AvailableQuantity = 150 },
            new() { StockLocationId = locations[1].Id, ArticleNumber = "WLD-480", Description = "Flap Grinding Disc 115mm 60-Grit (Pack of 10)", AvailableQuantity = 250 },

            // CNC Machining - CNC-D4
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-501", Description = "Solid Carbide End Mill 10mm 4-Flute", AvailableQuantity = 100 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-508", Description = "Solid Carbide Ball Nose Mill 6mm", AvailableQuantity = 80 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-524", Description = "Indexable Turning Inserts CNMG 120408 (Box of 10)", AvailableQuantity = 120 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-540", Description = "HSS Twist Drill Bit Set 1mm–13mm", AvailableQuantity = 90 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-612", Description = "ER32 Precision Spring Collet 10mm", AvailableQuantity = 150 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-720", Description = "Synthetic Cutting Fluid Concentrate (20L Drum)", AvailableQuantity = 70 },
            new() { StockLocationId = locations[2].Id, ArticleNumber = "CNC-735", Description = "Way Slideway Lubricant ISO VG 68 (5L Can)", AvailableQuantity = 100 },

            // Packaging & Dispatch - LINE-B2
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-110", Description = "Pallet Stretch Wrap Film 500mm (Roll of 4)", AvailableQuantity = 200 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-205", Description = "Heavy-Duty Polypropylene Strapping Roll (12mm x 2000m)", AvailableQuantity = 150 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-218", Description = "Galvanized Strapping Seals 12mm (Box of 1000)", AvailableQuantity = 180 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-402", Description = "Thermal Barcode Shipping Labels 100x150mm (Roll of 1000)", AvailableQuantity = 250 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-415", Description = "Thermal Transfer Wax-Resin Ribbon 110mm x 300m", AvailableQuantity = 120 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-882", Description = "Heavy-Duty Double-Wall Corrugated Cartons (50-Pack)", AvailableQuantity = 300 },
            new() { StockLocationId = locations[3].Id, ArticleNumber = "PKG-901", Description = "Kraft Gummed Reinforced Packaging Tape (72mm x 150m)", AvailableQuantity = 200 }
        };

        // Add all sample stock items to the database.
        context.StockItems.AddRange(materials);
        await context.SaveChangesAsync();

        // Create a sample draft replenishment request for demonstration purposes.
        var request = new ReplenishmentRequest
        {
            RequestNumber = "REQ-SEED001",
            StockLocationId = locations[0].Id,
            Priority = RequestPriority.Normal,
            Status = RequestStatus.Draft,
            ValidationStatus = ValidationStatus.NotStarted,
            CreatedAt = DateTime.UtcNow,

            // Add the requested stock items to the sample request.
            Items = new List<ReplenishmentRequestItem>
            {
                new()
                {
                    ArticleNumber = "MAT-1001",
                    Description = "M8 Stainless Hex Bolts (Box of 100)",
                    RequestedQuantity = 100
                }
            }
        };

        // Save the sample replenishment request and its associated items.
        context.ReplenishmentRequests.Add(request);
        await context.SaveChangesAsync();
    }
}