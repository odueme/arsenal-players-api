using Microsoft.EntityFrameworkCore;
using ArsenalPlayerApi.Model;

namespace ArsenalPlayersApi.Data;

public class ArsenalDbContext : DbContext
{
    public ArsenalDbContext(DbContextOptions<ArsenalDbContext> options)
        : base(options) { }

    public DbSet<ArsenalPlayer> Players => Set<ArsenalPlayer>();
}