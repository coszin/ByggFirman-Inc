using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class For_RentService : IFor_RentService
    {
        private readonly IFor_RentRepository _iFor_RentRepository;
        public For_RentService(IFor_RentRepository iFor_RentRepository)
        {
            _iFor_RentRepository = iFor_RentRepository;
        }

        public async Task CreateAsync(For_Rent for_Rent)
        {
            await _iFor_RentRepository.CreateAsync(for_Rent);
        }
        public async Task<For_Rent> UpdateAsync(For_Rent for_Rent)
        {
            return await _iFor_RentRepository.UpdateAsync(for_Rent);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _iFor_RentRepository.DeleteAsync(id);
        }

        public async Task<For_Rent> GetFor_RentByIdAsync(int id)
        {
            return await _iFor_RentRepository.GetFor_RentByIdAsync(id);
        }

        public async Task<IEnumerable<For_Rent>> GetAllFor_RentAsync()
        {
            return await _iFor_RentRepository.GetAllFor_RentAsync();
        }

    }
}