using Library.Repositories;
using Library.Services;
using Library.Services.Interfaces.Repositories;
using Library.Services.Interfaces.Services;
using Library.DTO.People;
using Moq;
using NUnit.Framework;


namespace Library.Tests.Services;

[TestFixture]
internal class CustomerServiceTests
{
    private Mock<IUnitOfWork> unitOfWorkMock;
    private Mock<ICustomerRepository> customerRepositoryMock;
    private Mock<IEmailService> emailServiceMock;
    private CustomerService customerService;

    [SetUp]
    public void TestSetup()
    {
        unitOfWorkMock = new Mock<IUnitOfWork>();
        customerRepositoryMock = new Mock<ICustomerRepository>();
        emailServiceMock = new Mock<IEmailService>();

        unitOfWorkMock
            .Setup(unitOfWork => unitOfWork.CustomerRepository)
            .Returns(customerRepositoryMock.Object);

        customerService = new CustomerService(
            unitOfWorkMock.Object,
            emailServiceMock.Object
        );
    }

    [Test]
    public void RegisterCustomer_ShouldInsertCustomer_AndSendEmail()
    {
        // Arrange
        customerRepositoryMock
            .Setup(customerRepository =>
                customerRepository.Insert(It.IsAny<CustomerDto>()))
            .Returns(1);

        // Act
        var createdCustomerId = customerService.RegisterCustomer(
            "John",
            "Doe",
            "john@doe.com",
            "555123456",
            "1234"
        );

        // Assert
        Assert.That(createdCustomerId, Is.EqualTo(1));

        emailServiceMock.Verify(emailService =>
            emailService.SendEmail(
                "john@doe.com",
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>()),
            Times.Once);
    }

    [Test]
    public void RegisterCustomer_ShouldThrow_WhenEmailIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            customerService.RegisterCustomer(
                "John",
                "Doe",
                null!,
                "555123456",
                "1234"
            ));

        emailServiceMock.Verify(
            emailService => emailService.SendEmail(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>()),
            Times.Never);
    }

    [Test]
    public void RegisterCustomer_ShouldNotSendEmail_WhenInsertFails()
    {
        // Arrange
        customerRepositoryMock
            .Setup(customerRepository =>
                customerRepository.Insert(It.IsAny<CustomerDto>()))
            .Throws(new Exception("Database error"));

        // Act & Assert
        Assert.Throws<Exception>(() =>
            customerService.RegisterCustomer(
                "John",
                "Doe",
                "john@doe.com",
                "555123456",
                "1234"
            ));

        emailServiceMock.Verify(
            emailService => emailService.SendEmail(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>()),
            Times.Never);
    }

    [Test]
    public void SetCity_ShouldUpdateCustomerCity_WhenCustomerExists()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1,
            CityID = null
        };

        customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        // Act
        customerService.SetCity(customerId: 1, cityId: 10);

        // Assert
        customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Update(
            It.Is<CustomerDto>(customer => customer.CityID == 10)),
            Times.Once);
    }

    [Test]
    public void SetCity_ShouldThrow_WhenCustomerDoesNotExist()
    {
        // Arrange
        customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(It.IsAny<int>()))
            .Returns((CustomerDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            customerService.SetCity(customerId: 99, cityId: 10));

        customerRepositoryMock.Verify(
            customerRepository => customerRepository.Update(It.IsAny<CustomerDto>()),
            Times.Never);
    }


    [Test]
    public void SetCity_ShouldThrow_WhenUpdateFails()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1,
            CityID = null
        };

        customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        customerRepositoryMock
            .Setup(customerRepository => customerRepository.Update(It.IsAny<CustomerDto>()))
            .Throws(new Exception("Update failed"));

        // Act & Assert
        Assert.Throws<Exception>(() => customerService.SetCity(customerId: 1, cityId: 10));
    }
}