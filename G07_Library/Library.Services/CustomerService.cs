using Library.DTO.People;
using Library.Services.Interfaces.Repositories;

namespace Library.Services;

public sealed class CustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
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

        // Send welcome email
    }

    public void SetCity(int customerId, int cityId)
    {

    }
}