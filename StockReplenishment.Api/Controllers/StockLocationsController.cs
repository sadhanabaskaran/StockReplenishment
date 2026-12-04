using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Domain;
using StockReplenishment.Api.Dtos;

namespace StockReplenishment.Api.Controllers;

/// <summary>
/// Provides API endpoints to manage stock locations.
/// Supports retrieving, creating, updating, and deleting stock locations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StockLocationsController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes the controller with the application database context.
    /// </summary>
    /// <param name="context">Database context used to access stock locations and related records.</param>
    public StockLocationsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all stock locations.
    /// </summary>
    /// <returns>A list of stock locations containing their IDs, codes, and names.</returns>
    // GET: api/stocklocations
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockLocationDto>>> GetAll()
    {
        // Project database entities into DTOs to return only the required fields.
        var locations = await _context.StockLocations
            .Select(x => new StockLocationDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name
            })
            .ToListAsync();

        return Ok(locations);
    }

    /// <summary>
    /// Retrieves a stock location using its ID.
    /// </summary>
    /// <param name="id">ID of the stock location to retrieve.</param>
    /// <returns>The requested stock location, or a not-found response.</returns>
    // GET: api/stocklocations/1
    [HttpGet("{id}")]
    public async Task<ActionResult<StockLocationDto>> GetById(int id)
    {
        // Find the requested location and map it to a DTO.
        var location = await _context.StockLocations
            .Where(x => x.Id == id)
            .Select(x => new StockLocationDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name
            })
            .FirstOrDefaultAsync();

        // Return 404 when the requested location does not exist.
        if (location == null)
        {
            return NotFound("Stock location not found.");
        }

        return Ok(location);
    }

    /// <summary>
    /// Creates a new stock location.
    /// </summary>
    /// <param name="dto">Stock location details provided by the client.</param>
    /// <returns>The created stock location with its generated ID.</returns>
    // POST: api/stocklocations
    [HttpPost]
    public async Task<ActionResult<StockLocationDto>> Create(
        CreateStockLocationDto dto)
    {
        // Check whether the location code is already in use.
        var codeExists = await _context.StockLocations
            .AnyAsync(x => x.Code == dto.Code);

        if (codeExists)
        {
            return BadRequest("Stock location code already exists.");
        }

        // Create a new stock location after removing leading and trailing spaces.
        var location = new StockLocation
        {
            Code = dto.Code.Trim(),
            Name = dto.Name.Trim()
        };

        // Add the new location to the database.
        _context.StockLocations.Add(location);

        await _context.SaveChangesAsync();

        // Map the saved entity to a DTO for the API response.
        var result = new StockLocationDto
        {
            Id = location.Id,
            Code = location.Code,
            Name = location.Name
        };

        // Return 201 Created with the URL of the newly created resource.
        return CreatedAtAction(
            nameof(GetById),
            new { id = location.Id },
            result);
    }

    /// <summary>
    /// Updates the details of an existing stock location.
    /// </summary>
    /// <param name="id">ID of the stock location to update.</param>
    /// <param name="dto">Updated stock location details.</param>
    /// <returns>A success response or an appropriate error response.</returns>
    // PUT: api/stocklocations/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateStockLocationDto dto)
    {
        // Find the existing stock location by its ID.
        var location = await _context.StockLocations
            .FindAsync(id);

        // Return 404 if the location does not exist.
        if (location == null)
        {
            return NotFound("Stock location not found.");
        }

        // Check whether another location is already using the requested code.
        var codeExists = await _context.StockLocations
            .AnyAsync(x => x.Code == dto.Code && x.Id != id);

        if (codeExists)
        {
            return BadRequest("Stock location code already exists.");
        }

        // Update the location details after trimming unnecessary spaces.
        location.Code = dto.Code.Trim();
        location.Name = dto.Name.Trim();

        // Save the updated location to the database.
        await _context.SaveChangesAsync();

        return Ok("Stock location updated successfully.");
    }

    /// <summary>
    /// Deletes a stock location if it has no associated requests or stock items.
    /// </summary>
    /// <param name="id">ID of the stock location to delete.</param>
    /// <returns>A success response or an error response if deletion is not allowed.</returns>
    // DELETE: api/stocklocations/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Find the stock location that needs to be deleted.
        var location = await _context.StockLocations
            .FindAsync(id);

        // Return 404 if the location does not exist.
        if (location == null)
        {
            return NotFound("Stock location not found.");
        }

        // Check whether any replenishment requests are linked to this location.
        var hasRequests = await _context.ReplenishmentRequests
            .AnyAsync(x => x.StockLocationId == id);

        // Check whether any stock items are assigned to this location.
        var hasStockItems = await _context.StockItems
            .AnyAsync(x => x.StockLocationId == id);

        // Prevent deletion when related records exist to maintain data integrity.
        if (hasRequests || hasStockItems)
        {
            return BadRequest(
                "Cannot delete this location because it has associated requests or stock items.");
        }

        // Remove the location because no related records are associated with it.
        _context.StockLocations.Remove(location);

        await _context.SaveChangesAsync();

        return Ok("Stock location deleted successfully.");
    }
}