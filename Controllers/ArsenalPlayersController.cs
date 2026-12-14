
namespace ArsenalPlayerApi.Services;

using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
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
    public ActionResult<List<ArsenalPLayer>> GetAll()
    {
        return Ok(_arsenalPlayerRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<ArsenalPLayer> GetById(string id)
    {
        ArsenalPLayer? found = _arsenalPlayerRepository.GetById(id);
        if (found is null) return NotFound();
        return Ok(found);
    }

    [HttpPost]
    public ActionResult<ArsenalPLayer> CreateArsenalPlayer(ArsenalPLayer arsenalPLayer)
    {
        if (_arsenalPlayerRepository.GetById(arsenalPLayer.Id) is not null)
        {
            return BadRequest($"Arsenal player with id {arsenalPLayer.Id} already exists");
        }
        _arsenalPlayerRepository.Add(arsenalPLayer);
        return CreatedAtAction(nameof(GetById), new { id = arsenalPLayer.Id }, arsenalPLayer);
    }

    [HttpGet("search")]
    public ActionResult<List<ArsenalPLayer>> OfCountry([FromQuery] string country)
    {
        return Ok(_arsenalPlayerService.OfCountry(country).ToList());

    }

    [HttpGet("oldest")]
    public ActionResult<ArsenalPLayer> Oldest()
    {
        ArsenalPLayer? found = _arsenalPlayerService.Oldest();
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
    public IActionResult Edit(string id, ArsenalPLayer updated)
    {
        if (!_arsenalPlayerRepository.Edit(id, updated)) return NotFound();
        return NoContent();
    }


}