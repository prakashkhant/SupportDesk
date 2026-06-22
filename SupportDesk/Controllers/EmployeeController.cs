using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using SupportDesk.Helpers;
using SupportDesk.Models;
using SupportDesk.Models.ViewModels;

namespace SupportDesk.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly SupportDeskDbContext _context;

        public EmployeeController(SupportDeskDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var vm = new EmployeeDashboardVM();

            // ================= REQUESTS =================

            vm.TotalRequests = _context.ServiceRequests
                .Count(x => x.UserId == user.UserId);

            vm.PendingRequests = _context.ServiceRequests
                .Count(x =>
                    x.UserId == user.UserId &&
                    x.Status == "Pending");

            vm.ResolvedRequests = _context.ServiceRequests
                .Count(x =>
                    x.UserId == user.UserId &&
                    x.Status == "Resolved");

            // ================= INCIDENTS =================

            vm.TotalIncidents = _context.Incidents
     .Count(x => x.CreatedBy == user.UserId);

            vm.OpenIncidents = _context.Incidents
                .Count(x =>
                    x.CreatedBy == user.UserId &&
                    x.Status == "Open");

            // ================= LEAVES =================

            vm.TotalLeaves = _context.Leaves
                .Count(x => x.UserId == user.UserId);

            // ================= RECENT REQUESTS =================

            vm.RecentRequests = _context.ServiceRequests
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            // ================= RECENT INCIDENTS =================


            vm.RecentIncidents = _context.Incidents
                .Where(x => x.CreatedBy == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            // ================= RECENT LEAVES =================

            vm.RecentLeaves = _context.Leaves
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();
            var latestSalary = _context.Salaries
    .Where(x => x.UserId == user.UserId)
    .OrderByDescending(x => x.Year)
    .ThenByDescending(x => x.Month)
    .FirstOrDefault();

            if (latestSalary != null)
            {
                vm.LastSalary = latestSalary.FinalSalary;
            }
            LoadNotifications(user.UserId);
            return View(vm);
        }
        public IActionResult Services()
        {
            var services = _context.Services
                .Include(x => x.Category)
                .ToList();
            var username = User.Identity.Name;
            var user = _context.Users.FirstOrDefault(x => x.Username == username);
            if (user != null)
            {
                LoadNotifications(user.UserId);
            }
            return View(services);
        }

        public IActionResult CreateRequest(int id)
        {
            var service = _context.Services
                .Include(x => x.Category)
                .FirstOrDefault(x => x.ServiceId == id);
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user != null)
            {
                LoadNotifications(user.UserId);
            }
            return View(service);
        }
        [HttpPost]
        [HttpPost]
        public IActionResult CreateRequest(int serviceId, string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                ModelState.AddModelError("description", "Description is required");
            }
            else if (description.Length < 10)
            {
                ModelState.AddModelError("description", "Description must be at least 10 characters");
            }

            var service = _context.Services
                .Include(x => x.Category)
                .FirstOrDefault(x => x.ServiceId == serviceId);

            if (!ModelState.IsValid)
            {
                return View(service);
            }

            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user != null)
            {
                var hrEmployee = _context.Users
                    .FirstOrDefault(x => x.DepartmentId == 2);

                ServiceRequest request = new ServiceRequest()
                {
                    UserId = user.UserId,
                    ServiceId = serviceId,
                    Description = description,
                    Status = "Pending",
                    CreatedDate = DateTime.Now,
                    AssignedTo = hrEmployee != null
                                    ? hrEmployee.UserId
                                    : null
                };

                _context.ServiceRequests.Add(request);

                _context.SaveChanges();

                LogHelper.AddLog(
                    _context,
                    user.UserId,
                    "Create Service Request",
                    "Employee created service request."
                );
            }

            return RedirectToAction("Requests");
        }
        public IActionResult Requests()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = _context.ServiceRequests

                // Employee Details
                .Include(x => x.User)

                // Service Details
                .Include(x => x.Service)
                    .ThenInclude(x => x.Category)

                // Assigned Employee / Manager
                .Include(x => x.AssignedEmployee)

                .Where(x => x.UserId == user.UserId)

                .OrderByDescending(x => x.CreatedDate)

                .ToList();
            LoadNotifications(user.UserId);
            return View(requests);
        }
        public IActionResult AssignedTasks()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            ViewBag.Incidents = _context.Incidents
    .Where(x => x.AssignedTo == user.UserId)
    .OrderByDescending(x => x.CreatedDate)
    .ToList();

            var tasks = _context.ServiceRequests
                            .Include(x => x.User)
                .Include(x => x.Service)
                .Where(x => x.AssignedTo == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
            LoadNotifications(user.UserId);
            return View(tasks);
        }
        public IActionResult ResolveTask(int id)
        {
            var task = _context.ServiceRequests.Find(id);

            if (task != null)
            {
                task.Status = "Resolved";

                _context.SaveChanges();
                var username = User.Identity.Name;

                var user = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                LogHelper.AddLog(
                    _context,
                    user.UserId,
                    "Resolve Task",
                    "Resolved service request ID " + task.RequestId
                );
            }
            //LoadNotifications(user.UserId);
            return RedirectToAction("AssignedTasks");
        }

        public IActionResult NotSolved(int id)
        {
            var task = _context.ServiceRequests.Find(id);

            if (task != null)
            {
                task.Status = "Pending";

                _context.SaveChanges();
            }
            //LoadNotifications(user.UserId);
            return RedirectToAction("AssignedTasks");
        }

        //leaves 
        // LEAVE LIST
        public IActionResult Leaves()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var leaves = _context.Leaves
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
            LoadNotifications(user.UserId);
            return View(leaves);
        }

        // APPLY LEAVE PAGE
        public IActionResult ApplyLeave()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user != null)
            {
                LoadNotifications(user.UserId);
            }

            return View();
        }

        // SAVE LEAVE
        [HttpPost]
        public IActionResult ApplyLeave(Leave leave)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // SET VALUES BEFORE VALIDATION
            leave.UserId = user.UserId;
            leave.Status = "Pending";
            leave.LeaveType = "Employee";
            leave.CreatedDate = DateTime.Now;

            if (leave.ToDate < leave.FromDate)
            {
                ModelState.AddModelError("ToDate",
                    "To Date cannot be less than From Date");
            }

            if (!ModelState.IsValid)
            {
                return View(leave);
            }

            _context.Leaves.Add(leave);

            _context.SaveChanges();

            LogHelper.AddLog(
                _context,
                user.UserId,
                "Apply Leave",
                "Employee applied for leave"
            );

            return RedirectToAction("Leaves");
        }
        public IActionResult MyAssets()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var assets = _context.Assets
                .Where(x => x.AssignedTo == user.UserId)
                .ToList();
            LoadNotifications(user.UserId);
            return View(assets);
        }


        [HttpPost]
        public IActionResult RequestAsset(AssetRequest request)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            request.UserId = user.UserId;
            request.Status = "Pending";
            request.RequestDate = DateTime.Now;

            _context.AssetRequests.Add(request);

            _context.SaveChanges();

            return RedirectToAction("AssetHistory");
        }
        public IActionResult AssetHistory()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var data = _context.AssetRequests
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.RequestDate)
                .ToList();
            LoadNotifications(user.UserId);
            return View(data);
        }

        public IActionResult RequestAsset()
        {
            return View();
        }

        // incidents

        public IActionResult CreateIncident()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateIncident(Incident incident, IFormFile ImageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(incident);
            }

            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            incident.CreatedBy = user.UserId;
            incident.Status = "Open";
            incident.CreatedDate = DateTime.Now;

            // IMAGE UPLOAD
            if (ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString()
                                  + Path.GetExtension(ImageFile.FileName);

                string folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/incidents"
                );

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                incident.ImagePath = "/incidents/" + fileName;
            }
            else
            {
                // DEFAULT IMAGE
                incident.ImagePath = "/incidents/default.png";
            }
            _context.Incidents.Add(incident);

            _context.SaveChanges();

            return RedirectToAction("Incidents");
        }
        public IActionResult Incidents()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incidents = _context.Incidents
                .Where(x => x.CreatedBy == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
            LoadNotifications(user.UserId);
            return View(incidents);
        }
        public IActionResult ResolveIncident(int id)
        {
            var incident = _context.Incidents.Find(id);

            if (incident != null)
            {
                incident.Status = "Resolved";

                _context.SaveChanges();
                var username = User.Identity.Name;

                var user = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                LogHelper.AddLog(
                    _context,
                    user.UserId,
                    "Resolve Incident",
                    "Resolved incident ID " + incident.IncidentId
                );
            }

            return RedirectToAction("AssignedTasks");
        }


        public IActionResult IncidentChat(int id)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incident = _context.Incidents
                .Include(x => x.User)
                .Include(x => x.AssignedEmployee)
                .Include(x => x.Messages)
                    .ThenInclude(x => x.Sender)
                .FirstOrDefault(x => x.IncidentId == id);

            if (incident == null)
            {
                return NotFound();
            }

            // ONLY CREATOR + ASSIGNED EMPLOYEE
            if (incident.CreatedBy != user.UserId &&
                incident.AssignedTo != user.UserId)
            {
                return Unauthorized();
            }
            LoadNotifications(user.UserId);
            return View(incident);
        }
        [HttpPost]
        public IActionResult SendIncidentMessage(int incidentId, string message)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incident = _context.Incidents
                .FirstOrDefault(x => x.IncidentId == incidentId);

            if (incident == null)
            {
                return NotFound();
            }

            // ONLY CREATOR + ASSIGNED EMPLOYEE
            if (incident.CreatedBy != user.UserId &&
                incident.AssignedTo != user.UserId)
            {
                return Unauthorized();
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                return RedirectToAction("IncidentChat", new { id = incidentId });
            }

            if (message.Length > 300)
            {
                return RedirectToAction("IncidentChat", new { id = incidentId });
            }
            IncidentMessage msg = new IncidentMessage()
            {
                IncidentId = incidentId,
                SenderId = user.UserId,
                Message = message,
                SentAt = DateTime.Now
            };

            _context.IncidentMessages.Add(msg);
            int receiverId = incident.CreatedBy == user.UserId
    ? incident.AssignedTo.Value
    : incident.CreatedBy;
            var receiver = _context.Users
                .FirstOrDefault(x => x.UserId == receiverId);

            Notification notification = new Notification()
            {
                UserId = receiverId,
                Title = "New Incident Message",
                Message = incident.Title,

                Url = receiver.RoleId == 2
                    ? "/Manager/IncidentChat/" + incident.IncidentId
                    : "/Employee/IncidentChat/" + incident.IncidentId,

                IsRead = false,
                CreatedDate = DateTime.Now
            };
            _context.Notifications.Add(notification);
            _context.SaveChanges();
            LogHelper.AddLog(
    _context,
    user.UserId,
    "Send Message",
    "Sent message in incident chat"
);

            return RedirectToAction("IncidentChat", new { id = incidentId });
        }

        public IActionResult IncidentDetails(int id)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incident = _context.Incidents
                .Include(x => x.User)
                .Include(x => x.AssignedEmployee)
                .FirstOrDefault(x => x.IncidentId == id);

            if (incident == null)
            {
                return NotFound();
            }

            return View(incident);
        }
        private void LoadNotifications(int userId)
        {
            ViewBag.Notifications = _context.Notifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            ViewBag.NotificationCount = _context.Notifications
                .Count(x => x.UserId == userId && !x.IsRead);
        }
        public IActionResult ReadNotification(int id)
        {
            var notification = _context.Notifications.Find(id);

            if (notification != null)
            {
                notification.IsRead = true;

                _context.SaveChanges();

                return Redirect(notification.Url);
            }

            return RedirectToAction("Index");
        }

        public IActionResult MySalary()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var salaries = _context.Salaries
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            LoadNotifications(user.UserId);

            return View(salaries);
        }

        public IActionResult DownloadSalarySlip(int id)
        {
            var username = User.Identity.Name;
            var user = _context.Users
            .FirstOrDefault(x => x.Username == username);
            var salary = _context.Salaries
            .Include(x => x.User)
            .ThenInclude(x => x.Department)
            .FirstOrDefault(x =>
            x.SalaryId == id &&
            x.UserId == user.UserId);
            if (salary == null)
            {
                return NotFound();
            }
            return new ViewAsPdf("SalarySlipPdf", salary)
            {
                FileName = "SalarySlip_" + salary.User.Name + ".pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4
            };
        }
        }



    }