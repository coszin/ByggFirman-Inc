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
        private readonly IInfoRepository _InfoRepository;
        public InfoService(IInfoRepository iInfoRepository)
        {
            _InfoRepository = iInfoRepository;
        }

        public async Task CreateAsync(Info info)
        {
            await _InfoRepository.CreateAsync(info);
        }
        public async Task<Info> UpdateAsync(Info info)
        {
            return await _InfoRepository.UpdateAsync(info);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _InfoRepository.DeleteAsync(id);
        }

        public async Task<Info> GetInfoByEmployeeAsync(Employee employee)
        {
            return await _InfoRepository.GetInfoByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<Info>> GetAllInfoAsync()
        {
            return await _InfoRepository.GetAllInfoAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _InfoRepository.SaveChangesAsync();
        }
    }
}