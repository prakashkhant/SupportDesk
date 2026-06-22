using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Helpers;
using SupportDesk.Models;
using System;
using System.Security.Claims;
public class AccountController : Controller
{
    private readonly SupportDeskDbContext _context;

    public AccountController(SupportDeskDbContext context)
    {
        _context = context;
    }

    // 👉 GET: Login Page
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Login(string Username, string PasswordHash)
    {
        var user = _context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Username == Username
                              && u.PasswordHash == PasswordHash
                              && u.IsActive);

        if (user == null)
        {
            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim("FullName", user.Name),
        new Claim(ClaimTypes.Role, user.Role.RoleName),
        new Claim("UserId", user.UserId.ToString())
    };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        HttpContext.Session.SetString("Name", user.Name);
        HttpContext.Session.SetString("Role", user.Role.RoleName);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        // LOGIN LOG
        LogHelper.AddLog(
            _context,
            user.UserId,
            "Login",
            user.Username + " logged into system"
        );

        // REDIRECT
        if (user.Role.RoleName == "Admin")
            return RedirectToAction("Index", "Admin");

        if (user.Role.RoleName == "Manager")
            return RedirectToAction("Index", "Manager");

        return RedirectToAction("Index", "Employee");
    }
    // 👉 Logout
    public async Task<IActionResult> Logout()
    {
        var userId = _context.Users.FirstOrDefault(x => x.Username == User.Identity.Name)?.UserId ?? 0;
        LogHelper.AddLog(
            _context,
            userId,
            "Logout",
            User.Identity.Name + " logged out of system"
        );

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );
        return RedirectToAction("Login");
    }
}