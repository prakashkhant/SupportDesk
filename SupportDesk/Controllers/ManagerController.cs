using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Rotativa.AspNetCore;
using SupportDesk.Helpers;
using SupportDesk.Models;
using SupportDesk.Models.ViewModels;
namespace SupportDesk.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly SupportDeskDbContext _context;

        public ManagerController(SupportDeskDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var vm = new ManagerDashboardVM();

            // Service Requests
            vm.TotalRequests = _context.ServiceRequests.Count();
            vm.PendingRequests = _context.ServiceRequests.Count(x => x.Status == "Pending");
            vm.ResolvedRequests = _context.ServiceRequests.Count(x => x.Status == "Resolved");

            // Incidents
            vm.TotalIncidents = _context.Incidents.Count();
            vm.OpenIncidents = _context.Incidents.Count(x => x.Status == "Open");
            vm.InProgressIncidents = _context.Incidents.Count(x => x.Status == "In Progress");
            vm.ResolvedIncidents = _context.Incidents.Count(x => x.Status == "Resolved");

            // Leaves
            vm.TotalLeaves = _context.Leaves.Count();
            vm.PendingLeaves = _context.Leaves.Count(x => x.Status == "Pending");
            vm.ApprovedLeaves = _context.Leaves.Count(x => x.Status == "Approved");

            // Latest Data
            vm.RecentRequests = _context.ServiceRequests
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            vm.RecentIncidents = _context.Incidents
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            vm.RecentLeaves = _context.Leaves
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();
            vm.TotalSalaryPaid = _context.Salaries
       .Select(x => (decimal?)x.FinalSalary)
       .Sum() ?? 0;

            string currentMonth = DateTime.Now.ToString("MMMM");
            int currentYear = DateTime.Now.Year;

            vm.ThisMonthPayroll = _context.Salaries
                .Where(x => x.Month == currentMonth
                         && x.Year == currentYear)
                .Select(x => (decimal?)x.FinalSalary)
                .Sum() ?? 0;

            vm.HighestPaidEmployee = _context.Salaries
                .Include(x => x.User)
                .OrderByDescending(x => x.FinalSalary)
                .FirstOrDefault();
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);
            LoadNotifications(user.UserId);
            return View(vm);
        }


        // ALL SERVICE REQUESTS
        public IActionResult Requests()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            ViewBag.Employees = _context.Users
                .Include(x => x.Department)
                .Include(x => x.Role)
                .Where(x => x.IsActive)
                .ToList();

            var requests = _context.ServiceRequests
                .Include(x => x.User)
                    .ThenInclude(x => x.Department)
                .Include(x => x.AssignedEmployee)
                    .ThenInclude(x => x.Department)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            LoadNotifications(user.UserId);

            return View(requests);
        }
        [HttpPost]
        public IActionResult AssignRequest(int requestId, int assignedTo)
        {
            var request = _context.ServiceRequests.Find(requestId);

            if (request != null)
            {
                request.AssignedTo = assignedTo;
                request.Status = "In Progress";
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                _context.SaveChanges();

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Assign Request",
                    "Manager assigned request ID " + request.RequestId
                );
            }

            return RedirectToAction("Requests");
        }
        // APPROVE REQUEST
        public IActionResult ApproveRequest(int id)
        {
            var request = _context.ServiceRequests.Find(id);

            if (request != null)
            {
                request.Status = "Approved";
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

               
                _context.SaveChanges();
                Helpers.LogHelper.AddLog(
                   _context,
                   manager.UserId,
                   "Approve Request",
                   "Manager approved request ID " + request.RequestId
               );
            }

            return RedirectToAction("Requests");
        }

        // REJECT REQUEST
        public IActionResult RejectRequest(int id)
        {
            var request = _context.ServiceRequests.Find(id);

            if (request != null)
            {
                request.Status = "Rejected";

                _context.SaveChanges();
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Reject Request",
                    "Manager rejected request ID " + request.RequestId
                );
            }

            return RedirectToAction("Requests");
        }
        public IActionResult AssignedTasks(int page = 1)
        {
            int pageSize = 5;

            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            // SERVICE REQUESTS
            var tasks = _context.ServiceRequests
                .Include(x => x.User)
                .Include(x => x.Service)
                .Where(x => x.AssignedTo == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // INCIDENTS
            var incidents = _context.Incidents
                .Include(x => x.User)
                .Where(x => x.AssignedTo == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // PAGINATION
            ViewBag.CurrentPage = page;

            ViewBag.TotalTaskPages = (int)Math.Ceiling(
                _context.ServiceRequests
                .Count(x => x.AssignedTo == user.UserId)
                / (double)pageSize
            );

            ViewBag.TotalIncidentPages = (int)Math.Ceiling(
                _context.Incidents
                .Count(x => x.AssignedTo == user.UserId)
                / (double)pageSize
            );

            ViewBag.Incidents = incidents;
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

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Resolve Task",
                    "Manager resolved task"
                );
            }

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

            return RedirectToAction("AssignedTasks");
        }

        // MANAGER LEAVES
        public IActionResult MyLeaves()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var leaves = _context.Leaves
                .Where(x => x.UserId == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(leaves);
        }
        public IActionResult ApproveLeave(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null)
            {
                leave.Status = "Approved";

                // NOTIFICATION
                Notification notification = new Notification()
                {
                    UserId = leave.UserId,
                    Title = "Leave Approved",
                    Message = "Your leave request has been approved.",

                    Url = "/Employee/Leaves",

                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _context.Notifications.Add(notification);

                _context.SaveChanges();

                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Approve Leave",
                    "Manager approved leave request."
                );
            }

            return RedirectToAction("Leaves");
        }

        public IActionResult RejectLeave(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null)
            {
                leave.Status = "Rejected";

                // NOTIFICATION
                Notification notification = new Notification()
                {
                    UserId = leave.UserId,
                    Title = "Leave Rejected",
                    Message = "Your leave request has been rejected.",

                    Url = "/Employee/Leaves",

                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _context.Notifications.Add(notification);

                _context.SaveChanges();
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Reject Leave",
                    "Manager rejected leave request"
                );
            }

            return RedirectToAction("Leaves");
        }
        // APPLY LEAVE PAGE
        public IActionResult ApplyLeave()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            LoadNotifications(user.UserId);

            return View();
        }
        [HttpPost]
        public IActionResult ApplyLeave(Leave leave)
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            if (!ModelState.IsValid)
            {
                LoadNotifications(user.UserId);

                return View(leave);
            }

            leave.UserId = user.UserId;
            leave.Status = "Pending";
            leave.LeaveType = "Manager";
            leave.CreatedDate = DateTime.Now;

            _context.Leaves.Add(leave);

            _context.SaveChanges();

            return RedirectToAction("MyLeaves");
        }
        // LEAVES WITH PAGINATION
        public IActionResult Leaves(int page = 1)
        {
            int pageSize = 10;

            var data = _context.Leaves
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalLeaves = _context.Leaves.Count();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalLeaves / (double)pageSize);

            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            LoadNotifications(user.UserId);

            return View(data);
        }

        // EMPLOYEE MANAGEMENT
        public IActionResult Employees()
        {
            var username = User.Identity.Name;

            var loggedInManager = _context.Users
                .FirstOrDefault(x => x.Username == username);

            ViewBag.Roles = _context.Roles.ToList();
            ViewBag.Departments = _context.Departments.ToList();

            ViewBag.LoggedInManagerId = loggedInManager.UserId;

            var employees = _context.Users
                .Include(x => x.Role)
                .Include(x => x.Department)
                .OrderByDescending(x => x.UserId)
                .ToList();
            LoadNotifications(loggedInManager.UserId);
            return View(employees);
        }

        [HttpPost]
        public IActionResult UpdateEmployee(User model)
        {
            var username = User.Identity.Name;

            var loggedInManager = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var user = _context.Users.Find(model.UserId);

            if (user != null)
            {
                // DO NOT CHANGE ADMIN
                if (user.RoleId == 1)
                {
                    TempData["Error"] = "Admin cannot be modified.";
                    return RedirectToAction("Employees");
                }

                // DO NOT CHANGE LOGGED IN MANAGER
                if (user.UserId == loggedInManager.UserId)
                {
                    TempData["Error"] = "You cannot modify your own account.";
                    return RedirectToAction("Employees");
                }
                if (user.RoleId == 2 && user.DepartmentId != model.DepartmentId)
                {
                    TempData["Error"] = "Manager department cannot be changed.";

                    return RedirectToAction("Employees");
                }
                user.RoleId = model.RoleId;
                user.DepartmentId = model.DepartmentId;
                Console.WriteLine(model.DepartmentId);
                _context.SaveChanges();

                TempData["Success"] = "Employee updated successfully.";
            }

            return RedirectToAction("Employees");
        }

        public IActionResult DeleteEmployee(int id)
        {
            var username = User.Identity.Name;

            var loggedInManager = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var user = _context.Users.Find(id);

            if (user != null)
            {
                // DO NOT DELETE ADMIN
                if (user.RoleId == 1)
                {
                    TempData["Error"] = "Admin cannot be deleted.";
                    return RedirectToAction("Employees");
                }

                // DO NOT DELETE LOGGED IN MANAGER
                if (user.UserId == loggedInManager.UserId)
                {
                    TempData["Error"] = "You cannot delete your own account.";
                    return RedirectToAction("Employees");
                }

                _context.Users.Remove(user);

                _context.SaveChanges();
                Helpers.LogHelper.AddLog(
    _context,
    loggedInManager.UserId,
    "Delete Employee",
    "Deleted employee " + user.Name
);
                TempData["Success"] = "Employee deleted successfully.";
            }

            return RedirectToAction("Employees");
        }


        // ================= DEPARTMENT MANAGEMENT =================

        // DEPARTMENT LIST
        public IActionResult Departments()
        {
            var departments = _context.Departments
                .Include(x => x.Users)
                .OrderByDescending(x => x.DepartmentId)
                .ToList();
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            LoadNotifications(user.UserId);
            return View(departments);
        }

        // ADD DEPARTMENT PAGE
        public IActionResult AddDepartment()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            _context.Departments.Add(department);

            _context.SaveChanges();
            var username = User.Identity.Name;

            var manager = _context.Users
                .FirstOrDefault(x => x.Username == username);

            Helpers.LogHelper.AddLog(
                _context,
                manager.UserId,
                "Add Department",
                "Manager added new department"
            );

            TempData["Success"] = "Department added successfully.";

            return RedirectToAction("Departments");
        }
        // EDIT DEPARTMENT PAGE
        public IActionResult EditDepartment(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        [HttpPost]
        public IActionResult EditDepartment(Department department)
        {
            var data = _context.Departments.Find(department.DepartmentId);

            if (data != null)
            {
                data.DepartmentName = department.DepartmentName;

                _context.SaveChanges();

                TempData["Success"] = "Department updated successfully.";
            }

            return RedirectToAction("Departments");
        }

        // DELETE DEPARTMENT
        public IActionResult DeleteDepartment(int id)
        {
            var department = _context.Departments
                .Include(x => x.Users)
                .FirstOrDefault(x => x.DepartmentId == id);

            if (department != null)
            {
                // PREVENT DELETE IF EMPLOYEES EXIST
                if (department.Users.Any())
                {
                    TempData["Error"] = "Department contains employees.";

                    return RedirectToAction("Departments");
                }

                _context.Departments.Remove(department);

                _context.SaveChanges();
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Delete Department",
                    "Manager deleted department"
                );

                TempData["Success"] = "Department deleted successfully.";
            }

            return RedirectToAction("Departments");
        }

        // VIEW EMPLOYEES OF DEPARTMENT
        public IActionResult DepartmentEmployees(int id)
        {
            var department = _context.Departments
                .Include(x => x.Users)
                    .ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.DepartmentId == id);

            return View(department);
        }
        public IActionResult AssetRequests()
        {
            var data = _context.AssetRequests
                .Include(x => x.User)
                .OrderByDescending(x => x.RequestDate)
                .ToList();
            
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            LoadNotifications(user.UserId);

            return View(data);
        }

        public IActionResult ApproveAsset(int id)
        {
            var request = _context.AssetRequests.Find(id);

            if (request != null)
            {
                request.Status = "Approved";

                _context.SaveChanges();
            }

            return RedirectToAction("AssetRequests");
        }

        public IActionResult RejectAsset(int id)
        {
            var request = _context.AssetRequests.Find(id);

            if (request != null)
            {
                request.Status = "Rejected";

                _context.SaveChanges();
            }

            return RedirectToAction("AssetRequests");
        }



        public IActionResult Incidents()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            ViewBag.Employees = _context.Users
                .Where(x => x.RoleId != 1)
                .ToList();

            var incidents = _context.Incidents
                .Include(x => x.AssignedEmployee)
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            LoadNotifications(user.UserId);

            return View(incidents);
        }
        [HttpPost]
        public IActionResult AssignIncident(int incidentId, int assignedTo)
        {
            var incident = _context.Incidents
                .FirstOrDefault(x => x.IncidentId == incidentId);

            if (incident != null)
            {
                incident.AssignedTo = assignedTo;

                incident.Status = "In Progress";

                var assignedUser = _context.Users
                    .FirstOrDefault(x => x.UserId == assignedTo);

                Notification notification = new Notification()
                {
                    UserId = assignedTo,
                    Title = "New Incident Assigned",
                    Message = incident.Title,

                    Url = assignedUser.RoleId == 2
                        ? "/Manager/IncidentChat/" + incident.IncidentId
                        : "/Employee/IncidentChat/" + incident.IncidentId,

                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _context.Notifications.Add(notification);

                _context.SaveChanges();
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Assign Incident",
                    "Manager assigned incident ID " + incident.IncidentId
                );
            }

            return RedirectToAction("Incidents");
        }
        public IActionResult ResolveIncident(int id)
        {
            var incident = _context.Incidents.Find(id);

            if (incident != null)
            {
                incident.Status = "Resolved";

                _context.SaveChanges();
                var username = User.Identity.Name;

                var manager = _context.Users
                    .FirstOrDefault(x => x.Username == username);

                Helpers.LogHelper.AddLog(
                    _context,
                    manager.UserId,
                    "Resolve Incident",
                    "Manager resolved incident ID " + incident.IncidentId
                );
            }

            return RedirectToAction("Incidents");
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

            if (incident.CreatedBy != user.UserId &&
                incident.AssignedTo != user.UserId)
            {
                return Unauthorized();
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
                Title = "New Message",
                Message = incident.Title,

                Url = receiver.RoleId == 2
                    ? "/Manager/IncidentChat/" + incident.IncidentId
                    : "/Employee/IncidentChat/" + incident.IncidentId,

                IsRead = false,
                CreatedDate = DateTime.Now
            };

            _context.Notifications.Add(notification);

            _context.SaveChanges();
            Helpers.LogHelper.AddLog(
    _context,
    user.UserId,
    "Send Message",
    "Manager sent incident message"
);
            return RedirectToAction("IncidentChat", new { id = incidentId });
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

            // ONLY ASSIGNED EMPLOYEE
            if (incident.CreatedBy != user.UserId &&
     incident.AssignedTo != user.UserId)
            {
                return Unauthorized();
            }
            LoadNotifications(user.UserId);
            return View(incident);
        }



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

            await _context.SaveChangesAsync();

            return RedirectToAction("MyIncidents");
        }
        public IActionResult MyIncidents()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incidents = _context.Incidents
                .Include(x => x.AssignedEmployee)
                .Where(x => x.CreatedBy == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
            LoadNotifications(user.UserId);
            return View(incidents);
        }
        public IActionResult AssignedIncidents()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            var incidents = _context.Incidents
                .Include(x => x.User)
                .Include(x => x.AssignedEmployee)
                .Where(x => x.AssignedTo == user.UserId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            LoadNotifications(user.UserId);

            return View(incidents);
        }
        public IActionResult IncidentDetails(int id)
        {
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

        private bool IsHRManager()
        {
            var username = User.Identity.Name;

            var user = _context.Users
                .FirstOrDefault(x => x.Username == username);

            return user != null && user.DepartmentId == 2;
        }
       
        public IActionResult AddSalary()
        {
            if (!IsHRManager())
            {
                return Unauthorized();
            }

            ViewBag.Users = _context.Users
                .Where(x => x.RoleId != 1)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AddSalary(Salary salary)
        {
            if (!IsHRManager())
            {
                return Unauthorized();
            }

            salary.FinalSalary =
                salary.BasicSalary +
                salary.Bonus -
                salary.Deduction;

            salary.CreatedDate = DateTime.Now;
            bool exists = _context.Salaries.Any(x =>
    x.UserId == salary.UserId &&
    x.Month == salary.Month &&
    x.Year == salary.Year);

            if (exists)
            {
                TempData["Error"] = "Salary already exists for this month.";

                return RedirectToAction("Salaries");
            }
            _context.Salaries.Add(salary);

            _context.SaveChanges();

            return RedirectToAction("Salaries");
        }
        // SALARIES WITH PAGINATION + DESCENDING
        public IActionResult Salaries(string search, int page = 1)
        {
            if (!IsHRManager())
            {
                return Unauthorized();
            }

            int pageSize = 10;

            var query = _context.Salaries
                .Include(x => x.User)
                .Where(x =>
                    search == null ||
                    x.User.Name.Contains(search));

            var data = query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalRecords = query.Count();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            ViewBag.Search = search;

            return View(data);
        }
        public IActionResult DownloadSalarySlip(int id)
        {
            if (!IsHRManager())
            {
                return Unauthorized();
            }

            var salary = _context.Salaries
                .Include(x => x.User)
                    .ThenInclude(x => x.Department)
                .FirstOrDefault(x => x.SalaryId == id);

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