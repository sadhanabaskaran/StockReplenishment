using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Domain;

namespace StockReplenishment.Api.Controllers;

/// <summary>
/// Provides API endpoints for creating, retrieving,
/// updating, and deleting stock items.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StockItemsController : ControllerBase
{
    // Database context used to access stock items and stock locations.
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes the controller with the application database context.
    /// </summary>
    /// <param name="context">The database context injected through dependency injection.</param>
    public StockItemsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new stock item after validating its location,
    /// available quantity, and article number uniqueness.
    /// </summary>
    /// <param name="stockItem">The stock item details to create.</param>
    /// <returns>
    /// An appropriate HTTP response indicating whether the stock item was created.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Create(StockItem stockItem)
    {
        // Validate the incoming stock item model.
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check whether the specified stock location exists.
        var locationExists = await _context.StockLocations
            .AnyAsync(x => x.Id == stockItem.StockLocationId);

        if (!locationExists)
            return BadRequest("Invalid stock location.");

        // Ensure that the available stock quantity is not negative.
        if (stockItem.AvailableQuantity < 0)
            return BadRequest("Available quantity cannot be negative.");

        // Prevent duplicate article numbers within the same stock location.
        var itemExists = await _context.StockItems
            .AnyAsync(x =>
                x.StockLocationId == stockItem.StockLocationId &&
                x.ArticleNumber == stockItem.ArticleNumber);

        if (itemExists)
            return BadRequest("This article already exists in this stock location.");

        // Add the validated stock item to the database context.
        _context.StockItems.Add(stockItem);

        // Persist the new stock item in the database.
        await _context.SaveChangesAsync();

        return Ok("Stock item created successfully.");
    }

    /// <summary>
    /// Retrieves all stock items with their location IDs,
    /// article numbers, descriptions, and available quantities.
    /// </summary>
    /// <returns>A list of stock items in an HTTP OK response.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Select only the stock item fields required by the client.
        var stockItems = await _context.StockItems
            .Select(x => new
            {
                x.Id,
                x.StockLocationId,
                x.ArticleNumber,
                x.Description,
                x.AvailableQuantity
            })
            .ToListAsync();

        return Ok(stockItems);
    }

    /// <summary>
    /// Updates an existing stock item after validating
    /// its location, quantity, and article number uniqueness.
    /// </summary>
    /// <param name="id">The unique ID of the stock item to update.</param>
    /// <param name="updatedItem">The updated stock item information.</param>
    /// <returns>
    /// An appropriate HTTP response indicating whether the update was successful.
    /// </returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, StockItem updatedItem)
    {
        // Retrieve the existing stock item using its ID.
        var stockItem = await _context.StockItems
            .FirstOrDefaultAsync(x => x.Id == id);

        // Return Not Found when the requested stock item does not exist.
        if (stockItem == null)
            return NotFound("Stock item not found.");

        // Validate the incoming updated stock item model.
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Verify that the updated stock location exists.
        var locationExists = await _context.StockLocations
            .AnyAsync(x => x.Id == updatedItem.StockLocationId);

        if (!locationExists)
            return BadRequest("Invalid stock location.");

        // Prevent negative available stock quantities.
        if (updatedItem.AvailableQuantity < 0)
            return BadRequest("Available quantity cannot be negative.");

        // Check for duplicate article numbers in the selected location.
        // Exclude the current stock item from the duplicate check.
        var duplicateExists = await _context.StockItems
            .AnyAsync(x =>
                x.Id != id &&
                x.StockLocationId == updatedItem.StockLocationId &&
                x.ArticleNumber == updatedItem.ArticleNumber);

        if (duplicateExists)
            return BadRequest("This article already exists in this stock location.");

        // Update the existing stock item's properties.
        // Trim leading and trailing whitespace from text fields before saving.
        stockItem.StockLocationId = updatedItem.StockLocationId;
        stockItem.ArticleNumber = updatedItem.ArticleNumber.Trim();
        stockItem.Description = updatedItem.Description.Trim();
        stockItem.AvailableQuantity = updatedItem.AvailableQuantity;

        // Persist the updated stock item in the database.
        await _context.SaveChangesAsync();

        return Ok("Stock item updated successfully.");
    }

    /// <summary>
    /// Deletes an existing stock item using its unique ID.
    /// </summary>
    /// <param name="id">The unique ID of the stock item to delete.</param>
    /// <returns>
    /// An HTTP response indicating whether the stock item was deleted.
    /// </returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the stock item that needs to be deleted.
        var stockItem = await _context.StockItems
            .FirstOrDefaultAsync(x => x.Id == id);

        // Return Not Found when the stock item does not exist.
        if (stockItem == null)
            return NotFound("Stock item not found.");

        // Mark the stock item for deletion.
        _context.StockItems.Remove(stockItem);

        // Apply the deletion to the database.
        await _context.SaveChangesAsync();

        return Ok("Stock item deleted successfully.");
    }
}