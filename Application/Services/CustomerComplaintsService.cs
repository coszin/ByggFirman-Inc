using Application.Interfaces;
using Entities.Entities;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CustomerComplaintsService : ICustomerComplaintsService
    {
        private readonly ICustomerComplaintsRepository _customerComplaintsRepository;

        public CustomerComplaintsService(ICustomerComplaintsRepository customerComplaintsRepository)
        {
            _customerComplaintsRepository = customerComplaintsRepository;
        }

        public async Task CreateAsync(CustomerComplaints customerComplaint)
        {
            await _customerComplaintsRepository.CreateAsync(customerComplaint);
        }

        public async Task<CustomerComplaints> GetByIdAsync(int id)
        {
            return await _customerComplaintsRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(CustomerComplaints customerComplaint)
        {
            await _customerComplaintsRepository.UpdateAsync(customerComplaint);
        }

        public async Task <bool> DeleteAsync(int id)
        {
            var complaint = await _customerComplaintsRepository.GetByIdAsync(id);
            if (complaint != null)
            {
                await _customerComplaintsRepository.DeleteAsync(complaint.Id);
                return true;
            }
            return false;
        }

        public async Task<List<CustomerComplaints>> GetAllAsync()
        {
            return await _customerComplaintsRepository.GetAllAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _customerComplaintsRepository.SaveChangesAsync();
        }

    }
}