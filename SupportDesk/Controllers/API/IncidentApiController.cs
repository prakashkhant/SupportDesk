using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Models;

namespace SupportDesk.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentApiController : ControllerBase
    {
        private readonly SupportDeskDbContext _context;

        public IncidentApiController(SupportDeskDbContext context)
        {
            _context = context;
        }

        // GET: api/IncidentApi
        [HttpGet]
        public IActionResult GetIncidents()
        {
            var data = _context.Incidents
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.IncidentId,
                    x.Title,
                    x.Description,
                    x.Priority,
                    x.Status,
                    x.ImagePath,
                    User = x.User.Name
                })
                .ToList();

            return Ok(data);
        }
    }
}