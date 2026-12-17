using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zabooks.Data;
using Zabooks.Models;

namespace Zabooks.Controllers;

public class CatalogController : Controller
{
    private readonly ApplicationDbContext _db;
    public CatalogController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int[]? categories, string? q, int page = 1)
    {
        const int pageSize = 16;
        var query = _db.Books.Include(b => b.Author).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(b => b.Title.Contains(q) || b.Author!.Name.Contains(q));

        if (categories != null && categories.Length > 0)
            query = query.Where(b => b.BookCategories.Any(bc => categories.Contains(bc.CategoryId)));

        var total = await query.CountAsync();
        var books = await query.OrderByDescending(b => b.RatingAvg)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Categories = await _db.Categories.ToListAsync();
        ViewBag.SelectedCategories = categories ?? Array.Empty<int>();
        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        ViewBag.Query = q;
        return View(books);
    }
}
