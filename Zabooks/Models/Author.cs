namespace Zabooks.Models;
public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Bio { get; set; }
    public int? BirthYear { get; set; }
    public string? Country { get; set; }
    public List<Book> Books { get; set; } = new();
}
