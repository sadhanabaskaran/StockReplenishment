namespace StockReplenishment.Api.Domain.Enums
{
    /// <summary>
    /// Defines the priority levels for stock replenishment requests.
    /// </summary>
    public enum RequestPriority
    {
        /// <summary>
        /// Low priority: The replenishment request can be handled later.
        /// </summary>
        Low,

        /// <summary>
        /// Normal priority: The replenishment request should be handled as part of regular operations.
        /// </summary>
        Normal,

        /// <summary>
        /// Urgent priority: The replenishment request requires immediate attention.
        /// </summary>
        Urgent
    }
}