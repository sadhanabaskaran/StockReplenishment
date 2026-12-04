using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using StockReplenishment.Api.Controllers;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Domain;

namespace StockReplenishment.Tests;

/// <summary>
/// Contains unit tests for the stock items controller.
/// Covers database initialization, retrieving, creating,
/// updating, and deleting stock items.
/// </summary>
public class StockItemsControllerTests
{
    // Database context used by the controller tests.
    private AppDbContext _context = null!;

    /// <summary>
    /// Creates a fresh in-memory database before each test.
    /// A unique database name ensures test data isolation.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
    }

    /// <summary>
    /// Disposes the database context after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Verifies that the stock items database collection
    /// is initialized successfully.
    /// </summary>
    [Test]
    public void TestDatabase_ShouldBeCreatedSuccessfully()
    {
        Assert.That(_context.StockItems, Is.Not.Null);
    }

    /// <summary>
    /// Verifies that retrieving all stock items
    /// returns a successful HTTP OK response.
    /// </summary>
    [Test]
    public async Task GetAll_ShouldReturnOkResult()
    {
        // Arrange: Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Act: Retrieve all stock items.
        var result = await controller.GetAll();

        // Assert: Verify that the response is HTTP 200 OK.
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
    }

    /// <summary>
    /// Verifies that retrieving stock items from an empty database
    /// returns an empty collection.
    /// </summary>
    [Test]
    public async Task GetAll_WhenNoItemsExist_ShouldReturnEmptyList()
    {
        // Arrange: Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Act: Retrieve all stock items when none exist.
        var result = await controller.GetAll();

        // Assert: Verify that the response is an OK result.
        var okResult = result as OkObjectResult;

        Assert.That(okResult, Is.Not.Null);

        // Verify that the returned collection contains no records.
        var items = okResult!.Value as System.Collections.IEnumerable;

        Assert.That(items, Is.Not.Null);
        Assert.That(items!.GetEnumerator().MoveNext(), Is.False);
    }

    /// <summary>
    /// Verifies that a stock item with valid information
    /// is successfully created and saved in the database.
    /// </summary>
    [Test]
    public async Task Create_WithValidStockItem_ShouldSaveItem()
    {
        // Arrange: Create and save a stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Prepare valid stock item information.
        var stockItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "M8 Stainless Hex Bolts",
            AvailableQuantity = 500
        };

        // Act: Create the stock item.
        await controller.Create(stockItem);

        // Assert: Retrieve the saved item using its article number.
        var savedItem = await _context.StockItems
            .FirstOrDefaultAsync(x => x.ArticleNumber == "MAT-1001");

        // Verify that the item was saved with the expected quantity.
        Assert.That(savedItem, Is.Not.Null);
        Assert.That(savedItem!.AvailableQuantity, Is.EqualTo(500));
    }

    /// <summary>
    /// Verifies that an existing stock item can be updated
    /// with new description and available quantity values.
    /// </summary>
    [Test]
    public async Task Update_WithValidStockItem_ShouldUpdateItem()
    {
        // Arrange: Create and save a stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Create and save the original stock item.
        var stockItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "Old Description",
            AvailableQuantity = 100
        };

        _context.StockItems.Add(stockItem);
        await _context.SaveChangesAsync();

        // Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Prepare the updated stock item information.
        var updatedItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "Updated Description",
            AvailableQuantity = 250
        };

        // Act: Update the existing stock item using its ID.
        var result = await controller.Update(stockItem.Id, updatedItem);

        // Assert: Verify that the update returns HTTP 200 OK.
        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        // Retrieve the updated item from the database.
        var savedItem = await _context.StockItems.FindAsync(stockItem.Id);

        // Verify that the description and quantity were updated.
        Assert.That(savedItem!.Description, Is.EqualTo("Updated Description"));
        Assert.That(savedItem.AvailableQuantity, Is.EqualTo(250));
    }

    /// <summary>
    /// Verifies that an existing stock item can be deleted
    /// successfully from the database.
    /// </summary>
    [Test]
    public async Task Delete_WithExistingId_ShouldRemoveItem()
    {
        // Arrange: Create and save a stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Create and save the stock item to be deleted.
        var stockItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "M8 Stainless Hex Bolts",
            AvailableQuantity = 500
        };

        _context.StockItems.Add(stockItem);
        await _context.SaveChangesAsync();

        // Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Act: Delete the stock item using its ID.
        var result = await controller.Delete(stockItem.Id);

        // Assert: Verify that the deletion returns HTTP 200 OK.
        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        // Confirm that the deleted item no longer exists in the database.
        var deletedItem = await _context.StockItems.FindAsync(stockItem.Id);

        Assert.That(deletedItem, Is.Null);
    }

    /// <summary>
    /// Verifies that attempting to delete a stock item
    /// with a non-existing ID returns HTTP 404 Not Found.
    /// </summary>
    [Test]
    public async Task Delete_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange: Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Act: Attempt to delete a stock item using an invalid ID.
        var result = await controller.Delete(999);

        // Assert: Verify that the response indicates the item was not found.
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    /// <summary>
    /// Verifies that attempting to update a stock item
    /// with a non-existing ID returns HTTP 404 Not Found.
    /// </summary>
    [Test]
    public async Task Update_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange: Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Prepare updated stock item information.
        var updatedItem = new StockItem
        {
            StockLocationId = 1,
            ArticleNumber = "MAT-1001",
            Description = "Updated Item",
            AvailableQuantity = 200
        };

        // Act: Attempt to update a stock item using an invalid ID.
        var result = await controller.Update(999, updatedItem);

        // Assert: Verify that the response indicates the item was not found.
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    /// <summary>
    /// Verifies that duplicate article numbers cannot be created
    /// within the same stock location.
    /// </summary>
    [Test]
    public async Task Create_WithDuplicateArticleNumber_ShouldReturnBadRequest()
    {
        // Arrange: Create and save a stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Create and save an existing stock item.
        var existingItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "M8 Stainless Hex Bolts",
            AvailableQuantity = 500
        };

        _context.StockItems.Add(existingItem);
        await _context.SaveChangesAsync();

        // Initialize the stock items controller.
        var controller = new StockItemsController(_context);

        // Prepare another item with the same article number and location.
        var duplicateItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "Duplicate Bolts",
            AvailableQuantity = 100
        };

        // Act: Attempt to create the duplicate stock item.
        var result = await controller.Create(duplicateItem);

        // Assert: Verify that the API rejects the duplicate item.
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());

        // Confirm that the duplicate item was not saved.
        Assert.That(
            await _context.StockItems.CountAsync(),
            Is.EqualTo(1));
    }
}