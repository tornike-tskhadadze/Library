using Library.Repositories;
using Library.Services;
using Library.Services.Interfaces.Repositories;
using Library.Services.Interfaces.Services;

namespace Library.Tests.Services;

[TestFixture]
internal class CustomerServiceTests
{
    [SetUp]
    public void TestSetup()
    {

    }

    [Test]
    public void RegisterCustomer_ShouldRegister()
    {
        IUnitOfWork unitOfWork = UnitOfWorkFactory.Create("");
        IEmailService emailService = new EmailService(
            "smtp.example.com",
            25,
            "TestUser",
            "TestPassword",
            "g07@gmail.com");
        CustomerService customerService = new CustomerService(unitOfWork, emailService);
    }
}