namespace MusicoStore.Web.Areas.Admin.ViewModels.ProductManagement
{
    public class ProductDetailViewModel : ProductFormViewModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public string? CurrentImageUrl { get; set; }
    }
}
