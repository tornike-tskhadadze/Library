using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests;

internal abstract class RepositoryTestBase
{
    protected IUnitOfWork _unitOfWork;

    [SetUp]
    public void Setup()
    {
        _unitOfWork = UnitOfWorkFactory.Create(ConfigurationManager.ConnectionString);
    }

    [TearDown]
    public void TearDown()
    {
        _unitOfWork.Dispose();
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        DatabaseHelper.ClearDatabase();
        DatabaseHelper.SeedDatabase();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        DatabaseHelper.ClearDatabase();
    }
}