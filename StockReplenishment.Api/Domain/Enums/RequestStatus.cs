namespace StockReplenishment.Api.Domain.Enums
{
    /// <summary>
    /// Defines the lifecycle statuses of a stock replenishment request.
    /// </summary>
    public enum RequestStatus
    {
        /// <summary>
        /// Draft: The request has been created but not yet submitted.
        /// </summary>
        Draft,

        /// <summary>
        /// Submitted: The request has been submitted for validation and approval.
        /// </summary>
        Submitted,

        /// <summary>
        /// Approved: The request has passed validation and is approved for fulfillment.
        /// </summary>
        Approved,

        /// <summary>
        /// Rejected: The request has been rejected and will not be fulfilled.
        /// </summary>
        Rejected,

        /// <summary>
        /// Fulfilled: The requested stock has been issued and the request is completed.
        /// </summary>
        Fulfilled
    }
}