namespace Zabooks.Models;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Country { get; set; }
    public string? Website { get; set; }
    public List<Book> Books { get; set; } = new();
}