using Chinook.Api.Dtos;
using Chinook.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Api.Services;


public class TrackService
{
    private readonly ChinookContext _ctx;

    public TrackService(ChinookContext ctx)
    {
        _ctx = ctx;
    }


    public async Task<List<TrackDto>> GetAllTracks(BaseGetParams request)
    {
        var query = _ctx.Tracks.AsNoTracking();
        var search = request.Search;
        var page = (request.Page - 1) * request.PageSize;
        var pageSize = request.PageSize;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = $"%{search}%";

            query = query.Where(t =>
            EF.Functions.ILike(t.Name, s) ||
            (t.Album != null && EF.Functions.ILike(t.Album.Title, s)) ||
            (t.Album != null && t.Album.Artist != null && EF.Functions.ILike(t.Album.Artist.Name, s))
           );
        }

        var tracks = await query
        .OrderBy(t => t.TrackId)
        .Skip(page)
        .Take(pageSize)
        .Select(t => new TrackDto
        {
            TrackId = t.TrackId,
            Name = t.Name,
            MediaTypeId = t.MediaTypeId,
            GenreId = t.GenreId,
            Composer = t.Composer,
            Milliseconds = t.Milliseconds,
            Bytes = t.Bytes,
            Album = new AlbumDto
            {
                AlbumId = t.Album!.AlbumId,
                Title = t.Album!.Title,
                ArtistId = t.Album.ArtistId,
                Artist = new ArtistDto
                {
                    ArtistId = t.Album.Artist.ArtistId,
                    Name = t.Album.Artist.Name!
                }
            }
        })
        .ToListAsync();

        return tracks;
    }




    public async Task<TrackDto> GetByTrackIdAsync(int Id)
    {
        var t = await _ctx.Tracks
        .AsNoTracking()
        .Where(t => t.TrackId == Id)
        .Select(t => new TrackDto
        {
            TrackId = t.TrackId,
            Name = t.Name,
            MediaTypeId = t.MediaTypeId,
            GenreId = t.GenreId,
            Composer = t.Composer,
            Milliseconds = t.Milliseconds,
            Bytes = t.Bytes,
            Album = t.Album == null ? null : new AlbumDto
            {
                AlbumId = t.Album!.AlbumId,
                Title = t.Album!.Title,
                ArtistId = t.Album.ArtistId,
                Artist = new ArtistDto
                {
                    ArtistId = t.Album.Artist.ArtistId,
                    Name = t.Album.Artist.Name!
                }
            }
        }).FirstOrDefaultAsync();


        return t ?? throw new NullReferenceException("Track not found");
    }





}