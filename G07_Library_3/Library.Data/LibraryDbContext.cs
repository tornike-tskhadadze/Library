using System;
using Microsoft.EntityFrameworkCore;
using Library.Domain;

namespace Library.Data;

public class LibraryDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=G07_Library_3;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureBook(modelBuilder);
        ConfigureAuthor(modelBuilder);
        ConfigureCategory(modelBuilder);
        ConfigureBookAuthorRelationship(modelBuilder);
    }

    private void ConfigureBook(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.ToTable("Books");

            book.HasKey(bookEntity => bookEntity.Id);

            book.Property(bookEntity => bookEntity.Title)
                .IsRequired()
                .HasMaxLength(50);

            book.Property(bookEntity => bookEntity.Annotation)
                .HasMaxLength(500)
                .IsRequired(false);

            book.Property(bookEntity => bookEntity.Price)
                .HasColumnType("decimal(10,2)");

            book.HasOne(bookEntity => bookEntity.Category)
                .WithMany()
                .HasForeignKey("CategoryId");
        });
    }

    private void ConfigureAuthor(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(author =>
        {
            author.ToTable("Authors");

            author.HasKey(authorEntity => authorEntity.Id);

            author.Property(authorEntity => authorEntity.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            author.Property(authorEntity => authorEntity.LastName)
                .IsRequired()
                .HasMaxLength(50);

            author.Property(authorEntity => authorEntity.DateOfBirth)
                .IsRequired();
        });
    }

    private void ConfigureCategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(category =>
        {
            category.ToTable("Categories");

            category.HasKey(categoryEntity => categoryEntity.Id);

            category.Property(categoryEntity => categoryEntity.Name)
                .IsRequired()
                .HasMaxLength(50);

            category.Property(categoryEntity => categoryEntity.Description)
                .HasMaxLength(500)
                .IsRequired(false); ;
        });
    }

    private void ConfigureBookAuthorRelationship(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
        .HasMany(book => book.Authors)
        .WithMany(author => author.Books)
        .UsingEntity(joinTable => joinTable.ToTable("BookAuthors"));
    }
}
