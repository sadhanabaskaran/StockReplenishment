namespace StockReplenishment.Api.Domain
{
    /// <summary>
    /// Represents an individual stock item included in a replenishment request.
    /// </summary>
    public class ReplenishmentRequestItem
    {
        /// <summary>
        /// Gets or sets the unique identifier of the request item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the parent replenishment request.
        /// </summary>
        public int ReplenishmentRequestId { get; set; }

        /// <summary>
        /// Gets or sets the parent replenishment request associated with this item.
        /// </summary>
        public ReplenishmentRequest ReplenishmentRequest { get; set; } = null!;

        /// <summary>
        /// Gets or sets the unique article number of the requested stock item.
        /// </summary>
        public string ArticleNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the requested stock item.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity of stock requested.
        /// </summary>
        public int RequestedQuantity { get; set; }

        /// <summary>
        /// Gets or sets the quantity of stock fulfilled.
        /// Remains null until the item is fulfilled.
        /// </summary>
        public int? FulfilledQuantity { get; set; }
    }
}