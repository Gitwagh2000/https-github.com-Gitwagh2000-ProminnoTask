using System.ComponentModel.DataAnnotations;

namespace Prominno.Application.DTOs.Product
{
    public class BrandResponseDto
    {
        [Required]
        public string BrandName { get; set; }

        [Required]
        public string Detail { get; set; }

        public string ImageUrl { get; set; }

        [Range(0.01, double.MaxValue,
      ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
    }
}
