using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Models;

namespace SupportDesk.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileApiController : ControllerBase
    {
        private readonly SupportDeskDbContext _context;

        public MobileApiController(SupportDeskDbContext context)
        {
            _context = context;
        }

        // LOGIN API
        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users
                .Include(x => x.Role)
                .FirstOrDefault(x =>
                    x.Username == username &&
                    x.PasswordHash == password &&
                    x.IsActive);

            if (user == null)
            {
                return BadRequest("Invalid Username or Password");
            }

            return Ok(new
            {
                user.UserId,
                user.Name,
                user.Username,
                Role = user.Role.RoleName
            });
        }

        // EMPLOYEE INCIDENTS
        [HttpGet("employeeincidents/{id}")]
        public IActionResult EmployeeIncidents(int id)
        {
            var data = _context.Incidents
                .Where(x => x.CreatedBy == id)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.IncidentId,
                    x.Title,
                    x.Description,
                    x.Priority,
                    x.Status,
                    x.ImagePath
                })
                .ToList();

            return Ok(data);
        }

        // ALL INCIDENTS FOR MANAGER
        [HttpGet("allincidents")]
        public IActionResult AllIncidents()
        {
            var data = _context.Incidents
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.IncidentId,
                    x.Title,
                    x.Status,
                    x.Priority,
                    Employee = x.User.Name
                })
                .ToList();

            return Ok(data);
        }
    }
}