using Microsoft.AspNetCore.Mvc;
using YouTubeAPI.Models;
using YouTubeAPI.Repositories;

namespace YouTubeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly IVideoRepository _repository;

        public VideosController(IVideoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repository.GetAll());

        [HttpPost]
        public IActionResult Post([FromBody] Video video)
        {
            _repository.Add(video);
            return CreatedAtAction(nameof(GetAll), video);
        }
    }
}