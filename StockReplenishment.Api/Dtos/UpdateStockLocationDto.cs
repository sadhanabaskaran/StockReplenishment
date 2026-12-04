namespace StockReplenishment.Api.Dtos;

/// <summary>
/// Represents the data required to update an existing stock location.
/// </summary>
public class UpdateStockLocationDto
{
    /// <summary>
    /// Gets or sets the updated code assigned to the stock location.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the updated name of the stock location.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}