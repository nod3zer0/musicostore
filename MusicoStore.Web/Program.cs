using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Gelf.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicoStore.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Graylog logging
var graylogHost = builder.Configuration["Graylog:Host"] ?? "localhost";
var graylogPort = builder.Configuration.GetValue<int>("Graylog:Port", 12201);

var gelfProto = builder.Configuration["Graylog:Protocol"]?.ToLower() == "tcp"
    ? GelfProtocol.Tcp
    : GelfProtocol.Udp;

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add Graylog GELF UDP logging provider
builder.Logging.AddGelf(options =>
{
    options.Host = builder.Configuration["Graylog:Host"] ?? "localhost";
    options.Port = builder.Configuration.GetValue<int>("Graylog:Port", 12201);
    options.Protocol = gelfProto;
    options.LogSource = builder.Configuration["Graylog:Facility"];
});

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register database initializer
builder.Services.AddScoped<IDbInitializer, DbInitializer>();

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("SQLite") ?? "Data Source=musicostore-web.db";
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

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
    await dbInitializer.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseMiddleware<Infrastructure.Middleware.RequestLoggingMiddleware>();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
