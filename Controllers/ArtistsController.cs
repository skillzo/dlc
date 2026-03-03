using System.Text.Json;
using Chinook.Api.Dtos;
using Chinook.Api.Models;
using Chinook.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistsController : ControllerBase
{
    private readonly ArtistService _artistService;
    private readonly ChinookContext _ctx;

    public ArtistsController(ArtistService artistService, ChinookContext ctx)
    {
        _artistService = artistService;
        _ctx = ctx;
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<object>>> GetAll([FromQuery] BaseGetParams request) =>
        Ok(await _artistService.GetAllAsync(request));



    [HttpGet("get-album")]
    public async Task<ActionResult<List<GetAlbumDto>>> GetAlbumsAsync([FromQuery] GetAlbumParams request)
    {
        var query = _ctx.Albums.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = $"%{request.Search}%";
            query = query.Where(ab => EF.Functions.ILike(ab.Title, s));
        }

        var albums = await query
        .OrderBy(ab => ab.AlbumId)
        .Take(10)
        .Select(ab => new GetAlbumDto

        {
            AlbumId = ab.AlbumId,
            Title = ab.Title,
            ArtistName = ab.Artist.Name!,
            Tracks = request.IncludeTracks ? ab.Tracks
            .Select(t => new TracKAlbumkDto
            {
                Name = t.Name
            })
            .ToList()
            : null

        })
           .ToListAsync();

        return Ok(albums);
    }

    [HttpGet("albums/{id:int}/tracks")]
    public async Task<ActionResult> GetAlbumsTracks(int id, [FromQuery] GetAlbumParams request)
    {

        var duration = request.Duration;

        var albums = await _ctx.Albums
        .AsNoTracking()
        .Where(ab => ab.AlbumId == id)
        .Select(ab => new
        {
            AlbumId = ab.AlbumId,
            Title = ab.Title,

            Track = ab.Tracks
            .Where(t => !duration.HasValue || t.Milliseconds >= duration)
            .Select(t => new
            {
                TrackId = t.TrackId,
                Name = t.Name,
                Milliseconds = t.Milliseconds
            }).ToList()

        }).FirstOrDefaultAsync();


        if (albums == null) NotFound();

        return Ok(albums);

    }



    // tracks/{id:int}/name 
    [HttpPatch("tracks/{id:int}/name")]
    public async Task<ActionResult<string>> UpdateTrackName(
        int id,
     [FromBody] UpdateTrackDto model)
    {


        if (!ModelState.IsValid) return BadRequest(ModelState);

        var track = new Track { TrackId = id };

        _ctx.Attach(track);
        _ctx.Entry(track).Property(t => t.Name).CurrentValue = model.Name;
        _ctx.Entry(track).Property(t => t.Name).IsModified = true;

        var affected = await _ctx.SaveChangesAsync();

        if (affected == 0) return NotFound();

        return NoContent();
    }





    // PATCH /tracks/{id}/album Move Track to another Album 
    [HttpPatch("{id:int}")]
    public async Task<ActionResult> MoveTrackToAlbum(int id, int albumId)
    {
        try
        {
            var track = await _ctx.Tracks.FindAsync(id);
            if (track == null) return NotFound("Track Not Found");
            var album = await _ctx.Albums.FindAsync(albumId);
            if (album == null) return NotFound("Album Not Found");


            track.AlbumId = albumId;
            await _ctx.SaveChangesAsync();
            return StatusCode(200, "Track was moved");

        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }





    [HttpGet("{id:int}")]
    public async Task<ActionResult<Artist>> GetById(int id)
    {
        var artist = await _artistService.GetByIdAsync(id);
        return artist is null ? NotFound() : Ok(artist);
    }

}


