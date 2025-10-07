using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
    else if (dbProvider == "MSSQL")
    {
        // TODO: Implement MSSQL
        ;
    }

    options
        .LogTo(s => System.Diagnostics.Debug.WriteLine(s))
        .UseLazyLoadingProxies();

});

var app = builder.Build();

// Ensure the database is created, delete after init phase
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MusicoStoreDBContext>>();
    await using var db = await factory.CreateDbContextAsync();

    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
