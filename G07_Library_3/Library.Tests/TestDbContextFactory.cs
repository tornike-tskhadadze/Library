using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests;

public static class TestDbContextFactory
{
    public static LibraryDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new LibraryDbContext(options);

        context.Database.EnsureCreated();

        return context;
    }
}