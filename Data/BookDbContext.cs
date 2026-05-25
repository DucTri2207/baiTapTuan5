using baiTapTuan5.Models;
using Microsoft.EntityFrameworkCore;

namespace baiTapTuan5.Data;

public class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Book");
            entity.Property(book => book.Title).HasMaxLength(150).IsRequired();
            entity.Property(book => book.Author).HasMaxLength(150).IsRequired();
            entity.Property(book => book.Price).HasPrecision(18, 0);
            entity.Property(book => book.Description).HasMaxLength(4000).IsRequired();
            entity.Property(book => book.Image).HasMaxLength(100).IsRequired();
            entity.HasOne(book => book.Category)
                .WithMany(category => category.Books)
                .HasForeignKey(book => book.CategoryId);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");
            entity.Property(category => category.CategoryName).HasMaxLength(100).IsRequired();
            entity.HasIndex(category => category.CategoryName).IsUnique();
        });
    }
}
