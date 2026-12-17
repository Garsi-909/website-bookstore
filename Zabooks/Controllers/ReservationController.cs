using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zabooks.Data;
using Zabooks.Models;
using Zabooks.Services;

namespace Zabooks.Controllers;

[Authorize]
public class ReservationController : Controller
{
    private readonly ApplicationDbContext _db;
    public ReservationController(ApplicationDbContext db) => _db = db;
    private int UserId => int.Parse(User.FindFirstValue(AuthClaims.UserId)!);
    private string Role => User.FindFirstValue(AuthClaims.Role) ?? "customer";

    // Страница подтверждения брони
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        if (Role == "manager") return Forbid();
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.UserId == UserId);
        if (cart == null || !cart.Items.Any()) return RedirectToAction("Index", "Cart");
        var user = await _db.Users.FindAsync(UserId);
        ViewBag.Phone = user?.Phone;
        return View(cart);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(string phone)
    {
        if (Role == "manager") return Forbid();
        if (string.IsNullOrWhiteSpace(phone))
        {
            TempData["Error"] = "Укажите номер телефона";
            return RedirectToAction("Checkout");
        }
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.UserId == UserId);
        if (cart == null || !cart.Items.Any()) return RedirectToAction("Index", "Cart");

        var user = await _db.Users.FindAsync(UserId);
        user!.Phone = phone;

        var reservation = new Reservation
        {
            UserId = UserId,
            StoreId = cart.StoreId,
            Phone = phone,
            Status = "pending",
            TotalAmount = cart.Items.Sum(i => i.Book!.Price * i.Quantity),
            ExpiresAt = DateTime.UtcNow.AddDays(2),
            Items = cart.Items.Select(i => new ReservationItem
            {
                BookId = i.BookId, Quantity = i.Quantity, Price = i.Book!.Price
            }).ToList()
        };
        _db.Reservations.Add(reservation);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
        return RedirectToAction("Success", new { id = reservation.Id });
    }

    public async Task<IActionResult> Success(int id)
    {
        var res = await _db.Reservations.Include(r => r.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == UserId);
        if (res == null) return NotFound();
        return View(res);
    }

    // Менеджер: смена статуса
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        if (Role != "manager" && Role != "admin") return Forbid();
        if (status != "pending" && status != "ready" && status != "issued" && status != "cancelled") return BadRequest();
        var res = await _db.Reservations.FindAsync(id);
        if (res == null) return NotFound();
        res.Status = status;
        await _db.SaveChangesAsync();
        return RedirectToAction("Index", "Cart");
    }
}
