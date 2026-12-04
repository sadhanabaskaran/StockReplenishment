using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Domain;

namespace StockReplenishment.Api.Data;

/// <summary>
/// Represents the application's database context.
/// Manages database entities and their relationships using Entity Framework Core.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Initializes the database context with the configured database options.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the collection of stock locations.
    /// </summary>
    public DbSet<StockLocation> StockLocations => Set<StockLocation>();

    /// <summary>
    /// Gets the collection of replenishment requests.
    /// </summary>
    public DbSet<ReplenishmentRequest> ReplenishmentRequests
        => Set<ReplenishmentRequest>();

    /// <summary>
    /// Gets the collection of items associated with replenishment requests.
    /// </summary>
    public DbSet<ReplenishmentRequestItem> ReplenishmentRequestItems
        => Set<ReplenishmentRequestItem>();

    /// <summary>
    /// Gets the collection of stock items maintained at different locations.
    /// </summary>
    public DbSet<StockItem> StockItems => Set<StockItem>();

    /// <summary>
    /// Configures entity properties, constraints, indexes, and relationships.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure database entities.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure StockLocation entity.
        modelBuilder.Entity<StockLocation>(entity =>
        {
            // Define the primary key.
            entity.HasKey(x => x.Id);

            // Code is mandatory and limited to 30 characters.
            entity.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(30);

            // Location name is mandatory and limited to 150 characters.
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            // Ensure each stock location has a unique code.
            entity.HasIndex(x => x.Code)
                .IsUnique();
        });

        // Configure ReplenishmentRequest entity.
        modelBuilder.Entity<ReplenishmentRequest>(entity =>
        {
            // Define the primary key.
            entity.HasKey(x => x.Id);

            // Request number is mandatory and limited to 30 characters.
            entity.Property(x => x.RequestNumber)
                .IsRequired()
                .HasMaxLength(30);

            // Ensure each replenishment request has a unique request number.
            entity.HasIndex(x => x.RequestNumber)
                .IsUnique();

            // Store enum values as readable strings instead of integers.
            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(x => x.Priority)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(x => x.ValidationStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            // Limit the validation message and rejection reason lengths.
            entity.Property(x => x.ValidationMessage)
                .HasMaxLength(500);

            entity.Property(x => x.RejectionReason)
                .HasMaxLength(500);

            // Configure the one-to-many relationship between
            // StockLocation and ReplenishmentRequest.
            // Prevent deleting a location that has associated requests.
            entity.HasOne(x => x.StockLocation)
                .WithMany(x => x.Requests)
                .HasForeignKey(x => x.StockLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure the one-to-many relationship between
            // ReplenishmentRequest and ReplenishmentRequestItem.
            // Automatically delete request items when their parent request is deleted.
            entity.HasMany(x => x.Items)
                .WithOne(x => x.ReplenishmentRequest)
                .HasForeignKey(x => x.ReplenishmentRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure ReplenishmentRequestItem entity.
        modelBuilder.Entity<ReplenishmentRequestItem>(entity =>
        {
            // Define the primary key.
            entity.HasKey(x => x.Id);

            // Article number is mandatory and limited to 50 characters.
            entity.Property(x => x.ArticleNumber)
                .IsRequired()
                .HasMaxLength(50);

            // Item description is mandatory and limited to 250 characters.
            entity.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(250);

            // Requested quantity is a mandatory field.
            entity.Property(x => x.RequestedQuantity)
                .IsRequired();
        });

        // Configure StockItem entity.
        modelBuilder.Entity<StockItem>(entity =>
        {
            // Define the primary key.
            entity.HasKey(x => x.Id);

            // Article number is mandatory and limited to 50 characters.
            entity.Property(x => x.ArticleNumber)
                .IsRequired()
                .HasMaxLength(50);

            // Item description is mandatory and limited to 250 characters.
            entity.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(250);

            // Available quantity is a mandatory field.
            entity.Property(x => x.AvailableQuantity)
                .IsRequired();

            // Configure the relationship between StockItem and StockLocation.
            // Prevent deleting a location while stock items are associated with it.
            entity.HasOne(x => x.StockLocation)
                .WithMany()
                .HasForeignKey(x => x.StockLocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}