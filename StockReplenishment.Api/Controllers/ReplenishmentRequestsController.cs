using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Domain;
using StockReplenishment.Api.Domain.Enums;
using StockReplenishment.Api.Dtos;

namespace StockReplenishment.Api.Controllers;

/// <summary>
/// Handles CRUD operations and the complete lifecycle of stock replenishment requests.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReplenishmentRequestsController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes the controller with the application database context.
    /// </summary>
    /// <param name="context">The database context used to access stock data.</param>
    public ReplenishmentRequestsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new replenishment request with the Draft status.
    /// </summary>
    /// <param name="dto">Request details and requested stock items.</param>
    /// <returns>The newly created replenishment request.</returns>
    [HttpPost]
    public async Task<ActionResult<ReplenishmentRequestDto>> Create(
        CreateReplenishmentRequestDto dto)
    {
        // Verify that the selected stock location exists.
        var location = await _context.StockLocations
            .FirstOrDefaultAsync(x => x.Id == dto.StockLocationId);

        if (location == null)
            return BadRequest("Invalid Stock Location");

        // Generate a unique request number and initialize the request.
        var request = new ReplenishmentRequest
        {
            RequestNumber = $"REQ-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            StockLocationId = dto.StockLocationId,
            Priority = dto.Priority,
            Status = RequestStatus.Draft,
            ValidationStatus = ValidationStatus.NotStarted,
            CreatedAt = DateTime.UtcNow,

            // Map the incoming DTO items to request item entities.
            Items = dto.Items.Select(item => new ReplenishmentRequestItem
            {
                ArticleNumber = item.ArticleNumber.Trim(),
                Description = item.Description.Trim(),
                RequestedQuantity = item.RequestedQuantity
            }).ToList()
        };

        // Add the request and its items to the database.
        _context.ReplenishmentRequests.Add(request);
        await _context.SaveChangesAsync();

        // Map the saved entity to a DTO before returning the response.
        var result = new ReplenishmentRequestDto
        {
            Id = request.Id,
            RequestNumber = request.RequestNumber,
            StockLocationId = request.StockLocationId,
            StockLocationName = location.Name,
            Priority = request.Priority,
            Status = request.Status,
            ValidationStatus = request.ValidationStatus,
            CreatedAt = request.CreatedAt,
            Items = request.Items.Select(item => new ReplenishmentRequestItemDto
            {
                Id = item.Id,
                ArticleNumber = item.ArticleNumber,
                Description = item.Description,
                RequestedQuantity = item.RequestedQuantity,
                FulfilledQuantity = item.FulfilledQuantity
            }).ToList()
        };

        // Return HTTP 201 Created with the URL to retrieve the new request.
        return CreatedAtAction(nameof(GetById),
            new { id = request.Id }, result);
    }

    /// <summary>
    /// Retrieves a replenishment request using its unique identifier.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>The requested replenishment request and its items.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ReplenishmentRequestDto>> GetById(int id)
    {
        // Load the request along with its stock location and associated items.
        var request = await _context.ReplenishmentRequests
            .Include(x => x.StockLocation)
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Map the entity and its related data to the response DTO.
        var result = new ReplenishmentRequestDto
        {
            Id = request.Id,
            RequestNumber = request.RequestNumber,
            StockLocationId = request.StockLocationId,
            StockLocationName = request.StockLocation.Name,
            Priority = request.Priority,
            Status = request.Status,
            ValidationStatus = request.ValidationStatus,
            ValidationMessage = request.ValidationMessage,
            RejectionReason = request.RejectionReason,
            CreatedAt = request.CreatedAt,
            SubmittedAt = request.SubmittedAt,
            Items = request.Items.Select(item => new ReplenishmentRequestItemDto
            {
                Id = item.Id,
                ArticleNumber = item.ArticleNumber,
                Description = item.Description,
                RequestedQuantity = item.RequestedQuantity,
                FulfilledQuantity = item.FulfilledQuantity
            }).ToList()
        };

        return Ok(result);
    }

    /// <summary>
    /// Retrieves replenishment requests with pagination and optional filters.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The number of records per page.</param>
    /// <param name="status">Optional request status filter.</param>
    /// <param name="priority">Optional request priority filter.</param>
    /// <param name="stockLocationId">Optional stock location filter.</param>
    /// <returns>A paginated list of replenishment requests.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        int pageNumber = 1,
        int pageSize = 10,
        RequestStatus? status = null,
        RequestPriority? priority = null,
        int? stockLocationId = null)
    {
        // Validate pagination parameters.
        if (pageNumber < 1 || pageSize < 1)
            return BadRequest("Page number and page size must be greater than zero.");

        if (pageSize > 100)
            return BadRequest("Page size cannot exceed 100.");

        // Build the query and include related location and item information.
        var query = _context.ReplenishmentRequests
            .Include(x => x.StockLocation)
            .Include(x => x.Items)
            .AsQueryable();

        // Apply the status filter when provided.
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        // Apply the priority filter when provided.
        if (priority.HasValue)
            query = query.Where(x => x.Priority == priority.Value);

        // Apply the stock location filter when provided.
        if (stockLocationId.HasValue)
            query = query.Where(x => x.StockLocationId == stockLocationId.Value);

        // Calculate the total matching records before pagination.
        var totalRecords = await query.CountAsync();

        // Sort by creation date and retrieve only the requested page.
        var requests = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Convert the retrieved entities into response DTOs.
        var result = requests.Select(request => new ReplenishmentRequestDto
        {
            Id = request.Id,
            RequestNumber = request.RequestNumber,
            StockLocationId = request.StockLocationId,
            StockLocationName = request.StockLocation!.Name,
            Priority = request.Priority,
            Status = request.Status,
            ValidationStatus = request.ValidationStatus,
            ValidationMessage = request.ValidationMessage,
            RejectionReason = request.RejectionReason,
            CreatedAt = request.CreatedAt,
            SubmittedAt = request.SubmittedAt,

            Items = request.Items.Select(item => new ReplenishmentRequestItemDto
            {
                Id = item.Id,
                ArticleNumber = item.ArticleNumber,
                Description = item.Description,
                RequestedQuantity = item.RequestedQuantity,
                FulfilledQuantity = item.FulfilledQuantity
            }).ToList()
        }).ToList();

        // Return the paginated response with record counts and page information.
        return Ok(new
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
            Data = result
        });
    }

    /// <summary>
    /// Updates an existing replenishment request that is still in Draft status.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <param name="dto">The updated request priority and item details.</param>
    /// <returns>The updated replenishment request.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ReplenishmentRequestDto>> Update(
        int id, UpdateReplenishmentRequestDto dto)
    {
        // Retrieve the request along with its existing items and stock location.
        var request = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .Include(x => x.StockLocation)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Prevent modifications after the request has been submitted.
        if (request.Status != RequestStatus.Draft)
            return BadRequest("Only Draft requests can be updated.");

        // Update the request priority.
        request.Priority = dto.Priority;

        // Remove the existing request items before adding the updated items.
        _context.ReplenishmentRequestItems.RemoveRange(request.Items);

        // Map the updated item details to new request item entities.
        request.Items = dto.Items.Select(item => new ReplenishmentRequestItem
        {
            ArticleNumber = item.ArticleNumber.Trim(),
            Description = item.Description.Trim(),
            RequestedQuantity = item.RequestedQuantity
        }).ToList();

        // Save the updated request and its items.
        await _context.SaveChangesAsync();

        // Prepare the updated request response.
        var result = new ReplenishmentRequestDto
        {
            Id = request.Id,
            RequestNumber = request.RequestNumber,
            StockLocationId = request.StockLocationId,
            StockLocationName = request.StockLocation.Name,
            Priority = request.Priority,
            Status = request.Status,
            ValidationStatus = request.ValidationStatus,
            ValidationMessage = request.ValidationMessage,
            RejectionReason = request.RejectionReason,
            CreatedAt = request.CreatedAt,
            SubmittedAt = request.SubmittedAt,
            Items = request.Items.Select(item => new ReplenishmentRequestItemDto
            {
                Id = item.Id,
                ArticleNumber = item.ArticleNumber,
                Description = item.Description,
                RequestedQuantity = item.RequestedQuantity,
                FulfilledQuantity = item.FulfilledQuantity
            }).ToList()
        };

        return Ok(result);
    }

    /// <summary>
    /// Deletes a replenishment request that is still in Draft status.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>No content when the deletion succeeds.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the request and its associated items.
        var request = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Only Draft requests are allowed to be deleted.
        if (request.Status != RequestStatus.Draft)
            return BadRequest("Only Draft requests can be deleted.");

        // Remove the request. Associated items are deleted through cascade delete.
        _context.ReplenishmentRequests.Remove(request);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Submits a Draft replenishment request for validation.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>A confirmation message when submission succeeds.</returns>
    [HttpPost("{id}/submit")]
    public async Task<IActionResult> Submit(int id)
    {
        var request = await _context.ReplenishmentRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Only Draft requests can be submitted.
        if (request.Status != RequestStatus.Draft)
            return BadRequest("Only Draft requests can be submitted.");

        // Change the request status and record its submission time.
        request.Status = RequestStatus.Submitted;
        request.SubmittedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok("Replenishment request submitted successfully.");
    }

    /// <summary>
    /// Validates whether sufficient stock is available for all requested items.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>The validation status and validation result message.</returns>
    [HttpPost("{id}/validate")]
    public async Task<IActionResult> Validate(int id)
    {
        // Retrieve the submitted request and its associated items.
        var request = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Validation is allowed only after submission.
        if (request.Status != RequestStatus.Submitted)
            return BadRequest("Only Submitted requests can be validated.");

        // Mark the validation process as started.
        request.ValidationStatus = ValidationStatus.Pending;

        // Collect validation errors for all requested items.
        var validationMessages = new List<string>();

        foreach (var item in request.Items)
        {
            // Find the requested article within the selected stock location.
            var stockItem = await _context.StockItems
                .FirstOrDefaultAsync(x =>
                    x.StockLocationId == request.StockLocationId &&
                    x.ArticleNumber == item.ArticleNumber);

            // Check whether the requested stock item exists.
            if (stockItem == null)
            {
                validationMessages.Add(
                    $"{item.ArticleNumber}: Stock item not found.");
            }
            // Check whether the available stock can satisfy the requested quantity.
            else if (stockItem.AvailableQuantity < item.RequestedQuantity)
            {
                validationMessages.Add(
                    $"{item.ArticleNumber}: Insufficient stock. " +
                    $"Available: {stockItem.AvailableQuantity}, " +
                    $"Requested: {item.RequestedQuantity}.");
            }
        }

        // Mark validation as failed when any stock-related errors are found.
        if (validationMessages.Any())
        {
            request.ValidationStatus = ValidationStatus.Failed;
            request.ValidationMessage = string.Join(" ", validationMessages);
        }
        else
        {
            // Mark validation as completed when all items pass the stock checks.
            request.ValidationStatus = ValidationStatus.Completed;
            request.ValidationMessage = "Stock validation successful.";
        }

        // Save the validation status and result message.
        await _context.SaveChangesAsync();

        return Ok(new
        {
            request.Id,
            request.ValidationStatus,
            request.ValidationMessage
        });
    }

    /// <summary>
    /// Approves a submitted replenishment request after successful validation.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>A confirmation message when approval succeeds.</returns>
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _context.ReplenishmentRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Only Submitted requests can be approved.
        if (request.Status != RequestStatus.Submitted)
            return BadRequest("Only Submitted requests can be approved.");

        // Ensure that stock validation has been completed successfully.
        if (request.ValidationStatus != ValidationStatus.Completed)
            return BadRequest("Only successfully validated requests can be approved.");

        // Update the request status to Approved.
        request.Status = RequestStatus.Approved;

        await _context.SaveChangesAsync();

        return Ok("Replenishment request approved successfully.");
    }

    /// <summary>
    /// Rejects a submitted replenishment request with a mandatory reason.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <param name="reason">The reason for rejecting the request.</param>
    /// <returns>A confirmation message when rejection succeeds.</returns>
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] string reason)
    {
        var request = await _context.ReplenishmentRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Only Submitted requests can be rejected.
        if (request.Status != RequestStatus.Submitted)
            return BadRequest("Only Submitted requests can be rejected.");

        // A rejection reason must be provided.
        if (string.IsNullOrWhiteSpace(reason))
            return BadRequest("Rejection reason is required.");

        // Update the status and store the rejection reason.
        request.Status = RequestStatus.Rejected;
        request.RejectionReason = reason.Trim();

        await _context.SaveChangesAsync();

        return Ok("Replenishment request rejected successfully.");
    }

    /// <summary>
    /// Fulfills an approved replenishment request by deducting available stock.
    /// </summary>
    /// <param name="id">The replenishment request ID.</param>
    /// <returns>A confirmation message when fulfillment succeeds.</returns>
    [HttpPost("{id}/fulfill")]
    public async Task<IActionResult> Fulfill(int id)
    {
        // Retrieve the approved request and its associated items.
        var request = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound("Replenishment request not found.");

        // Only Approved requests can be fulfilled.
        if (request.Status != RequestStatus.Approved)
            return BadRequest("Only Approved requests can be fulfilled.");

        // First verify stock availability for every requested item.
        // This prevents deducting stock when any item cannot be fulfilled.
        foreach (var item in request.Items)
        {
            var stockItem = await _context.StockItems
                .FirstOrDefaultAsync(x =>
                    x.StockLocationId == request.StockLocationId &&
                    x.ArticleNumber == item.ArticleNumber);

            if (stockItem == null)
                return BadRequest($"Stock item {item.ArticleNumber} not found.");

            if (stockItem.AvailableQuantity < item.RequestedQuantity)
                return BadRequest($"Insufficient stock for {item.ArticleNumber}.");
        }

        // Deduct stock only after all requested items pass the availability checks.
        foreach (var item in request.Items)
        {
            var stockItem = await _context.StockItems
                .FirstAsync(x =>
                    x.StockLocationId == request.StockLocationId &&
                    x.ArticleNumber == item.ArticleNumber);

            // Reduce the available stock by the requested quantity.
            stockItem.AvailableQuantity -= item.RequestedQuantity;

            // Record the quantity fulfilled for this request item.
            item.FulfilledQuantity = item.RequestedQuantity;
        }

        // Mark the request as fulfilled after processing all items.
        request.Status = RequestStatus.Fulfilled;

        // Save the stock updates, fulfilled quantities, and request status.
        await _context.SaveChangesAsync();

        return Ok("Replenishment request fulfilled successfully.");
    }
}