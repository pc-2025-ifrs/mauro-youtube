using Microsoft.AspNetCore.Mvc;
using YouTubeAPI.Models;
using YouTubeAPI.Repositories;

namespace YouTubeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CriadoresController : ControllerBase
    {
        private readonly ICriadorRepository _repository;

        public CriadoresController(ICriadorRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repository.GetAll());

        [HttpPost]
        public IActionResult Post([FromBody] Criador criador)
        {
            _repository.Add(criador);
            return CreatedAtAction(nameof(GetAll), criador);
        }
    }
}