
using AnimalApi.Models;
using AnimalApi.Repositories;

public class InMemoryAnimalRepository : IAnimalRepository
{
    private readonly List<Animal> _animals = [

new Animal { Id ="a1", Species= "dog",Name ="lola",Age =2 },
new Animal { Id ="a2", Species= "dog",Name ="gus",Age= 9},
new Animal { Id ="a3", Species= "cat",Name ="snow",Age =1 },
new Animal { Id ="a4", Species= "bird",Name ="flappy",Age =3 },
    ];
    public List<Animal> GetAll() => _animals;
    public Animal? GetById(string id) =>
    _animals.FirstOrDefault(a => a.Id == id);
        public void Add(Animal animal) => _animals.Add(animal);

    public bool Delete(string id)
    {
        Animal? found = GetById(id);

        if (found is null)
        {
            return false;
        }

        return _animals.Remove(found);
    }
}