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
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public IFormFile? Image { get; set; }
        public int ManufacturerId { get; set; }
        [Required]
        public int PrimaryCategoryId { get; set; }
        public List<int> CategoryIds { get; set; } = new();
        public DateTime? Updated { get; set; }
        public bool IsActive { get; set; }
    }
}
