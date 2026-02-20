using Chinook.Api.Dtos;
using Chinook.Api.Models;
using Chinook.Api.Services;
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
    public async Task<ActionResult<List<GetAlbumDto>>> GetAlbumsAsync([FromQuery] string? search)
    {
        var query = _ctx.Albums.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = $"%{search}%";
            query = query.Where(ab => EF.Functions.ILike(ab.Title, s));
        }

        var albums = await query
        .OrderBy(ab => ab.AlbumId)
        .Take(10)
        .Select(ab => new GetAlbumDto

        {
            AlbumId = ab.AlbumId,
            Title = ab.Title,
            ArtistName = ab.Artist.Name!
        })
           .ToListAsync();

        return Ok(albums);
    }

    [HttpGet("albums/{id:int}/tracks")]
    public async Task<ActionResult> GetAlbumsTracks(int id, [FromQuery] GetAlbumParams request)
    {

        var duration = request.Duration;

        var albums = await _ctx.Albums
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
                Name = t.Name
            }).ToList()

        }).ToListAsync();

        return Ok(albums);
    }





    [HttpGet("{id:int}")]
    public async Task<ActionResult<Artist>> GetById(int id)
    {
        var artist = await _artistService.GetByIdAsync(id);
        return artist is null ? NotFound() : Ok(artist);
    }



}
