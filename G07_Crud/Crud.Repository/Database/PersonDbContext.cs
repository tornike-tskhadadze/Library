using Crud.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Crud.Repository.Database;

public sealed class PersonDbContext : DbContext
{
    public PersonDbContext(DbContextOptions<PersonDbContext> options) : base(options) { }

    public DbSet<Person> Persons { get; set; }
    public DbSet<Document> Documents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurePerson(modelBuilder);
        ConfigureDocument(modelBuilder);
    }

    private static void ConfigurePerson(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.FirstName)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(p => p.LastName)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.HasMany(p => p.Documents)
                  .WithOne(d => d.Person)
                  .HasForeignKey("PersonId")
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Number)
                  .IsRequired()
                  .HasMaxLength(20);

            entity.Property(d => d.Type)
                  .HasConversion<byte>();
        });
    }
}
