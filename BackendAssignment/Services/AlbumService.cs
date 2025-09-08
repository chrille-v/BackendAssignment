using BackendAssignment.Data;
using BackendAssignment.Data.Entities;
using BackendAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendAssignment.Services
{
    public class AlbumService : IService<AlbumModel> 
    {
        private readonly DataContext context;

        public AlbumService(DataContext context)
        {
            this.context = context;
        }

        public async Task<AlbumModel> PostAsync(AlbumModel model)
        {
            // Check if artist exists. If not gives 400 code error.
            var artistExists = await context.Artist.AnyAsync(x => x.ArtistId == model.ArtistId);

            // Checks for album with the same name and there is an artist to connect to. 
            if (!await context.Albums.AnyAsync(x => x.AlbumName == model.AlbumName) && artistExists)
            {
                var albumEntity = await context.Albums.FirstOrDefaultAsync();

                albumEntity = new AlbumEntity
                {
                    AlbumName = model.AlbumName,
                    ArtistId = model.ArtistId,
                };

                context.Albums.Add(albumEntity);
                await context.SaveChangesAsync();

                return new AlbumModel
                {
                    AlbumName = model.AlbumName,
                    AlbumId = albumEntity.AlbumId,
                };
            }

            return null!;
        } 

        public async Task<List<AlbumModel>> GetAllAsync()
        {
            return await context.Albums
                .Include(x => x.Artist)
                .Select(album => new AlbumModel
                {
                    AlbumId = album.AlbumId,
                    AlbumName = album.AlbumName,
                    ArtistId = album.ArtistId,
                })
                .ToListAsync();
        }

        public async Task<IQueryable> GetByNameAsync(string name)
        {
            // Find albumId from name, then assign it to variable id.
            var albumId = await context.Albums
                .Where(s => s.AlbumName == name)
                .Select(s => s.AlbumId)
                .ToListAsync();

            int id = 0;

            foreach (var item in albumId)
                 id = item;

            // Count number of tracks in given album.
            int numberOfTracks = context.Tracks.Count(x => x.AlbumId == id);

            if (await context.Tracks.AnyAsync(x => x.AlbumId == id))
            {
                var result = from s in context.Albums
                             where s.AlbumName == name.ToLower()
                             join a in context.Artist on s.ArtistId equals a.ArtistId
                             join x in context.Tracks on s.AlbumId equals x.AlbumId
                             select new
                             {
                                 s.AlbumId,
                                 s.AlbumName,
                                 numberOfTracks,
                                 a.ArtistId,
                                 a.ArtistName,
                                 x.TrackId,
                                 x.TrackName,
                             };

                return await Task.FromResult(result);
            }

            return await Task.FromResult(from s in context.Albums
                                         where s.AlbumName == name.ToLower()
                                         join a in context.Artist on s.ArtistId equals a.ArtistId
                                         select new { s.AlbumId, s.AlbumName, a.ArtistId, a.ArtistName });
        }

        public async Task<AlbumModel> PutAsync(int id, AlbumModel model)
        {
            var albumEntity = await context.Albums.Where(x => x.AlbumId == id)
                .FirstOrDefaultAsync();

            if (albumEntity != null)
            {
                albumEntity.AlbumName = model.AlbumName;

                context.Entry(albumEntity).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return new AlbumModel();
            }

            return null!;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            TrackEntity? trackEntity = await context.Tracks
                .Where(x => x.TrackId == id)
                .FirstOrDefaultAsync();

            var albumEntity = await context.Albums.FindAsync(id);

            if (albumEntity != null)
            {
                context.Tracks.Remove(trackEntity);
                context.Albums.Remove(albumEntity);
                await context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
