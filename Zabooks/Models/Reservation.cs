namespace Zabooks.Models;
public class Reservation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int StoreId { get; set; }
    public Store? Store { get; set; }
    public DateTime ReservationDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "pending"; // pending|confirmed|ready|issued|cancelled|expired
    public decimal TotalAmount { get; set; }
    public string? Comment { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? Phone { get; set; }  // ВАЖНО: привязанный телефон
    public List<ReservationItem> Items { get; set; } = new();
}
public class ReservationItem
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}