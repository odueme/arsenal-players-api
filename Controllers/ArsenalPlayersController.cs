
namespace ArsenalPlayerApi.Controllers;

using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ArsenalPlayerController : ControllerBase
{

    private readonly IArsenalPlayerRepository _arsenalPlayerRepository;
    private readonly ArsenalPlayerService _arsenalPlayerService;
    public ArsenalPlayerController(IArsenalPlayerRepository arsenalPlayerResitory, ArsenalPlayerService arsenalPlayerService)
    {
        _arsenalPlayerRepository = arsenalPlayerResitory;
        _arsenalPlayerService = arsenalPlayerService;
    }
    [HttpGet]
    public ActionResult<List<ArsenalPlayer>> GetAll()
    {
        return Ok(_arsenalPlayerRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<ArsenalPlayer> GetById(string id)
    {
        ArsenalPlayer? found = _arsenalPlayerRepository.GetById(id);
        if (found is null) return NotFound();
        return Ok(found);
    }

    [HttpPost]
    public ActionResult<ArsenalPlayer> CreateArsenalPlayer(ArsenalPlayer arsenalPlayer)
    {
        if (_arsenalPlayerRepository.GetById(arsenalPlayer.Id) is not null)
        {
            return BadRequest($"Arsenal player with id {arsenalPlayer.Id} already exists");
        }
        _arsenalPlayerRepository.Add(arsenalPlayer);
        return CreatedAtAction(nameof(GetById), new { id = arsenalPlayer.Id }, arsenalPlayer);
    }

    [HttpGet("search")]
    public ActionResult<List<ArsenalPlayer>> OfCountry([FromQuery] string country)
    {
        return Ok(_arsenalPlayerService.OfCountry(country).ToList());

    }

    [HttpGet("oldest")]
    public ActionResult<ArsenalPlayer> Oldest()
    {
        ArsenalPlayer? found = _arsenalPlayerService.Oldest();
        if (found is null)
        {
            return NotFound();
        }
        return Ok(found);
    }


    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        if (!_arsenalPlayerRepository.Delete(id)) return NotFound();
        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult Edit(string id, ArsenalPlayer updated)
    {
        if (!_arsenalPlayerRepository.Edit(id, updated)) return NotFound();
        return NoContent();
    }


}