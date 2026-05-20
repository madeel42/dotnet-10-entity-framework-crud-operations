using Microsoft.AspNetCore.Mvc;
using webapidotnetcore.Dtos;
using webapidotnetcore.Models;
using webapidotnetcore.Services;

namespace webapidotnetcore.Controllers;

[Route("api/[controller]")]
[ApiController]

public class VideoGameCharactersController(IVideoGameCharacterService service) : Controller
{

    [HttpGet]
    public async Task<ActionResult<List<CharacterResponse>>> GetCharacters()
    => Ok(await service.GetAllCharactersAsync());

    [HttpGet("{id}")]

    public async Task<ActionResult<CharacterResponse>> GetCharacterByIdAsync(int id)
    {
        var character = await service.GetCharacterByIdAsync(id);
        return character is null ? NotFound() : Ok(character);
    }
    
    [HttpPost]
    
    public async Task<ActionResult<CharacterResponse>> AddCharacterAsync(CreateCharacterRequest character)
    {
        var createCharacter = await service.AddCharacterAsync(character);
        return CreatedAtAction(nameof(GetCharacters), new { id = createCharacter.Id }, createCharacter);
    }
    
    [HttpPut("{id}")]
    
    public async Task<ActionResult<CharacterResponse>> UpdateCharacterAsync(int id, UpdateCharacterRequest character)
    {
        var update = await service.UpdateCharacterAsync(id,character);
        return update ? Ok(update) : NotFound();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult<CharacterResponse>> DeleteCharacterAsync(int id, UpdateCharacterRequest character)
    {
        var delete = await service.DeleteCharacterAsync(id);
        return delete ? Ok(delete) : NotFound();
    }
    
}