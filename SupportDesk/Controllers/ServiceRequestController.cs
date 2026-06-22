using Microsoft.AspNetCore.Mvc;
using SupportDesk.Models;

public class ServiceRequestController : Controller
{
    private readonly SupportDeskDbContext _context;

    public ServiceRequestController(SupportDeskDbContext context)
    {
        _context = context;
    }

    public IActionResult Create(int id)
    {
        var service = _context.Services.Find(id);

        return View(service);
    }
}