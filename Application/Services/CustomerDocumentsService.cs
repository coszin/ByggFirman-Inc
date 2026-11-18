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
        private readonly ICustomerDocumentsRepository _customerDocumentsRepository;

        public CustomerDocumentsService(ICustomerDocumentsRepository customerDocumentsRepository)
        {
            _customerDocumentsRepository = customerDocumentsRepository;
        }

        public async Task CreateAsync(CustomerDocuments customerDocument)
        {
            await _customerDocumentsRepository.CreateAsync(customerDocument);
        }

        public async Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId)
        {
            return await _customerDocumentsRepository.GetByIdAsync(customerId, documentId);
        }

        public async Task UpdateAsync(CustomerDocuments customerDocument)
        {
            await _customerDocumentsRepository.UpdateAsync(customerDocument);
        }

        public async Task <bool> DeleteAsync(int customerId, int documentId)
        {
            var document = await _customerDocumentsRepository.GetByIdAsync(customerId, documentId);
            if (document != null)
            {
                await _customerDocumentsRepository.DeleteAsync(customerId, documentId);
                return true;
            }
            return false;
        }

        public async Task<List<CustomerDocuments>> GetAllAsync(int customerId)
        {
            return await _customerDocumentsRepository.GetAllAsync(customerId);
        }

        public async Task SaveChangesAsync()
        {
            await _customerDocumentsRepository.SaveChangesAsync();
        }
    }
}
