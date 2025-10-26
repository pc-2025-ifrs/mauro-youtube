using Microsoft.AspNetCore.Mvc;
using YouTubeAPI.Models;
using YouTubeAPI.Repositories;

namespace YouTubeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioRepository _repository;

        public ComentariosController(IComentarioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repository.GetAll());

        [HttpPost]
        public IActionResult Post([FromBody] Comentario comentario)
        {
            _repository.Add(comentario);
            return CreatedAtAction(nameof(GetAll), comentario);
        }
    }
}