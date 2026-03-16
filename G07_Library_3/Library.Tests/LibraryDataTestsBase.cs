using Library.Data;
using Library.Domain;
using Library.Repositories;
using Library.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests;

public abstract class RepositoryTestBase
{
    protected LibraryDbContext _context;
    protected IUnitOfWork _unitOfWork;

    [SetUp]
    public void SetUp()
    {
        _context = TestDbContextFactory.CreateInMemoryContext();
        _unitOfWork = new UnitOfWork(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _unitOfWork.Dispose();
    }
}