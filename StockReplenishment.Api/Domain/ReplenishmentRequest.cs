using StockReplenishment.Api.Domain.Enums;

namespace StockReplenishment.Api.Domain
{
    /// <summary>
    /// Represents a stock replenishment request created for a stock location.
    /// </summary>
    public class ReplenishmentRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the replenishment request.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique request reference number.
        /// </summary>
        public string RequestNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the stock location associated with the request.
        /// </summary>
        public int StockLocationId { get; set; }

        /// <summary>
        /// Gets or sets the stock location associated with the request.
        /// </summary>
        public StockLocation StockLocation { get; set; } = null!;

        /// <summary>
        /// Gets or sets the priority level of the replenishment request.
        /// </summary>
        public RequestPriority Priority { get; set; }

        /// <summary>
        /// Gets or sets the current status of the replenishment request.
        /// </summary>
        public RequestStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the validation status of the request.
        /// Defaults to NotStarted.
        /// </summary>
        public ValidationStatus ValidationStatus { get; set; }
            = ValidationStatus.NotStarted;

        /// <summary>
        /// Gets or sets the message describing the validation result, if available.
        /// </summary>
        public string? ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the reason provided when the request is rejected.
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the request was created.
        /// Defaults to the current UTC date and time.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the date and time when the request was submitted.
        /// Remains null until the request is submitted.
        /// </summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// Gets or sets the list of stock items included in the replenishment request.
        /// </summary>
        public List<ReplenishmentRequestItem> Items { get; set; }
            = new List<ReplenishmentRequestItem>();
    }
}