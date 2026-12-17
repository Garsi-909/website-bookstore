using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zabooks.Data;
using Zabooks.Models;
using Zabooks.Services;

namespace Zabooks.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    public CartController(ApplicationDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(AuthClaims.UserId)!);
    private string Role => User.FindFirstValue(AuthClaims.Role) ?? "customer";

    public async Task<IActionResult> Index()
    {
        if (Role == "manager")
        {
            var reservations = await _db.Reservations
                .Include(r => r.User)
                .Include(r => r.Items).ThenInclude(i => i.Book)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
            return View("ManagerReservations", reservations);
        }

        var cart = await GetOrCreateCartAsync();
        return View(cart);
    }

    private async Task<Cart> GetOrCreateCartAsync()
    {
        var cart = await _db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Book).ThenInclude(b => b!.Author)
            .FirstOrDefaultAsync(c => c.UserId == UserId);

        if (cart == null)
        {
            cart = new Cart { UserId = UserId, StoreId = 1 };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }
        return cart;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId, int storeId = 1)
    {
        if (Role == "manager") return Forbid();
        var cart = await GetOrCreateCartAsync();
        var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item != null) item.Quantity++;
        else cart.Items.Add(new CartItem { CartId = cart.Id, BookId = bookId, Quantity = 1 });
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Redirect(Request.Headers["Referer"].ToString() is { Length: > 0 } r ? r : "/Catalog");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int bookId)
    {
        var cart = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == UserId);
        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item != null)
        {
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeQty(int bookId, int delta)
    {
        var cart = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == UserId);
        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item != null)
        {
            item.Quantity = Math.Max(1, item.Quantity + delta);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}
