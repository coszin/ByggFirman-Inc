using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ICustomerService
    {
        Task CreateAsync(Customer customer);
        Task<Customer> GetByIdAsync(int id);
        Task UpdateAsync(Customer customer);
        Task <bool> DeleteAsync(int id);
        Task<List<Customer>> GetAllAsync();
        Task SaveChangesAsync();

    }
}
