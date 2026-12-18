using BusinessLayer.Services.Address;
using BusinessLayer.Services.Order;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Seeding;
using Gelf.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicoStore.Web.Helpers;
using MusicoStore.Web.Models;
using MusicoStore.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Graylog logging (opt-in; see the Graylog:Enabled setting)
var graylogEnabled = builder.Configuration.GetValue("Graylog:Enabled", false);
var graylogHost = builder.Configuration["Graylog:Host"] ?? "localhost";
var graylogPort = builder.Configuration.GetValue<int>("Graylog:Port", 12201);

var gelfProto = builder.Configuration["Graylog:Protocol"]?.ToLower() == "tcp"
    ? GelfProtocol.Tcp
    : GelfProtocol.Udp;

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add Graylog GELF logging provider only when explicitly enabled;
// UDP sends to a closed port are dropped silently, so a disabled sink stays harmless.
if (graylogEnabled)
{
    builder.Logging.AddGelf(options =>
    {
        options.Host = builder.Configuration["Graylog:Host"] ?? "localhost";
        options.Port = builder.Configuration.GetValue<int>("Graylog:Port", 12201);
        options.Protocol = gelfProto;
        options.LogSource = builder.Configuration["Graylog:Facility"];
    });
}

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure Currency Settings
var currencySettings = builder.Configuration.GetSection("Currency").Get<CurrencySettings>() ?? new CurrencySettings();
var culture = new System.Globalization.CultureInfo(currencySettings.Culture);
builder.Services.AddSingleton<ICurrencyFormatter>(sp =>
    new CurrencyFormatter(currencySettings.Symbol, culture));


// Register Infrastructure Services
builder.Services.AddScoped<Infrastructure.IUnitOfWork>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var imageParentPath = Path.Combine(env.WebRootPath, "files");
    return new Infrastructure.UnitOfWork(imageParentPath);
});

// Register Business Layer Services
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<BusinessLayer.Services.User.IUserService, BusinessLayer.Services.User.UserService>();
builder.Services.AddScoped<BusinessLayer.Services.Products.IProductService, BusinessLayer.Services.Products.ProductService>();
builder.Services.AddScoped<BusinessLayer.Services.Image.IImageService, BusinessLayer.Services.Image.ImageService>();
builder.Services.AddScoped<BusinessLayer.Services.AuditLog.IAuditLogService, BusinessLayer.Services.AuditLog.AuditLogService>();
builder.Services.AddScoped<BusinessLayer.Facades.IProductFacade, BusinessLayer.Facades.ProductFacade>();
builder.Services.AddScoped<BusinessLayer.Services.Search.ISearchService, BusinessLayer.Services.Search.SearchService>();
builder.Services.AddScoped<BusinessLayer.Services.GiftCard.IGiftCardService, BusinessLayer.Services.GiftCard.GiftCardService>();
builder.Services.AddScoped<BusinessLayer.Services.CouponCode.ICouponCodeService, BusinessLayer.Services.CouponCode.CouponCodeService>();
builder.Services.AddScoped<BusinessLayer.Services.Category.ICategoryService, BusinessLayer.Services.Category.CategoryService>();
builder.Services.AddScoped<BusinessLayer.Services.Manufacturer.IManufacturerService, BusinessLayer.Services.Manufacturer.ManufacturerService>();

// Register Web Services
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddHttpContextAccessor();

// Add Memory Cache for caching services (e.g., CategoryService)
builder.Services.AddMemoryCache();

// Configure Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("SQLite") ?? throw new InvalidOperationException("Missing ConnectionStrings:SQLite for MVC."); ;
builder.Services.AddDbContext<MusicoStoreDBContext>(options =>
    options.UseSqlite(connectionString,
        b => b.MigrationsAssembly("DAL.SQLite.Migrations")));

// Configure Identity
builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;

    // User settings
    options.User.RequireUniqueEmail = true;

    // Sign in settings
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<MusicoStoreDBContext>()
.AddDefaultTokenProviders();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

var app = builder.Build();

var filesPath = Path.Combine(app.Environment.WebRootPath, "files");
Directory.CreateDirectory(filesPath);

// Initialize Currency Extensions
var currencyFormatter = app.Services.GetRequiredService<ICurrencyFormatter>();
CurrencyExtensions.Initialize(currencyFormatter);

// Initialize database
if (builder.Configuration.GetValue("ApplyMigrationsOnStartup", false))
{
    using (var scope = app.Services.CreateScope())
    {
        await DbInitializer.InitializeAsync(scope.ServiceProvider);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Add global exception handling middleware - catches all unhandled exceptions
app.UseMiddleware<MusicoStore.Web.Middleware.ExceptionHandlingMiddleware>();

app.UseStaticFiles();
app.UseMiddleware<Infrastructure.Middleware.RequestLoggingMiddleware>();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
