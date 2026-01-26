using Library.DTO.People;
using Library.Services.Interfaces.Repositories;
using Library.Services.Interfaces.Services;

namespace Library.Services;

public sealed class CustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        _customerRepository = _unitOfWork.CustomerRepository;
    }

    public void RegisterCustomer(string firstName, string lastName, string email, string phone, string pin)
    {
        // Validate data

        var customer = new CustomerDto
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            PIN = pin
        };
        _unitOfWork.OpenConnection();
        _customerRepository.Insert(customer);
        _unitOfWork.CloseConnection();
        
        SendWelcomeMail(firstName, lastName, email);
    }

    private void SendWelcomeMail(string firstName, string lastName, string email)
    {
        var subject = "Welcome to Our Service!";
        var body = $"Dear {firstName} {lastName},\n\nThank you for registering with us.\n\nBest regards,\nThe Team";
        _emailService.SendEmail(email, subject, body);
    }

    public void SetCity(int customerId, int cityId)
    {

    }
}