using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

[Area("Admin")]
public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(Admin admin)
    {
        if (ModelState.IsValid)
        {
            var user = _context.Admins.FirstOrDefault(u => u.Email == admin.Email);

            if (user != null)
            {
                // TODO: Replace this with a secure password verification method (e.g., BCrypt.Net)
                if (BCrypt.Net.BCrypt.Verify(admin.Password, user.Password))
                {
                    // Create claims for the authenticated user
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Email),
                        new Claim(ClaimTypes.Role, "Admin")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true, // Keep the user logged in across browser sessions
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
            }

            ModelState.AddModelError("", "Yanlış e-poçt və ya şifrə.");
        }

        return View(admin);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }
}