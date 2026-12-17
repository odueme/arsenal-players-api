namespace AnimalApi.Services;

using AnimalApi.Models;
using AnimalApi.Repositories;

public class AnimalService
{
    private readonly IAnimalRepository _repository;

    public AnimalService(IAnimalRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Animal> OfSpecies(string species) =>
    _repository.GetAll().Where(a => a.Species == species);

    public Animal? Oldest() =>
    _repository.GetAll().OrderByDescending(a => a.Age).FirstOrDefault();

}