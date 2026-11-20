using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class InfoService : IInfoService
    {
        private readonly IInfoRepository _repository;
        public InfoService(IInfoRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(Info info)
        {
            await _repository.CreateAsync(info);
        }
        public async Task<Info> UpdateAsync(Info info)
        {
            return await _repository.UpdateAsync(info);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Info> GetInfoByEmployeeAsync(Employee employee)
        {
            return await _repository.GetInfoByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<Info>> GetAllInfoAsync()
        {
            return await _repository.GetAllInfoAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _repository.SaveChangesAsync();
        }
    }
}