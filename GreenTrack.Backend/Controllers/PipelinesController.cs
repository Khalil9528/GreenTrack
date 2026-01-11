using Microsoft.AspNetCore.Mvc;
using GreenTrack.Backend.Services;
using GreenTrack.Backend.Models;
using Microsoft.EntityFrameworkCore;
using GreenTrack.Backend.Data;
using System.Diagnostics;
using GreenTrack.Telemetry;


namespace GreenTrack.Backend.Controllers
{
    [ApiController]
    [Route("api/pipelines")]
    public class PipelineController : ControllerBase
    {
        private readonly PipelineService _service;
        private readonly GreenTrackContext _context;

        public PipelineController(PipelineService service, GreenTrackContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost("add-from-git")]
        public IActionResult AddFromGit([FromBody] string gitUrl)
        {
            try
            {
                _service.AddProjectFromGitAsync(gitUrl);
                //_service.AddProjectFromGit(gitUrl);
                return Ok("Projet et pipelines analysés et stockés avec succès !");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur : {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pipeline>>> GetPipelines()
        {
            return await _context.Pipelines.Include(p => p.Project).ToListAsync();
        }

        [HttpGet("pipline/{name}")]
        public async Task<ActionResult<IEnumerable<Pipeline>>> GetHistoryByName(string name)
        {
            var pipeline = await _context.Pipelines.FirstOrDefaultAsync(p => p.Name == name);
            if (pipeline == null) return NotFound();

            var histories = await _context.Pipelines
                                .Where(h => h.Id == pipeline.Id)
                                .OrderBy(h => h.RunDate)
                                .ToListAsync();

            return Ok(histories);
        }

        [HttpGet("{id}/history")]
        public async Task<ActionResult<IEnumerable<Pipeline>>> GetHistory(int id)
        {
            var histories = await _context.Pipelines
                                .Where(h => h.Id == id)
                                .OrderByDescending(h => h.RunDate)
                                .ToListAsync();
            return Ok(histories);
        }



        [HttpGet("{name}/historique")]
        public async Task<ActionResult<IEnumerable<Pipeline>>> GetHistory(string name)
        {
            var histories = await _context.Pipelines
                                .Where(h => h.Name == name)
                                .OrderByDescending(h => h.RunDate)  
                                .ToListAsync();
            return Ok(histories);
        }


    }
}
