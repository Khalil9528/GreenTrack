using Microsoft.AspNetCore.Mvc;
using GreenTrack.Backend.Data;
using GreenTrack.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenTrack.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly GreenTrackContext _context;

        public ProjectsController(GreenTrackContext context)
        {
            _context = context;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
        {
            return await _context.Projects.Include(p => p.Pipelines).ToListAsync();
        }

        // POST: api/projects
        [HttpPost]
        public async Task<ActionResult<Project>> CreateProject(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProjects), new { id = project.Id }, project);
        }
    }
}
