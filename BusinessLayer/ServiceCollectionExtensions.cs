using BusinessLayer.Services.Address;
using BusinessLayer.Services.AuditLog;
using BusinessLayer.Services.Category;
using BusinessLayer.Services.CouponCode;
using BusinessLayer.Services.GiftCard;
using BusinessLayer.Services.Image;
using BusinessLayer.Services.Manufacturer;
using BusinessLayer.Services.Order;
using BusinessLayer.Services.OrderItem;
using BusinessLayer.Services.Products;
using BusinessLayer.Services.Search;
using BusinessLayer.Services.User;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IManufacturerService, ManufacturerService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderItemService, OrderItemService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<ICouponCodeService, CouponCodeService>();
            services.AddScoped<IGiftCardService, GiftCardService>();

            return services;
        }
    }
}
