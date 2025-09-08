using BackendAssignment.Data;
using BackendAssignment.Data.Entities;
using BackendAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendAssignment.Services
{
    public class ArtistService : IService<ArtistModel>
    {
        private readonly DataContext context;

        public ArtistService(DataContext context)
        {
            this.context = context;
        }

        public async Task<ArtistModel> PostAsync(ArtistModel model)
        {
            var foo = await context.Artist.AnyAsync(x => x.ArtistName == model.ArtistName);

            if (!foo)
            {
                var artistEntity = await context.Artist.FirstOrDefaultAsync();

                artistEntity = new ArtistEntity
                {
                    ArtistName = model.ArtistName,
                };

                context.Artist.Add(artistEntity);
                await context.SaveChangesAsync();

                return new ArtistModel { ArtistId = artistEntity.ArtistId, ArtistName = model.ArtistName };
            }

            return null!;
        }
        

        public async Task<List<ArtistModel>> GetAllAsync()
        {
            var numberOfAlbums = context.Albums.Count();

            var result = await context.Artist
                .Include(s => s.Albums)
                .Select(x => new ArtistModel
                {
                    ArtistId = x.ArtistId,
                    ArtistName = x.ArtistName,
                    NumberOfAlbums = numberOfAlbums
                })
                .ToListAsync();

            return result;
        }

        public async Task<IQueryable> GetByNameAsync(string name)
        {
            var artistId = context.Artist.Where(s => s.ArtistName == name).Select(x => x.ArtistId).ToList();
            int id = 0;

            foreach (var item in artistId)
                id = item;

            var numberOfAlbums = context.Albums.Count(x => x.ArtistId == id);

            if (await context.Albums.AnyAsync(x => x.ArtistId == id))
            {
                var result = from s in context.Artist
                             where s.ArtistName == name.ToLower()
                             join st in context.Albums
                             on s.ArtistId equals st.ArtistId
                             select new 
                             { 
                                 s.ArtistId, 
                                 s.ArtistName, 
                                 numberOfAlbums, 
                                 st.AlbumId, 
                                 st.AlbumName 
                             };

                return await Task.FromResult(result);
            }

            return await Task.FromResult(from s in context.Artist
                         where s.ArtistName == name.ToLower()
                         select new { s.ArtistId, s.ArtistName});
        }

        public async Task<ArtistModel> PutAsync(int id, ArtistModel model)
        {
            var artistEntity = await context.Artist
                .Where(x => x.ArtistId == id)
                .FirstOrDefaultAsync();

            if (artistEntity != null)
            {
                artistEntity.ArtistName = model.ArtistName;

                context.Entry(artistEntity).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return new ArtistModel();
            }

            return null!;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var trackEntity = await context.Tracks.Where(x => x.TrackId == id).FirstOrDefaultAsync();
            var albumEntity = await context.Albums.Where(x => x.AlbumId == id).FirstOrDefaultAsync();

            var artistEntity = await context.Artist.FindAsync(id);

            if (artistEntity != null)
            {
                context.Tracks.Remove(trackEntity);
                context.Albums.Remove(albumEntity);
                context.Artist.Remove(artistEntity);

                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
