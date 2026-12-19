
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Services;
using Microsoft.EntityFrameworkCore;
using ArsenalPlayersApi.Data;
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Model;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IArsenalPlayerRepository, SqliteArsenalPlayerRepository>();
builder.Services.AddScoped<ArsenalPlayerService>();
builder.Services.AddDbContext<ArsenalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ArsenalDbContext>();
    context.Database.Migrate();

    if (!context.Players.Any())
    {
        context.Players.AddRange(
            new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 },
            new ArsenalPlayer { Id = "a2", Name = "Rice", Country = "England", Age = 26 },
            new ArsenalPlayer { Id = "a3", Name = "Calafiori", Country = "Italy", Age = 24 }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
