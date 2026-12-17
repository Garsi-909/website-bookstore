using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zabooks.Models;

public class Book
{
    public int Id { get; set; }
    [Required] public string Title { get; set; } = "";
    public string? Isbn { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public int? PublisherId { get; set; }
    public Publisher? Publisher { get; set; }
    public int? FormatId { get; set; }
    public Format? Format { get; set; }
    public int? YearPublished { get; set; }
    public int? Pages { get; set; }
    [Column(TypeName="decimal(6,2)")] public decimal? Weight { get; set; }
    [Column(TypeName="decimal(10,2)")] public decimal Price { get; set; }
    [Column(TypeName="decimal(10,2)")] public decimal? OldPrice { get; set; }
    public string? CoverImage { get; set; }
    public string? Description { get; set; }
    [Column(TypeName="decimal(2,1)")] public decimal RatingAvg { get; set; }
    public int RatingCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<BookCategory> BookCategories { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<StoreInventory> Inventory { get; set; } = new();
}
