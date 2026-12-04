using StockReplenishment.Api.Domain;
using StockReplenishment.Api.Domain.Enums;

namespace StockReplenishment.Api.Dtos
{
    /// <summary>
    /// Represents the replenishment request data returned by the API.
    /// </summary>
    public class ReplenishmentRequestDto
    {
        /// <summary>
        /// Gets or sets the unique database ID of the replenishment request.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique reference number generated for the request.
        /// </summary>
        public string RequestNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the ID of the stock location associated with the request.
        /// </summary>
        public int StockLocationId { get; set; }

        /// <summary>
        /// Gets or sets the name of the stock location associated with the request.
        /// </summary>
        public string StockLocationName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the priority level of the replenishment request.
        /// </summary>
        public RequestPriority Priority { get; set; }

        /// <summary>
        /// Gets or sets the current status of the replenishment request.
        /// </summary>
        public RequestStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the result status of the stock validation process.
        /// </summary>
        public ValidationStatus ValidationStatus { get; set; }

        /// <summary>
        /// Gets or sets the message returned during stock validation, if available.
        /// </summary>
        public string? ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the reason provided when the request is rejected, if applicable.
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the request was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the request was submitted.
        /// This value is null if the request has not been submitted.
        /// </summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// Gets or sets the list of stock items included in the replenishment request.
        /// </summary>
        public List<ReplenishmentRequestItemDto> Items { get; set; }
            = new();
    }
}