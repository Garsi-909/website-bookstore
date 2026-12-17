using Microsoft.EntityFrameworkCore;
using Zabooks.Models;

namespace Zabooks.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> o) : base(o) {}

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Format> Formats => Set<Format>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreInventory> StoreInventory => Set<StoreInventory>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationItem> ReservationItems => Set<ReservationItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Authors
        b.Entity<Author>(e =>
        {
            e.ToTable("authors");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Bio).HasColumnName("bio");
            e.Property(x => x.BirthYear).HasColumnName("birth_year");
            e.Property(x => x.Country).HasColumnName("country");
        });

        // Books
        b.Entity<Book>(e =>
        {
            e.ToTable("books");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Title).HasColumnName("title");
            e.Property(x => x.Isbn).HasColumnName("isbn");
            e.Property(x => x.AuthorId).HasColumnName("author_id");
            e.Property(x => x.PublisherId).HasColumnName("publisher_id");
            e.Property(x => x.FormatId).HasColumnName("format_id");
            e.Property(x => x.YearPublished).HasColumnName("year_published");
            e.Property(x => x.Pages).HasColumnName("pages");
            e.Property(x => x.Weight).HasColumnName("weight").HasColumnType("decimal(6,2)");
            e.Property(x => x.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
            e.Property(x => x.OldPrice).HasColumnName("old_price").HasColumnType("decimal(10,2)");
            e.Property(x => x.CoverImage).HasColumnName("cover_image");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.RatingAvg).HasColumnName("rating_avg").HasColumnType("decimal(2,1)");
            e.Property(x => x.RatingCount).HasColumnName("rating_count");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");

            e.HasOne(x => x.Author).WithMany(a => a.Books).HasForeignKey(x => x.AuthorId);
            e.HasOne(x => x.Publisher).WithMany(p => p.Books).HasForeignKey(x => x.PublisherId);
            e.HasOne(x => x.Format).WithMany(f => f.Books).HasForeignKey(x => x.FormatId);
        });

        // Categories
        b.Entity<Category>(e =>
        {
            e.ToTable("categories");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.ParentId).HasColumnName("parent_id");
            e.HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId);
        });

        // BookCategory
        b.Entity<BookCategory>(e =>
        {
            e.ToTable("book_categories");
            e.HasKey(x => new { x.BookId, x.CategoryId });
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.CategoryId).HasColumnName("category_id");
            e.HasOne(x => x.Book).WithMany(bk => bk.BookCategories).HasForeignKey(x => x.BookId);
            e.HasOne(x => x.Category).WithMany(c => c.BookCategories).HasForeignKey(x => x.CategoryId);
        });

        // Publishers
        b.Entity<Publisher>(e =>
        {
            e.ToTable("publishers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Country).HasColumnName("country");
            e.Property(x => x.Website).HasColumnName("website");
        });

        // Formats
        b.Entity<Format>(e =>
        {
            e.ToTable("formats");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
        });

        // Users
        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Username).HasColumnName("username");
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
            e.Property(x => x.Nickname).HasColumnName("nickname");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.Avatar).HasColumnName("avatar");
            e.Property(x => x.Role).HasColumnName("role");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.LastLogin).HasColumnName("last_login");
        });

        // Carts
        b.Entity<Cart>(e =>
        {
            e.ToTable("carts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.StoreId).HasColumnName("store_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.UserId).IsUnique();
            e.HasOne(x => x.User).WithOne().HasForeignKey<Cart>(x => x.UserId);
            e.HasOne(x => x.Store).WithMany().HasForeignKey(x => x.StoreId);
        });

        // CartItems
        b.Entity<CartItem>(e =>
        {
            e.ToTable("cart_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CartId).HasColumnName("cart_id");
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.AddedAt).HasColumnName("added_at");
            e.HasIndex(x => new { x.CartId, x.BookId }).IsUnique();
            e.HasOne(x => x.Cart).WithMany(c => c.Items).HasForeignKey(x => x.CartId);
            e.HasOne(x => x.Book).WithMany().HasForeignKey(x => x.BookId);
        });

        // Reviews
        b.Entity<Review>(e =>
        {
            e.ToTable("reviews");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.Rating).HasColumnName("rating");
            e.Property(x => x.Title).HasColumnName("title");
            e.Property(x => x.Text).HasColumnName("text");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.IsApproved).HasColumnName("is_approved");
            e.HasIndex(x => new { x.BookId, x.UserId }).IsUnique();
            e.HasOne(x => x.Book).WithMany(bk => bk.Reviews).HasForeignKey(x => x.BookId);
            e.HasOne(x => x.User).WithMany(u => u.Reviews).HasForeignKey(x => x.UserId);
        });

        // Stores
        b.Entity<Store>(e =>
        {
            e.ToTable("stores");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Address).HasColumnName("address");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.WorkHours).HasColumnName("work_hours");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        // StoreInventory
        b.Entity<StoreInventory>(e =>
        {
            e.ToTable("store_inventory");
            e.HasKey(x => new { x.StoreId, x.BookId });
            e.Property(x => x.StoreId).HasColumnName("store_id");
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.HasOne(x => x.Store).WithMany(s => s.Inventory).HasForeignKey(x => x.StoreId);
            e.HasOne(x => x.Book).WithMany(bk => bk.Inventory).HasForeignKey(x => x.BookId);
        });

        // Reservations
        b.Entity<Reservation>(e =>
        {
            e.ToTable("reservations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.StoreId).HasColumnName("store_id");
            e.Property(x => x.ReservationDate).HasColumnName("reservation_date");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(10,2)");
            e.Property(x => x.Comment).HasColumnName("comment");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.HasOne(x => x.User).WithMany(u => u.Reservations).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Store).WithMany().HasForeignKey(x => x.StoreId);
        });

        // ReservationItems
        b.Entity<ReservationItem>(e =>
        {
            e.ToTable("reservation_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ReservationId).HasColumnName("reservation_id");
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
            e.HasOne(x => x.Reservation).WithMany(r => r.Items).HasForeignKey(x => x.ReservationId);
            e.HasOne(x => x.Book).WithMany().HasForeignKey(x => x.BookId);
        });
    }
}
