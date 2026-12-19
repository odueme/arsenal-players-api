using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Services;
using ArsenalPlayersApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IArsenalPlayerRepository, SqliteArsenalPlayerRepository>();
builder.Services.AddScoped<ArsenalPlayerService>();
builder.Services.AddDbContext<ArsenalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

var forwardedHeaders = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeaders.KnownNetworks.Clear();
forwardedHeaders.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeaders);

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

// API docs, in every environment — this is a portfolio project, the docs are the point
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("Arsenal Players API"));

// Anyone landing on the bare URL gets the docs
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();