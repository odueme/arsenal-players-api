
namespace AnimalApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using AnimalApi.Models;
using AnimalApi.Repositories;
using AnimalApi.Services;



[ApiController]
[Route("api/[controller]")]
public class AnimalsController : ControllerBase
{

    private readonly IAnimalRepository _repository;
    private readonly AnimalService _animalService;

    public AnimalsController(IAnimalRepository repository, AnimalService animalService)
    {
        _repository = repository;
        _animalService = animalService;
    }




    [HttpGet]
    public ActionResult<List<Animal>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpGet("species/{species}")]
    public ActionResult<List<Animal>> GetSpecies(string species)
    {
        return Ok(_animalService.OfSpecies(species));
    }

    [HttpGet("{id}")]
    public ActionResult<Animal> GetById(string id)
    {
        Animal? found = _repository.GetById(id);
        if (found is null) return NotFound();
        return Ok(found);
    }

    [HttpPost]
    public ActionResult<Animal> Create(Animal animal)
    {
        if (_repository.GetById(animal.Id) is not null)
        {
            return BadRequest($"Ananimal with id {animal.Id}already exists");
        }
        _repository.Add(animal);
        return CreatedAtAction(nameof(GetById), new { id = animal.Id }, animal);
    }

    [HttpPut("{id}")]
    public IActionResult Update(string id, Animal updated)
    {
        Animal? existing = _repository.GetById(id);
        if (existing is null) return NotFound();

        existing.Species = updated.Species;
        existing.Name = updated.Name;
        existing.Age = updated.Age;
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        if (!_repository.Delete(id)) return NotFound();
        return NoContent();
    }

    [HttpGet("oldest")]
    public ActionResult<Animal> Oldest()
    {
        Animal? found = _animalService.Oldest();
        if (found is null)
        {
            return NotFound();
        }
        return Ok(found);
    }




}