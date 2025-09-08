using BackendAssignment.Services;
using BackendAssignment.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TracksController : ControllerBase
    {
        private readonly IService<TracksModel> _tracks;

        public TracksController(IService<TracksModel> tracks)
        {
            _tracks = tracks;
        }

        [HttpPost]
        public async Task<IActionResult> PostStudent(TracksModel track)
        {
            var result = await _tracks.PostAsync(track);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _tracks.GetAllAsync();
            return new OkObjectResult(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetArtist(string name)
        {
            var result = await _tracks.GetByNameAsync(name);
            if (result != null)
                return new OkObjectResult(result);

            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TracksModel track)
        {
            var result = await _tracks.PutAsync(id, track);
            if (result != null)
            {
                return new OkObjectResult(track);
            }

            return new NotFoundResult();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _tracks.DeleteAsync(id))
                return new NoContentResult();

            return new NotFoundResult();
        }
    }
}
