using Microsoft.AspNetCore.Mvc;
namespace SupportDesk.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using SupportDesk.Models;
    using SupportDesk.Models.ViewModels;
    using System;

    [Authorize(Roles = "Admin")]

    public class AdminController : Controller
    {
        private readonly SupportDeskDbContext _context;

        public AdminController(SupportDeskDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var vm = new AdminDashboardVM();

            // ✅ Cards Data
            vm.TotalRequests = _context.ServiceRequests.Count();
            vm.PendingRequests = _context.ServiceRequests.Count(r => r.Status == "Pending");
            vm.ResolvedRequests = _context.ServiceRequests.Count(r => r.Status == "Resolved");

            vm.TotalIncidents = _context.Incidents.Count();
            vm.OpenIncidents = _context.Incidents.Count(i => i.Status == "Open");

            //vm.OpenIncidents = _context.Incidents.Count(x => x.Status == "Open");
            vm.InProgressIncidents = _context.Incidents.Count(x => x.Status == "In Progress");
            vm.ResolvedIncidents = _context.Incidents.Count(x => x.Status == "Resolved");

            vm.TotalLeaves = _context.Leaves.Count();

            // ✅ Tables (Latest 5)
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

            return View(vm);
        }


        public IActionResult ManagerLeaves()
        {
            var data = _context.Leaves
                .Include(x => x.User)
                .Where(x => x.LeaveType == "Manager")
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(data);
        }
        public IActionResult ApproveManagerLeave(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null)
            {
                leave.Status = "Approved";

                _context.SaveChanges();
                var adminId = _context.Users
    .FirstOrDefault(x => x.Username == User.Identity.Name)?.UserId ?? 0;

                Helpers.LogHelper.AddLog(
                    _context,
                    adminId,
                    "Approve Manager Leave",
                    "Admin approved manager leave"
                );
            }

            return RedirectToAction("ManagerLeaves");
        }

        public IActionResult RejectManagerLeave(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null)
            {
                leave.Status = "Rejected";

                _context.SaveChanges();
                var adminId = _context.Users
    .FirstOrDefault(x => x.Username == User.Identity.Name)?.UserId ?? 0;

                Helpers.LogHelper.AddLog(
                    _context,
                    adminId,
                    "Reject Manager Leave",
                    "Admin rejected manager leave"
                );
            }

            return RedirectToAction("ManagerLeaves");
        }

        // Assets
        public IActionResult Assets(string status, int page = 1)
        {
            int pageSize = 15;

            var data = _context.Assets
                .Include(x => x.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                data = data.Where(x => x.Status == status);
            }

            int totalRecords = data.Count();

            var assets = data
                .OrderByDescending(x => x.AssetId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.Status = status;

            return View(assets);
        }
        public IActionResult AddAsset()
        {
            return View();
        }

     
        [HttpPost]
        public IActionResult AddAsset(Asset asset)
        {
            if (!ModelState.IsValid)
            {
                return View(asset);
            }

            asset.Status = "Available";

            _context.Assets.Add(asset);

            _context.SaveChanges();
            var adminId = _context.Users
    .FirstOrDefault(x => x.Username == User.Identity.Name)?.UserId ?? 0;

            Helpers.LogHelper.AddLog(
                _context,
                adminId,
                "Add Asset",
                "Admin added new asset"
            );
            return RedirectToAction("Assets");
        }
        public IActionResult AssignAsset(int id)
        {
            var asset = _context.Assets.Find(id);

            ViewBag.Users = _context.Users.ToList();

            return View(asset);
        }

        [HttpPost]
        public IActionResult AssignAsset(int assetId, int userId)
        {
            var asset = _context.Assets.Find(assetId);

            if (asset != null)
            {
                asset.AssignedTo = userId;
                asset.Status = "Assigned";

                _context.SaveChanges();
                var adminId = _context.Users
    .FirstOrDefault(x => x.Username == User.Identity.Name)?.UserId ?? 0;

                Helpers.LogHelper.AddLog(
                    _context,
                    adminId,
                    "Assign Asset",
                    "Admin assigned asset"
                );
            }

            return RedirectToAction("Assets");
        }


        // EMPLOYEES PAGE WITH PAGINATION
        public IActionResult Employees(int page = 1)
        {
            int pageSize = 5;

            var totalEmployees = _context.Users.Count();

            var employees = _context.Users
                .Include(x => x.Role)
                .Include(x => x.Department)
                .OrderByDescending(x => x.UserId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalEmployees / pageSize);

            return View(employees);
        }

        // ADD EMPLOYEE PAGE
        public IActionResult AddEmployee()
        {
            ViewBag.Roles = _context.Roles.ToList();
            ViewBag.Departments = _context.Departments.ToList();

            return View();
        }
        [HttpPost]
        public IActionResult AddEmployee(User user)
        {
            ModelState.Remove("Role");
            ModelState.Remove("Department");

            if (_context.Users.Any(x => x.Username == user.Username))
            {
                ModelState.AddModelError("Username", "Username already exists");
            }

            if (_context.Users.Any(x => x.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
            }

            if (_context.Users.Any(x => x.Phone == user.Phone))
            {
                ModelState.AddModelError("Phone", "Phone already exists");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _context.Roles.ToList();
                ViewBag.Departments = _context.Departments.ToList();

                return View(user);
            }

            user.CreatedDate = DateTime.Now;
            user.IsActive = true;

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Employee added successfully.";

            return RedirectToAction("Employees");
        }

        public IActionResult DeactivateEmployee(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                user.IsActive = false;
                _context.SaveChanges();
            }

            return RedirectToAction("Employees");
        }

        public IActionResult ActivateEmployee(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                user.IsActive = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Employees");
        }
        public IActionResult EmployeeDetails(int id)
        {
            var employee = _context.Users
                .Include(x => x.Role)
                .Include(x => x.Department)
                .FirstOrDefault(x => x.UserId == id);

            if (employee == null)
                return NotFound();

            var vm = new EmployeeDetailsVM();

            vm.Employee = employee;

            vm.TotalIncidents = _context.Incidents
                .Count(x => x.CreatedBy == id);

            vm.TotalRequests = _context.ServiceRequests
                .Count(x => x.UserId == id);

            vm.TotalLeaves = _context.Leaves
                .Count(x => x.UserId == id);

            vm.LastSalary = _context.Salaries
                .Where(x => x.UserId == id)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .Select(x => x.FinalSalary)
                .FirstOrDefault();

            vm.RecentIncidents = _context.Incidents
                .Where(x => x.CreatedBy == id)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            vm.RecentRequests = _context.ServiceRequests
                .Where(x => x.UserId == id)
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();

            return View(vm);
        }
        public IActionResult Logs(int page = 1)
        {
            int pageSize = 10;

            var totalLogs = _context.Logs.Count();

            var logs = _context.Logs
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = (int)Math.Ceiling(
                (double)totalLogs / pageSize
            );

            return View(logs);
        }
       
        public IActionResult DownloadLogs()
        {
            var logs = _context.Logs
                .Include(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            var builder = new System.Text.StringBuilder();

            builder.AppendLine("User,Action,Details,Date");

            foreach (var log in logs)
            {
                builder.AppendLine(
                    $"{log.User?.Name}," +
                    $"{log.Action}," +
                    $"{log.Details}," +
                    $"{log.CreatedDate}"
                );
            }

            return File(
                System.Text.Encoding.UTF8.GetBytes(builder.ToString()),
                "text/csv",
                "SystemLogs.csv"
            );
        }
    }

}
