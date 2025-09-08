using BackendAssignment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendAssignment.Data.Entities
{
    public class ArtistEntity : IArtist
    {
        [Key]
        public int ArtistId { get; set; }
        [Required, StringLength(50)]
        public string ArtistName { get; set; } = null!;
        public int NumberOfAlbums { get; set; }

        [InverseProperty("Artist")]
        public ICollection<AlbumEntity> Albums { get; set; } = null!;
    }
}
