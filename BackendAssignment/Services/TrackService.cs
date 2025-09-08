using BackendAssignment.Data;
using BackendAssignment.Data.Entities;
using BackendAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendAssignment.Services
{
    public class TrackService : IService<TracksModel>
    {
        private readonly DataContext context;

        public TrackService (DataContext context)
        {
            this.context = context;
        }

        public async Task<TracksModel> PostAsync(TracksModel model)
        {
            var albumExists = await context.Albums.AnyAsync(x => x.AlbumId == model.AlbumId);

            if (!await context.Tracks.AnyAsync(x => x.TrackName == model.TrackName) && albumExists)
            {
                var trackEntity = await context.Tracks.FirstOrDefaultAsync(x => x.TrackName == model.TrackName);

                trackEntity = new TrackEntity
                {
                    TrackName = model.TrackName,
                    TrackLength = model.TrackLength,
                    AlbumId = model.AlbumId,
                };

                context.Tracks.Add(trackEntity);
                await context.SaveChangesAsync();

                var trackModel = new TracksModel
                {
                    TrackId = trackEntity.TrackId,
                    TrackName = model.TrackName,
                    AlbumId = model.AlbumId,
                };

                return trackModel;
            }

            return null!;
        }

        public async Task<List<TracksModel>> GetAllAsync()
        {
            var result = await context.Tracks
                .Select(x => new TracksModel
                {
                    TrackId = x.TrackId, 
                    TrackName = x.TrackName,
                    TrackLength = x.TrackLength
                })
                .ToListAsync();

            return result;
        }

        public async Task<IQueryable> GetByNameAsync(string name)
        {
            var result = from track in context.Tracks
                         where track.TrackName == name.ToLower()
                         join album in context.Albums on track.AlbumId equals album.AlbumId
                         join artist in context.Artist on album.ArtistId equals artist.ArtistId
                         select new
                         {
                             track.TrackId,
                             track.TrackName,
                             track.TrackLength,
                             album.AlbumName,
                             album.AlbumId,
                             artist.ArtistName,
                             artist.ArtistId
                         };

            return await Task.FromResult(result);
        }

        

        public async Task<TracksModel> PutAsync(int id, TracksModel model)
        {
            var trackEntity = await context.Tracks
                .Where(x => x.Equals(id))
                .FirstOrDefaultAsync();

            if (trackEntity != null)
            {
                trackEntity.TrackName = model.TrackName;
                trackEntity.TrackLength = model.TrackLength;

                context.Entry(trackEntity).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return new TracksModel();
            }

            return null!;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tracks = await context.Tracks.FindAsync(id);
            if (tracks != null)
            {
                context.Tracks.Remove(tracks);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
