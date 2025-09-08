using BackendAssignment.Models;
using BackendAssignment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlbumsController : ControllerBase 
    {
        private readonly IService<AlbumModel> _album;

        public AlbumsController(IService<AlbumModel> album)
        {
            _album = album;
        }

        [HttpPost]
        public async Task<IActionResult> PostAlbum(AlbumModel album)
        {
            var result = await _album.PostAsync(album);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _album.GetAllAsync();
            return new OkObjectResult(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetArtist(string name)
        {
            var result = await _album.GetByNameAsync(name);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AlbumModel album)
        {
            var result = await _album.PutAsync(id, album);
            if (result != null)
            {
                return new OkObjectResult(album);
            }

            return new NotFoundResult();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _album.DeleteAsync(id))
                return new NoContentResult();

            return new NotFoundResult();
        }
    }
}
