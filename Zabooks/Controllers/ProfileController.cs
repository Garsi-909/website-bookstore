using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zabooks.Data;
using Zabooks.Models;
using Zabooks.Services;

namespace Zabooks.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    public ProfileController(ApplicationDbContext db) => _db = db;

    public static readonly string[] AllowedAvatars = { "avatar1.png","avatar2.png","avatar3.png","avatar4.png","avatar5.png","avatar6.png" };

    private int UserId => int.Parse(User.FindFirstValue(AuthClaims.UserId)!);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _db.Users.FindAsync(UserId);
        if (user == null) return NotFound();
        var reviewsCount = await _db.Reviews.CountAsync(r => r.UserId == UserId);
        ViewBag.ReviewsCount = reviewsCount;
        ViewBag.Avatars = AllowedAvatars;
        return View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string nickname, string? avatar)
    {
        var user = await _db.Users.FindAsync(UserId);
        if (user == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(nickname) && nickname != user.Nickname)
        {
          
            if (await _db.Users.AnyAsync(u => u.Nickname == nickname && u.Id != UserId))
            {
                TempData["Error"] = "Никнейм уже занят";
                return RedirectToAction("Index");
            }
            user.Nickname = nickname.Trim();
        }
        if (avatar != null && AllowedAvatars.Contains(avatar))
            user.Avatar = avatar;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Профиль обновлён";
        return RedirectToAction("Index");
    }
}
