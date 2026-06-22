using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Models;

[Authorize]
public class IncidentController : Controller
{
    private readonly SupportDeskDbContext _context;

    public IncidentController(SupportDeskDbContext context)
    {
        _context = context;
    }

    // =========================
    // EMPLOYEE INCIDENT LIST
    // =========================

    public IActionResult Index()
    {
        var username = User.Identity.Name;

        var user = _context.Users
            .FirstOrDefault(x => x.Username == username);

        if (User.IsInRole("Employee"))
        {
            var data = _context.Incidents
                .Include(x => x.AssignedEmployee)
                .Where(x => x.CreatedBy == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(data);
        }

        // MANAGER VIEW
        var incidents = _context.Incidents
            .Include(x => x.User)
            .Include(x => x.AssignedEmployee)
            .OrderByDescending(x => x.CreatedDate)
            .ToList();

        ViewBag.Employees = _context.Users
            .Where(x => x.Role.RoleName == "Employee")
            .ToList();

        return View("ManagerIncidents", incidents);
    }

    // =========================
    // CREATE INCIDENT PAGE
    // =========================

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Incident incident)
    {
        var username = User.Identity.Name;

        var user = _context.Users
            .FirstOrDefault(x => x.Username == username);

        incident.CreatedBy = user.UserId;

        incident.Status = "Open";

        incident.CreatedDate = DateTime.Now;

        _context.Incidents.Add(incident);

        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // =========================
    // DETAILS
    // =========================

    public IActionResult Details(int id)
    {
        var incident = _context.Incidents
            .Include(x => x.User)
            .Include(x => x.AssignedEmployee)
            .FirstOrDefault(x => x.IncidentId == id);

        ViewBag.Comments = _context.TicketComments
            .Where(x => x.IncidentId == id)
            .OrderByDescending(x => x.CreatedDate)
            .ToList();

        return View(incident);
    }

    // =========================
    // ADD COMMENT
    // =========================

    [HttpPost]
    public IActionResult AddComment(int incidentId, string commentText)
    {
        var username = User.Identity.Name;

        var user = _context.Users
            .FirstOrDefault(x => x.Username == username);

        TicketComment comment = new TicketComment()
        {
            UserId = user.UserId,
            IncidentId = incidentId,
            CommentText = commentText,
            CreatedDate = DateTime.Now
        };

        _context.TicketComments.Add(comment);

        _context.SaveChanges();

        return RedirectToAction("Details", new { id = incidentId });
    }

    // =========================
    // ASSIGN INCIDENT
    // =========================

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public IActionResult AssignIncident(int incidentId, int assignedTo)
    {
        var incident = _context.Incidents
            .FirstOrDefault(x => x.IncidentId == incidentId);

        if (incident != null)
        {
            incident.AssignedTo = assignedTo;

            incident.Status = "In Progress";

            Notification notification = new Notification()
            {
                UserId = assignedTo,
                Title = "New Incident Assigned",
                Message = "A new incident has been assigned to you.",
                IsRead = false,
                CreatedDate = DateTime.Now
            };

            _context.Notifications.Add(notification);

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // RESOLVE


    public IActionResult Resolve(int id)
    {
        var incident = _context.Incidents.Find(id);

        if (incident != null)
        {
            incident.Status = "Resolved";

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}