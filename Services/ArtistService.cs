using AutoMapper;
using AutoMapper.QueryableExtensions;
using Chinook.Api.Dtos;
using Chinook.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Api.Services;

public class ArtistService
{
    private readonly ChinookContext _ctx;
    private readonly IMapper _mapper;

    public ArtistService(ChinookContext context, IMapper mapper)
    {
        _ctx = context;
        _mapper = mapper;
    }

    public async Task<List<ArtistWithAlubmDto>> GetAllAsync(BaseGetParams request)
    {
        // get artists with thier albums
        var page = (request.Page - 1) * request.PageSize;

        var query = _ctx.Artists.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = $"%{request.Search}%";
            query = query.Where(a => EF.Functions.ILike(a.Name!, s));
        }

        return await query
                .Skip(page)
                .Take(request.PageSize)
                .Select(a => new ArtistWithAlubmDto
                {
                    ArtistId = a.ArtistId,
                    Name = a.Name!,

                    Albums = a.Albums
                    .OrderBy(ab => ab.AlbumId)
                    .Select(ab => new ArtistAlbumDto
                    {
                        AlbumId = ab.ArtistId,
                        Title = ab.Title,
                    })
                    .ToList()

                })
                .ToListAsync();
    }


    public async Task<ArtistWithAlubmDto?> GetByIdAsync(int id)
    {
        return await _ctx.Artists
       .Where(a => a.ArtistId == id)
       .ProjectTo<ArtistWithAlubmDto>(_mapper.ConfigurationProvider)
       .FirstOrDefaultAsync();
    }








}



