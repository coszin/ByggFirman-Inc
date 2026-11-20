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
        private readonly IFor_RentRepository _repository;
        public For_RentService(IFor_RentRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(For_Rent for_Rent)
        {
            await _repository.CreateAsync(for_Rent);
        }
        public async Task<For_Rent> UpdateAsync(For_Rent for_Rent)
        {
            return await _repository.UpdateAsync(for_Rent);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<For_Rent> GetFor_RentByIdAsync(int id)
        {
            return await _repository.GetFor_RentByIdAsync(id);
        }

        public async Task<IEnumerable<For_Rent>> GetAllFor_RentAsync()
        {
            return await _repository.GetAllFor_RentAsync();
        }

    }
}