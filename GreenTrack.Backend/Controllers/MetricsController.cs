using Microsoft.AspNetCore.Mvc;
using GreenTrack.Backend.Services;
using GreenTrack.Backend.Models;
using Microsoft.EntityFrameworkCore;
using GreenTrack.Backend.Data;

namespace GreenTrack.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly PrometheusService _prometheus;

        public MetricsController(PrometheusService prometheus)
        {
            _prometheus = prometheus;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestMetrics()
        {
            var cpu = await _prometheus.QueryCpuCoresAsync("greentrack-api");
            var mem = await _prometheus.QueryMemoryBytesAsync("greentrack-api");
            return Ok(new { cpu, memoryMB = mem / 1024 / 1024 });
        }
    }
}