


using Chinook.Api.Dtos;
using Chinook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chinook.Api.Controllers;


[ApiController]
[Route("api/[controller]")]

public class TracksController : ControllerBase
{
    private readonly TrackService _trackService;

    public TracksController(TrackService trackService)
    {
        _trackService = trackService;
    }


    [HttpGet("get-all")]
    public async Task<List<TrackDto>> GetAllTracksAsync([FromQuery] BaseGetParams request)

    {
        var result = await _trackService.GetAllTracks(request);
        return result;
    }
}