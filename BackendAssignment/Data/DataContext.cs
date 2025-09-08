using BackendAssignment.Data.Entities;
using BackendAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendAssignment.Data
{
    public class DataContext : DbContext
    {
        public DataContext()
        {

        }

        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public virtual DbSet<ArtistEntity> Artist { get; set; }
        public virtual DbSet<AlbumEntity> Albums { get; set; }
        public virtual DbSet<TrackEntity> Tracks { get; set; }
    }
}
