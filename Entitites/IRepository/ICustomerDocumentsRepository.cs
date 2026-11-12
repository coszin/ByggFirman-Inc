using Entities.Entities;

namespace Infrastructure.Repositories
{
    public interface ICustomerDocumentsRepository
    {
        Task CreateAsync(CustomerDocuments customerDocument);
        Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId);
        Task UpdateAsync(CustomerDocuments customerDocument);
        Task <bool> DeleteAsync(int customerId, int documentId);
        Task<List<CustomerDocuments>> GetAllAsync(int customerId);
        Task SaveChangesAsync();
    }
}