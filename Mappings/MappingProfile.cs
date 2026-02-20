


using AutoMapper;
using Chinook.Api.Dtos;
using Chinook.Api.Models;

namespace Chinook.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Artist, ArtistWithAlubmDto>()
                .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums));
        CreateMap<Track, TrackDto>();
        CreateMap<Album, AlbumDto>();
    }
}