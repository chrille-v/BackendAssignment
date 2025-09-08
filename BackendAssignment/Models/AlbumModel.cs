using BackendAssignment.Data.Entities;

namespace BackendAssignment.Models
{
    public class AlbumModel
    {
        public int AlbumId { get; set; }
        public string AlbumName { get; set; } = null!;
        public int NumberOfTracks { get; set; }
        public int ArtistId { get; set; }
        
    }
}
