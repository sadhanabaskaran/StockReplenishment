namespace StockReplenishment.Api.Domain.Enums
{
    /// <summary>
    /// Defines the validation states of a stock replenishment request.
    /// </summary>
    public enum ValidationStatus
    {
        /// <summary>
        /// NotStarted: Validation has not yet been initiated.
        /// </summary>
        NotStarted,

        /// <summary>
        /// Pending: Validation is in progress or awaiting completion.
        /// </summary>
        Pending,

        /// <summary>
        /// Completed: Validation was successful and all stock requirements are satisfied.
        /// </summary>
        Completed,

        /// <summary>
        /// Failed: Validation failed due to missing stock items or insufficient stock quantity.
        /// </summary>
        Failed
    }
}