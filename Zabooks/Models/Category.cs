namespace Zabooks.Models;
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public List<Category> Children { get; set; } = new();
    public List<BookCategory> BookCategories { get; set; } = new();
}
public class BookCategory { public int BookId { get; set; } public Book? Book { get; set; } public int CategoryId { get; set; } public Category? Category { get; set; } }