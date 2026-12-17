namespace Zabooks.Models;
public class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string? Phone { get; set; }
    public string? WorkHours { get; set; }
    public bool IsActive { get; set; } = true;
    public List<StoreInventory> Inventory { get; set; } = new();
}
public class StoreInventory { public int StoreId { get; set; } public Store? Store { get; set; } public int BookId { get; set; } public Book? Book { get; set; } public int Quantity { get; set; } }