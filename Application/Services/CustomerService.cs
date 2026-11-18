using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _repository = customerRepository;
        }

        public async Task CreateAsync(Customer customer)
        {
            await _repository.CreateAsync(customer);
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Customer customer)
        {
            await _repository.UpdateAsync(customer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer != null)
            {
                await _repository.DeleteAsync(id);
                return true;
            }
            return false;
        }

        public async Task<ICollection<Customer>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
