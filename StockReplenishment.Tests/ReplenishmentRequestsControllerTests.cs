using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using StockReplenishment.Api.Controllers;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Domain;
using StockReplenishment.Api.Domain.Enums;
using StockReplenishment.Api.Dtos;

namespace StockReplenishment.Tests;

/// <summary>
/// Contains unit tests for the replenishment requests controller.
/// Tests request creation, workflow processing, and request rejection.
/// </summary>
public class ReplenishmentRequestsControllerTests
{
    // Database context used by the controller tests.
    private AppDbContext _context = null!;

    /// <summary>
    /// Creates a fresh in-memory database before each test.
    /// A unique database name keeps test data isolated between test cases.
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
    /// Releases the database context after each test execution.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Verifies that a replenishment request with valid data
    /// is successfully created with Draft status.
    /// </summary>
    [Test]
    public async Task Create_WithValidRequest_ShouldCreateDraftRequest()
    {
        // Arrange: Create and save a stock location for the request.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Initialize the controller with the test database context.
        var controller = new ReplenishmentRequestsController(_context);

        // Prepare valid request data with one requested stock item.
        var dto = new CreateReplenishmentRequestDto
        {
            StockLocationId = location.Id,
            Priority = RequestPriority.Normal,
            Items = new List<CreateReplenishmentRequestItemDto>
            {
                new()
                {
                    ArticleNumber = "MAT-1001",
                    Description = "M8 Stainless Hex Bolts",
                    RequestedQuantity = 100
                }
            }
        };

        // Act: Create the replenishment request.
        var result = await controller.Create(dto);

        // Assert: Verify that the API returns a CreatedAtAction response.
        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());

        // Retrieve the saved request along with its associated items.
        var savedRequest = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync();

        // Verify that the request was saved with the expected initial status and item count.
        Assert.That(savedRequest, Is.Not.Null);
        Assert.That(savedRequest!.Status, Is.EqualTo(RequestStatus.Draft));
        Assert.That(savedRequest.Items.Count, Is.EqualTo(1));
    }

    /// <summary>
    /// Verifies the complete replenishment workflow:
    /// Submit, Validate, Approve, and Fulfill.
    /// Also verifies that the fulfilled quantity is recorded
    /// and the available stock quantity is reduced.
    /// </summary>
    [Test]
    public async Task Workflow_SubmitValidateApproveFulfill_ShouldCompleteSuccessfully()
    {
        // Arrange: Create and save the stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Create a stock item with sufficient available quantity.
        var stockItem = new StockItem
        {
            StockLocationId = location.Id,
            ArticleNumber = "MAT-1001",
            Description = "M8 Stainless Hex Bolts",
            AvailableQuantity = 500
        };

        // Create a draft replenishment request for the stock item.
        var request = new ReplenishmentRequest
        {
            RequestNumber = "REQ-TEST001",
            StockLocationId = location.Id,
            Priority = RequestPriority.Normal,
            Status = RequestStatus.Draft,
            ValidationStatus = ValidationStatus.NotStarted,
            CreatedAt = DateTime.UtcNow,
            Items = new List<ReplenishmentRequestItem>
            {
                new()
                {
                    ArticleNumber = "MAT-1001",
                    Description = "M8 Stainless Hex Bolts",
                    RequestedQuantity = 100
                }
            }
        };

        // Save the stock item and replenishment request to the test database.
        _context.StockItems.Add(stockItem);
        _context.ReplenishmentRequests.Add(request);
        await _context.SaveChangesAsync();

        // Initialize the controller with the test database context.
        var controller = new ReplenishmentRequestsController(_context);

        // Act 1: Submit the draft request for processing.
        var submitResult = await controller.Submit(request.Id);

        Assert.That(submitResult, Is.InstanceOf<OkObjectResult>());

        // Act 2: Validate the request against the available stock.
        var validateResult = await controller.Validate(request.Id);

        Assert.That(validateResult, Is.InstanceOf<OkObjectResult>());

        // Act 3: Approve the validated request.
        var approveResult = await controller.Approve(request.Id);

        Assert.That(approveResult, Is.InstanceOf<OkObjectResult>());

        // Act 4: Fulfill the approved request and deduct the stock quantity.
        var fulfillResult = await controller.Fulfill(request.Id);

        Assert.That(fulfillResult, Is.InstanceOf<OkObjectResult>());

        // Assert: Retrieve the updated request along with its items.
        var savedRequest = await _context.ReplenishmentRequests
            .Include(x => x.Items)
            .FirstAsync(x => x.Id == request.Id);

        // Verify that the request status is updated to Fulfilled.
        Assert.That(savedRequest.Status, Is.EqualTo(RequestStatus.Fulfilled));

        // Verify that the fulfilled quantity matches the requested quantity.
        Assert.That(
            savedRequest.Items.First().FulfilledQuantity,
            Is.EqualTo(100));

        // Assert: Retrieve the updated stock item.
        var updatedStock = await _context.StockItems
            .FirstAsync(x => x.Id == stockItem.Id);

        // Verify that the fulfilled quantity has been deducted from available stock.
        Assert.That(updatedStock.AvailableQuantity, Is.EqualTo(400));
    }

    /// <summary>
    /// Verifies that rejecting a submitted replenishment request
    /// updates its status to Rejected and stores the rejection reason.
    /// </summary>
    [Test]
    public async Task Reject_SubmittedRequest_ShouldChangeStatusToRejected()
    {
        // Arrange: Create and save a stock location.
        var location = new StockLocation
        {
            Code = "LINE-A1",
            Name = "Assembly Line"
        };

        _context.StockLocations.Add(location);
        await _context.SaveChangesAsync();

        // Create a replenishment request that is already submitted.
        var request = new ReplenishmentRequest
        {
            RequestNumber = "REQ-TEST002",
            StockLocationId = location.Id,
            Priority = RequestPriority.Normal,
            Status = RequestStatus.Submitted,
            ValidationStatus = ValidationStatus.NotStarted,
            CreatedAt = DateTime.UtcNow
        };

        _context.ReplenishmentRequests.Add(request);
        await _context.SaveChangesAsync();

        // Initialize the controller with the test database context.
        var controller = new ReplenishmentRequestsController(_context);

        // Act: Reject the submitted request with a reason.
        var result = await controller.Reject(
            request.Id,
            "Request rejected due to business priority.");

        // Assert: Verify that the API returns a successful response.
        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        // Retrieve the updated request from the database.
        var savedRequest = await _context.ReplenishmentRequests
            .FindAsync(request.Id);

        // Verify that the request status and rejection reason are saved correctly.
        Assert.That(savedRequest!.Status, Is.EqualTo(RequestStatus.Rejected));

        Assert.That(
            savedRequest.RejectionReason,
            Is.EqualTo("Request rejected due to business priority."));
    }
}