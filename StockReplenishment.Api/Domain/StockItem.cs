namespace StockReplenishment.Api.Domain
{
    /// <summary>
    /// Represents a stock item maintained at a specific stock location.
    /// </summary>
    public class StockItem
    {
        /// <summary>
        /// Gets or sets the unique identifier of the stock item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the stock location where the item is stored.
        /// </summary>
        public int StockLocationId { get; set; }

        /// <summary>
        /// Gets or sets the stock location associated with this item.
        /// </summary>
        public StockLocation? StockLocation { get; set; }

        /// <summary>
        /// Gets or sets the unique article number used to identify the stock item.
        /// </summary>
        public string ArticleNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the stock item.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the currently available quantity of the stock item.
        /// </summary>
        public int AvailableQuantity { get; set; }
    }
}