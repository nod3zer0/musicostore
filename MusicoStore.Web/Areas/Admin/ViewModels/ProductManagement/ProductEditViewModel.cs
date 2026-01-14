using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Web.Areas.Admin.ViewModels.ProductManagement
{
    public class ProductEditViewModel : ProductFormViewModel
    {
        [Required]
        public int Id { get; set; }
        public IFormFile? Image { get; set; }
        public string CurrentImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
