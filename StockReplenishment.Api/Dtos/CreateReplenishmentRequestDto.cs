using StockReplenishment.Api.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockReplenishment.Api.Dtos;

/// <summary>
/// Represents the data required to create a new replenishment request.
/// </summary>
public class CreateReplenishmentRequestDto
{
    /// <summary>
    /// Gets or sets the ID of the stock location
    /// where the replenishment is requested.
    /// </summary>
    [Required]
    public int StockLocationId { get; set; }

    /// <summary>
    /// Gets or sets the priority level of the replenishment request.
    /// </summary>
    [Required]
    public RequestPriority Priority { get; set; }

    /// <summary>
    /// Gets or sets the list of stock items included in the request.
    /// At least one item must be provided.
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required.")]
    public List<CreateReplenishmentRequestItemDto> Items { get; set; }
        = new();
}

/// <summary>
/// Represents an individual stock item included
/// in a replenishment request.
/// </summary>
public class CreateReplenishmentRequestItemDto
{
    /// <summary>
    /// Gets or sets the unique article number of the stock item.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ArticleNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the stock item.
    /// </summary>
    [Required]
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity of the item requested for replenishment.
    /// The requested quantity must be greater than zero.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int RequestedQuantity { get; set; }
}