using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zabooks.Data;
using Zabooks.Models;
using Zabooks.Services;

namespace Zabooks.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    public AccountController(ApplicationDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

    [HttpGet] public IActionResult Login(string? returnUrl = null) => View((object?)(returnUrl));
    [HttpGet] public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string username, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(username) || password.Length < 4)
        {
            ViewBag.Error = "Логин обязателен, пароль от 4 символов";
            return View();
        }
        if (await _db.Users.AnyAsync(u => u.Username == username))
        {
            ViewBag.Error = "Логин занят";
            return View();
        }
        // никнейм генерируется автоматически
        var nick = "user_" + Guid.NewGuid().ToString("N")[..6];
        var user = new User
        {
            Username = username,
            PasswordHash = PasswordHelper.Sha256(password),
            Nickname = nick,
            Avatar = "avatar1.png",
            Role = "customer"
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await SignInAsync(user);
        return Redirect(returnUrl ?? "/");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var hash = PasswordHelper.Sha256(password);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hash && u.IsActive);
        if (user == null)
        {
            ViewBag.Error = "Неверный логин или пароль";
            return View((object?)returnUrl);
        }
        user.LastLogin = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await SignInAsync(user);
        return Redirect(returnUrl ?? "/");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult AccessDenied() => View();

    private async Task SignInAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(AuthClaims.UserId, user.Id.ToString()),
            new(AuthClaims.Role, user.Role),
            new(AuthClaims.Login, user.Username),
            new(ClaimTypes.Name, user.Nickname)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
    }
}
