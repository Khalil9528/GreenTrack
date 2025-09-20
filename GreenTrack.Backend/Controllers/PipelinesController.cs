using Microsoft.AspNetCore.Mvc;
using GreenTrack.Backend.Services;

namespace GreenTrack.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PipelineController : ControllerBase
    {
        private readonly PipelineService _service;

        public PipelineController(PipelineService service)
        {
            _service = service;
        }

        [HttpPost("add-from-git")]
        public IActionResult AddFromGit([FromBody] string gitUrl)
        {
            try
            {
                _service.AddProjectFromGit(gitUrl);
                return Ok("Projet et pipelines analysés et stockés avec succès !");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur : {ex.Message}");
            }
        }
    }
}
