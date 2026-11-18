using Domain.Entities;

namespace Application.IRepository
{
    public interface ICustomerComplaintsRepository
    {
        Task CreateAsync(CustomerComplaints customerComplaint);
        Task<CustomerComplaints> GetByIdAsync(int id);
        Task UpdateAsync(CustomerComplaints customerComplaint);
        Task <bool> DeleteAsync(int id);
        Task<List<CustomerComplaints>> GetAllAsync();
        Task SaveChangesAsync();
    }
}