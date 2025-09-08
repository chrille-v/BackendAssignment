using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendAssignment.Data.Entities
{
    public class AlbumEntity
    {
        [Key]
        public int AlbumId { get; set; }
        [Required]
        public string AlbumName { get; set; } = null!;

        [Required, ForeignKey("ArtistEntity")]
        public int ArtistId { get; set; }

        [InverseProperty("Albums")]
        public virtual ArtistEntity Artist { get; set; } = null!;

        [InverseProperty("Albums")]
        public virtual ICollection<TrackEntity> Tracks { get; set; } = null!;
    }
}
