namespace BackendAssignment.Models
{
    public class TracksModel
    {
        public int TrackId { get; set; }
        public string TrackName { get; set; } = null!;
        public float TrackLength { get; set; }
        public int AlbumId { get; set; }
    }
}
