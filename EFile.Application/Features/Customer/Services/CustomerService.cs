using EFile.Application.Exceptions;
using EFile.Application.Features.Customer.DTOs;
using EFile.Application.Features.Customer.Interfaces;
using EFile.Application.Interfaces.Repositories;
using CustomerEntity = EFile.Domain.Entities.Customer;

namespace EFile.Application.Features.Customer.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateCustomerAsync(CreateCustomerDto dto)
        {
            var existingCustomer = await _unitOfWork.Customers
                .FindAsync(x => x.Email == dto.Email && !x.IsDeleted);

            if (existingCustomer.Any())
                throw new ConflictException("Customer already exists");

            var customer = new CustomerEntity
            {
                CompanyName = dto.CompanyName,
                ContactPerson = dto.ContactPerson,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };

            await _unitOfWork.Customers.AddAsync(customer);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _unitOfWork.Customers
                .FindAsync(x => !x.IsDeleted);

            return customers.Select(x => new CustomerDto
            {
                Id = x.Id,
                CompanyName = x.CompanyName,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber
            }).ToList();
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                return null;

            return new CustomerDto
            {
                Id = customer.Id,
                CompanyName = customer.CompanyName,
                ContactPerson = customer.ContactPerson,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber
            };
        }

        public async Task UpdateCustomerAsync(Guid id, UpdateCustomerDto dto)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                throw new NotFoundException("Customer not found");

            customer.CompanyName = dto.CompanyName;
            customer.ContactPerson = dto.ContactPerson;
            customer.Email = dto.Email;
            customer.PhoneNumber = dto.PhoneNumber;

            _unitOfWork.Customers.Update(customer);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCustomerAsync(Guid id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                throw new NotFoundException("Customer not found");

            customer.IsDeleted = true;

            _unitOfWork.Customers.Update(customer);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}