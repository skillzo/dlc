namespace Chinook.Api.Dtos;

public class AlbumDto
{
    public int AlbumId { get; set; }
    public string Title { get; set; } = null!;
    public int ArtistId { get; set; }
    public ArtistDto Artist { get; set; } = null!;
}



public class GetAlbumParams : BaseGetParams
{
    public int? ArtistId { get; set; }

    public int? Duration { get; set; }
}



public class GetAlbumDto
{
    public int AlbumId { get; set; }
    public string Title { get; set; } = null!;

    public string ArtistName { get; set; } = null!;
}