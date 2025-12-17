using AgentLogApp.Data;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;

namespace AgentLogApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController(AppDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get(string programName)
        {
            if (string.IsNullOrEmpty(programName))
                return BadRequest("Program name is required.");

            var health = db.HealthChecks.SingleOrDefault(x => x.Program == programName);

            if (health == null)
                db.HealthChecks.Add(new Models.HealthCheckModel
                {
                    Program = programName,
                    DateTime = DateTime.Now,
                    Use = true
                });
            else
                health.DateTime = DateTime.Now;

            await db.SaveChangesAsync();

            return Ok(new { message = "Health check updated successfully", programName = programName, timestamp = DateTime.Now });
        }
    }
}
