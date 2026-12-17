using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zabooks.Data;
using Zabooks.Models;
using Zabooks.Services;

namespace Zabooks.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    public AdminController(ApplicationDbContext db) => _db = db;
    private bool IsAdmin => User.FindFirstValue(AuthClaims.Role) == "admin";

    public async Task<IActionResult> Index()
    {
        if (!IsAdmin) return Forbid();
        ViewBag.Users = await _db.Users.ToListAsync();
        ViewBag.Books = await _db.Books.Include(b => b.Author).ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(int userId, string role)
    {
        if (!IsAdmin) return Forbid();
        if (role != "customer" && role != "manager" && role != "admin") return BadRequest();
        var u = await _db.Users.FindAsync(userId);
        if (u == null) return NotFound();
        u.Role = role;
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBook(Book book)
    {
        if (!IsAdmin) return Forbid();
        if (book.Id == 0) _db.Books.Add(book);
        else _db.Books.Update(book);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBook(int id)
    {
        if (!IsAdmin) return Forbid();
        var b = await _db.Books.FindAsync(id);
        if (b != null) { _db.Books.Remove(b); await _db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }
}
