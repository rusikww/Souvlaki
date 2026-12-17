using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Souvlaki.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration config;

    public AccountController(IConfiguration config)
    {
        this.config = config;
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string login, string password)
    {
        string? role = login switch
        {
            "admin" => "Admin",
            "cashier" => "Cashier",
            _ => null
        };

        string? expected = role == "Admin"
            ? config["SOUVLAKI_ADMIN_PASSWORD"]
            : config["SOUVLAKI_CASHIER_PASSWORD"];

        if (role == null || string.IsNullOrEmpty(expected) ||
            expected.Length < 8 || password != expected)
        {
            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, login),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    public IActionResult Denied()
    {
        return View();
    }
}
