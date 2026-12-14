using Microsoft.EntityFrameworkCore;
using ArsenalPlayersApi.Data;
using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;

namespace ArsenalPlayersApi.Repositories;

public class SqliteArsenalPlayerRepository : IArsenalPlayerRepository
{
    private readonly ArsenalDbContext _context;

    public SqliteArsenalPlayerRepository(ArsenalDbContext context)
    {
        _context = context;
    }

    public List<ArsenalPlayer> GetAll() => _context.Players.ToList();

    public ArsenalPlayer? GetById(string id) =>
        _context.Players.FirstOrDefault(p => p.Id == id);

    public void Add(ArsenalPlayer player)
    {
        _context.Players.Add(player);
        _context.SaveChanges();
    }

    public bool Delete(string id)
    {
        ArsenalPlayer? found = GetById(id);
        if (found is null) return false;

        _context.Players.Remove(found);
        _context.SaveChanges();
        return true;
    }

    public bool Edit(string id, ArsenalPlayer updated)
    {
        ArsenalPlayer? existing = GetById(id);
        if (existing is null) return false;

        existing.Name = updated.Name;
        existing.Country = updated.Country;
        existing.Age = updated.Age;
        _context.SaveChanges();
        return true;
    }
}