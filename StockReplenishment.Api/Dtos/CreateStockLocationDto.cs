using System.ComponentModel.DataAnnotations;

namespace StockReplenishment.Api.Dtos
{
    /// <summary>
    /// Represents the data required to create a new stock location.
    /// </summary>
    public class CreateStockLocationDto
    {
        /// <summary>
        /// Gets or sets the unique code assigned to the stock location.
        /// The code is required and cannot exceed 30 characters.
        /// </summary>
        [Required(ErrorMessage = "Location code is required.")]
        [MaxLength(30)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the stock location.
        /// The name is required and cannot exceed 150 characters.
        /// </summary>
        [Required(ErrorMessage = "Location name is required.")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
    }
} 