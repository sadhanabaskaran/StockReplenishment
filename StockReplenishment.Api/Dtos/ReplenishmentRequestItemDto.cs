namespace StockReplenishment.Api.Dtos
{
    /// <summary>
    /// Represents an individual stock item in a replenishment request response.
    /// </summary>
    public class ReplenishmentRequestItemDto
    {
        /// <summary>
        /// Gets or sets the unique database ID of the request item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the article number identifying the stock item.
        /// </summary>
        public string ArticleNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the stock item.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity requested for replenishment.
        /// </summary>
        public int RequestedQuantity { get; set; }

        /// <summary>
        /// Gets or sets the quantity successfully fulfilled.
        /// This value is null until the fulfillment quantity is recorded.
        /// </summary>
        public int? FulfilledQuantity { get; set; }
    }
}