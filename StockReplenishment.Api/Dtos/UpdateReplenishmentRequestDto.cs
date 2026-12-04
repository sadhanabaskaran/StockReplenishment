using StockReplenishment.Api.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockReplenishment.Api.Dtos;

/// <summary>
/// Represents the data required to update an existing replenishment request.
/// Only draft requests can be updated.
/// </summary>
public class UpdateReplenishmentRequestDto
{
    /// <summary>
    /// Gets or sets the priority level of the replenishment request.
    /// </summary>
    [Required]
    public RequestPriority Priority { get; set; }

    /// <summary>
    /// Gets or sets the list of stock items included in the updated request.
    /// At least one item must be provided.
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required.")]
    public List<UpdateReplenishmentRequestItemDto> Items { get; set; } = new();
}

/// <summary>
/// Represents an individual stock item included in an updated replenishment request.
/// </summary>
public class UpdateReplenishmentRequestItemDto
{
    /// <summary>
    /// Gets or sets the article number identifying the stock item.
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
    /// Gets or sets the quantity requested for replenishment.
    /// The requested quantity must be greater than zero.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int RequestedQuantity { get; set; }
}