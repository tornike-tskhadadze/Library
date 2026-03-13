using Microsoft.EntityFrameworkCore;
using Library.Data;
using Library.Domain;
using Library.Repositories.Interfaces;

namespace Library.Tests;

[TestFixture]
public class LibraryDataTests
{
    private LibraryDbContext _context;
    private IUnitOfWork _unitOfWork;
    [SetUp]
    public void SetUp()
    {

    }

    [TearDown]
    public void TearDown()
    {
        _unitOfWork.Dispose();
        _context.Dispose(); 
    }
}