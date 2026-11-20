using Domain.Entities;

namespace Application.IRepository
{
    public interface ICustomerRepository
    {
        Task CreateAsync(Customer customer);
        Task<Customer?> GetByIdAsync(int id);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int id);
        Task<ICollection<Customer>> GetAllAsync();
    }
}