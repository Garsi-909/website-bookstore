namespace Zabooks.Models;
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Nickname { get; set; } = "user";
    public string? Phone { get; set; }
    public string Avatar { get; set; } = "avatar1.png";
    public string Role { get; set; } = "customer"; // customer | manager | admin
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }
    public List<Review> Reviews { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
}