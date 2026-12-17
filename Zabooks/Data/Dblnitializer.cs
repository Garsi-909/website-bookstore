using Microsoft.EntityFrameworkCore;
using Zabooks.Models;

namespace Zabooks.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Users.AnyAsync()) return; 
        db.Formats.AddRange(new Format { Id=1, Name="Твёрдая обложка"}, new Format { Id=2, Name="Мягкая обложка" });
        db.Publishers.AddRange(new Publisher { Id=1, Name="АСТ"}, new Publisher { Id=2, Name="Эксмо"}, new Publisher { Id=3, Name="РОСМЭН" });
        db.Authors.AddRange(new Author { Id=1, Name="Фёдор Достоевский"}, new Author { Id=2, Name="Лев Толстой"}, new Author { Id=3, Name="Джордж Оруэлл"});
        db.Stores.AddRange(new Store { Id=1, Name="Филиал на Ульяновской", Address="ул. Ульяновская, 2" });
        await db.SaveChangesAsync();
    }
}
