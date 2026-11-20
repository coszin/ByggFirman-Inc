using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CustomerComplaintsService : ICustomerComplaintsService
    {
        private readonly ICustomerComplaintsRepository _repository;

        public CustomerComplaintsService(ICustomerComplaintsRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(CustomerComplaints customerComplaint)
        {
            await _repository.CreateAsync(customerComplaint);
        }

        public async Task<CustomerComplaints> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(CustomerComplaints customerComplaint)
        {
            await _repository.UpdateAsync(customerComplaint);
        }

        public async Task <bool> DeleteAsync(int id)
        {
            var complaint = await _repository.GetByIdAsync(id);
            if (complaint != null)
            {
                await _repository.DeleteAsync(complaint.Id);
                return true;
            }
            return false;
        }

        public async Task<List<CustomerComplaints>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _repository.SaveChangesAsync();
        }

    }
}