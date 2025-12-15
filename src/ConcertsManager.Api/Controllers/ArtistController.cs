using ConcertsManager.Application.DTOs;
using ConcertsManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConcertsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistController : ControllerBase
{
    private readonly IArtistService _service;

    public ArtistController(IArtistService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var artists = await _service.GetAllAsync();
        return Ok(artists);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ArtistDto artist)
    {
        var created = await _service.AddAsync(artist);
        return CreatedAtAction(nameof(Get), new { id = created.Name }, created);
    }
}
