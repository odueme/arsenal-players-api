namespace AnimalApi.Repositories;

using AnimalApi.Models;


public interface IAnimalRepository
{
    List<Animal> GetAll();
    Animal? GetById(string id);
    bool Delete(string id);
    void Add(Animal animal);
}