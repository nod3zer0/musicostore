using BusinessLayer;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Seeding;
using Gelf.Extensions.Logging;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using MusicoStore.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configure Graylog logging (opt-in; see the Graylog:Enabled setting)
var graylogEnabled = builder.Configuration.GetValue("Graylog:Enabled", false);
var graylogHost = builder.Configuration["Graylog:Host"] ?? "localhost";
var graylogPort = builder.Configuration.GetValue<int>("Graylog:Port", 12201);

var GelfProto = builder.Configuration["Graylog:Protocol"]?.ToLower() == "tcp"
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
        options.Protocol = GelfProto;
        options.LogSource = builder.Configuration["Graylog:Facility"];
    });
}

builder.Services.AddControllers();

// Add CORS to allow requests from the MVC frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });

    // Configure Swagger to accept a static token
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter the API key as follows: \'Bearer <your-token>\', configured via ApiKeyAuth:ValidToken",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var dbProvider = builder.Configuration["DbProvider"];

builder.Services.AddDbContextFactory<MusicoStoreDBContext>(options =>
{
    if (dbProvider == "SQLite")
    {
        var connectionString = builder.Configuration.GetConnectionString("SQLite");

        options
            .UseSqlite(
                connectionString,
                x => x.MigrationsAssembly("DAL.SQLite.Migrations")
            );
    }
    else
    {
        throw new Exception("No valid DbProvider configured. Please set DbProvider in the configuration.");
    }

    options
        .LogTo(s => System.Diagnostics.Debug.WriteLine(s))
        .UseLazyLoadingProxies();

});

builder.Services
    .AddIdentityCore<User>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<MusicoStoreDBContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// change application setting ImagesFolderPath or set environment variable ImagesFolderPath
var imagesFolderPath = builder.Configuration["ImagesFolderPath"] ?? "./Blobs/Images";

// Convert to absolute path if it's relative
if (!Path.IsPathRooted(imagesFolderPath))
{
    imagesFolderPath = Path.GetFullPath(imagesFolderPath);
}

builder.Services.AddScoped<IUnitOfWork>(provider =>
{
    return new UnitOfWork(imagesFolderPath);
});

Directory.CreateDirectory(imagesFolderPath);

// Memory Cache
builder.Services.AddMemoryCache();


// Service registrations
builder.Services.AddBusinessServices();


var app = builder.Build();


if (builder.Configuration.GetValue("ApplyMigrationsOnStartup", false))
{
    using (var scope = app.Services.CreateScope())
    {
        await DbInitializer.InitializeAsync(scope.ServiceProvider);
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


var provider = new FileExtensionContentTypeProvider();

provider.Mappings[".png"] = "image/png";
provider.Mappings[".jpg"] = "image/jpeg";
provider.Mappings[".jpeg"] = "image/jpeg";
provider.Mappings[".gif"] = "image/gif";
provider.Mappings[".webp"] = "image/webp";

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesFolderPath),
    RequestPath = "/files",
    ContentTypeProvider = provider
});

// Enable CORS
app.UseCors();

app.UseMiddleware<Infrastructure.Middleware.RequestLoggingMiddleware>();
app.UseMiddleware<ResponseFormatMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
