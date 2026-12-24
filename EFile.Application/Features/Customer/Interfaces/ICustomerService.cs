using EFile.Application.Features.Customer.DTOs;

namespace EFile.Application.Features.Customer.Interfaces
{
    public interface ICustomerService
    {
        Task CreateCustomerAsync(CreateCustomerDto dto);

        Task<List<CustomerDto>> GetAllCustomersAsync();

        Task<CustomerDto?> GetCustomerByIdAsync(Guid id);

        Task UpdateCustomerAsync(Guid id, UpdateCustomerDto dto);

        Task DeleteCustomerAsync(Guid id);
    }
}