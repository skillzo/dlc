using Chinook.Api.Models;

namespace Chinook.Api.Dtos;

public class ArtistDto
{
    public int ArtistId { get; set; }
    public string Name { get; set; } = null!;

}


public class ArtistAlbumDto
{
    public int AlbumId { get; set; }
    public string Title { get; set; } = null!;
}


public class ArtistWithAlubmDto : ArtistDto
{
    public List<ArtistAlbumDto> Albums { get; set; } = null!;
}

