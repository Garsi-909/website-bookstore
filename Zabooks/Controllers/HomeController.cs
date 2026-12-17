using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zabooks.Data;

namespace Zabooks.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Recommendations = await _db.Books.Include(b=>b.Author).OrderByDescending(b=>b.RatingAvg).Take(5).ToListAsync();
        ViewBag.New = await _db.Books.Include(b=>b.Author).OrderByDescending(b=>b.CreatedAt).Take(5).ToListAsync();
        ViewBag.Hits = await _db.Books.Include(b=>b.Author).OrderByDescending(b=>b.RatingCount).Take(5).ToListAsync();
        return View();
    }
}
