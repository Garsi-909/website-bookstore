using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zabooks.Data;

namespace Zabooks.Controllers;

public class BookController : Controller
{
    private readonly ApplicationDbContext _db;
    public BookController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Details(int id)
    {
        var book = await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Format)
            .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
            .Include(b => b.Inventory)
            .Include(b => b.Reviews).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        return View(book);
    }
}
