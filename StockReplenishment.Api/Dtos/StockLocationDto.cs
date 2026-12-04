namespace StockReplenishment.Api.Dtos
{
    /// <summary>
    /// Represents stock location information returned by the API.
    /// </summary>
    public class StockLocationDto
    {
        /// <summary>
        /// Gets or sets the unique database ID of the stock location.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code assigned to the stock location.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the stock location.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }
}