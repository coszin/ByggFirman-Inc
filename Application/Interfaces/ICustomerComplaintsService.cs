using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ICustomerComplaintsService
    {
        Task CreateAsync(CustomerComplaints customerComplaint);
        Task<CustomerComplaints> GetByIdAsync(int id);
        Task UpdateAsync(CustomerComplaints customerComplaint);
        Task <bool> DeleteAsync(int id);
        Task<List<CustomerComplaints>> GetAllAsync();
        Task SaveChangesAsync();
    }
}
