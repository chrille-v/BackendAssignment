using BackendAssignment.Models;
using BackendAssignment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistController : ControllerBase
    {
        private readonly IService<ArtistModel> _artist;

        public ArtistController(IService<ArtistModel> artist)
        {
            _artist = artist;
        }

        [HttpPost]
        public async Task<IActionResult> PostStudent(ArtistModel artist)
        {
            var result = await _artist.PostAsync(artist);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _artist.GetAllAsync();
            return new OkObjectResult(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetArtist(string name)
        {
            var result = await _artist.GetByNameAsync(name);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ArtistModel name)
        {
            var result = await _artist.PutAsync(id, name);
            if (result != null)
            {
                return new OkObjectResult(name);
            }

            return new NotFoundResult();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _artist.DeleteAsync(id))
                return new NoContentResult();

            return new NotFoundResult();
        }
    }
}
