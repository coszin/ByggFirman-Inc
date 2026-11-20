using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Application.Services
{
    public class CustomerDocumentsService : ICustomerDocumentsService
    {
        private readonly ICustomerDocumentsRepository _repository;

        public CustomerDocumentsService(ICustomerDocumentsRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(CustomerDocuments customerDocument)
        {
            await _repository.CreateAsync(customerDocument);
        }

        public async Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId)
        {
            return await _repository.GetByIdAsync(customerId, documentId);
        }

        public async Task UpdateAsync(CustomerDocuments customerDocument)
        {
            await _repository.UpdateAsync(customerDocument);
        }

        public async Task <bool> DeleteAsync(int customerId, int documentId)
        {
            var document = await _repository.GetByIdAsync(customerId, documentId);
            if (document != null)
            {
                await _repository.DeleteAsync(customerId, documentId);
                return true;
            }
            return false;
        }

        public async Task<List<CustomerDocuments>> GetAllAsync(int customerId)
        {
            return await _repository.GetAllAsync(customerId);
        }

        public async Task SaveChangesAsync()
        {
            await _repository.SaveChangesAsync();
        }
    }
}
