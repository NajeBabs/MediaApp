using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MediaController(IMovieService movieService) => _movieService = movieService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MediaItem?>>> GetMediaItemsAsync()
    {
        var items = await _movieService.GetMediaItemsAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MediaItem>> GetMediaItemsByIdAsync(int id)
    {
        var item = await _movieService.GetMediaItemByIdAsync(id);
        
        if (item == null)
            return NotFound();
            
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<MediaItem>> AddMediaItemAsync(MediaItem mediaItem)
    {
        var createdItem = await _movieService.AddMediaItemAsync(mediaItem);
        return Created($"/api/media/{createdItem.Id}", createdItem);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMediaItemAsync(int id, MediaItem mediaItem)
    {
        // Validate ID matches
        if (id != mediaItem.Id)
            return BadRequest("ID in URL doesn't match ID in body");

        try
        {
            var updatedItem = await _movieService.UpdateMediaItemAsync(mediaItem);
            return Ok(updatedItem);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred while updating the media item");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMediaItemAsync(int id)
    {
        try
        {
            var deleted = await _movieService.DeleteMediaItemAsync(id);
            
            if (!deleted)
                return NotFound($"Media item with ID {id} not found");
                
            return NoContent(); // HTTP 204 - successful deletion
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred while deleting the media item");
        }
    }

}