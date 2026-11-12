using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ICustomerDocumentsService
    {
        Task CreateAsync(CustomerDocuments customerDocument);
        Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId);
        Task UpdateAsync(CustomerDocuments customerDocument);
        Task <bool> DeleteAsync(int customerId, int documentId);
        Task<List<CustomerDocuments>> GetAllAsync(int customerId);
        Task SaveChangesAsync();
    }
}
