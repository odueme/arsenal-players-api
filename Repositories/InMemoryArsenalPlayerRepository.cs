

namespace ArsenalPlayerApi.Repositories;

using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
public class InMemoryArsenalPlayerRepository : IArsenalPlayerRepository
{
    private readonly List<ArsenalPlayer> _arsenalPlayer =
    [
        new ArsenalPlayer{Id = "a1", Name = "Madueke", Age = 23, Country = "England"},
        new ArsenalPlayer{Id = "a2", Name = "Rice", Age = 26, Country = "England"},
        new ArsenalPlayer{Id = "a3", Name = "Calafiori", Age = 24, Country = "Italy"}
    ];

    public List<ArsenalPlayer> GetAll() => _arsenalPlayer;
    public ArsenalPlayer? GetById(string id) => _arsenalPlayer.FirstOrDefault(a => a.Id == id);
    public void Add(ArsenalPlayer arsenalPlayer) => _arsenalPlayer.Add(arsenalPlayer);


    public bool Delete(string id)
    {
        ArsenalPlayer? found = _arsenalPlayer.FirstOrDefault(a => a.Id == id);

        if (found is null)
        {
            return false;
        }
        return _arsenalPlayer.Remove(found);
    }

    public bool Edit(string id, ArsenalPlayer updated)
    {
        ArsenalPlayer? existing = _arsenalPlayer.FirstOrDefault(a => a.Id == id);

        if (existing is null)
        {
            return false;
        }
        existing.Id = updated.Id;
        existing.Name = updated.Name;
        existing.Age = updated.Age;
        existing.Country = updated.Country;

        return true;

    }



}
