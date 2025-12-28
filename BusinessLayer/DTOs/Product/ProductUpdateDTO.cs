using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Product
{
    public class ProductUpdateDTO
    {
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Product name must be between 1 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be between 0.01 and 1,000,000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, 100000, ErrorMessage = "Stock must be between 0 and 100,000")]
        public int Stock { get; set; }

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "Manufacturer is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid manufacturer")]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Primary category is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid primary category")]
        public int PrimaryCategoryId { get; set; }

        public List<int> CategoryIds { get; set; } = new();
        public DateTime? Updated { get; set; }
        public bool IsActive { get; set; }
    }
}
