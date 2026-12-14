

namespace ArsenalPlayerApi.Repositories;

using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;

public class InMemoryArsenalPlayerRepository : IArsenalPlayerRepository
{
    private readonly List<ArsenalPLayer> _arsenalPlayer =
    [
        new ArsenalPLayer{Id = "a1", Name = "Madueke", Age = 23, Country = "England"},
        new ArsenalPLayer{Id = "a2", Name = "Rice", Age = 26, Country = "England"},
        new ArsenalPLayer{Id = "a3", Name = "Calafiori", Age = 24, Country = "Italy"}
    ];

    public List<ArsenalPLayer> GetAll() => _arsenalPlayer;
    public ArsenalPLayer? GetById(string id) => _arsenalPlayer.FirstOrDefault(a => a.Id == id);
    public void Add(ArsenalPLayer arsenalPLayer) => _arsenalPlayer.Add(arsenalPLayer);


    public bool Delete(string id)
    {
        ArsenalPLayer? found = _arsenalPlayer.FirstOrDefault(a => a.Id == id);

        if (found is null)
        {
            return false;
        }
        return _arsenalPlayer.Remove(found);
    }

    public bool Edit(string id, ArsenalPLayer updated)
    {
        ArsenalPLayer? existing = _arsenalPlayer.FirstOrDefault(a => a.Id == id);

        if (existing is null)
        {
            return false;
        }

        existing.Name = updated.Name;
        existing.Age = updated.Age;
        existing.Country = updated.Country;

        return true;

    }



}
