using System.Runtime.Intrinsics.Arm;
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Services;
using Microsoft.EntityFrameworkCore;
using ArsenalPlayersApi.Data;
using ArsenalPlayersApi.Repositories;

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
