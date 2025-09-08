using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendAssignment.Data.Entities
{
    public class TrackEntity
    {
        [Key]
        public int TrackId { get; set; }
        public string TrackName { get; set; } = null!;

        public float TrackLength { get; set; }

        
        public int AlbumId { get; set; }

        [InverseProperty("Tracks")]
        [ForeignKey("AlbumId")]
        public virtual AlbumEntity Albums { get; set; } = null!;
    }
}
