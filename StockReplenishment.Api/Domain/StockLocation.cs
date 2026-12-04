namespace StockReplenishment.Api.Domain
{
    /// <summary>
    /// Represents a physical or operational location where stock is maintained.
    /// </summary>
    public class StockLocation
    {
        /// <summary>
        /// Gets or sets the unique identifier of the stock location.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code used to identify the stock location.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the stock location.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of replenishment requests associated with this location.
        /// </summary>
        public List<ReplenishmentRequest> Requests { get; set; }
            = new List<ReplenishmentRequest>();
    }
}