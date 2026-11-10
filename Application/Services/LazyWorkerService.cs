using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class LazyWorkerService : ILazyWorkerService
    {
        private readonly ILazyWorkerRepository _lazyWorkerRepository;
        public LazyWorkerService(ILazyWorkerRepository lazyWorkerRepository)
        {
            _lazyWorkerRepository = lazyWorkerRepository;
        }

        public async Task CreateAsync(LazyWorker lazyWorker)
        {
            await _lazyWorkerRepository.CreateAsync(lazyWorker);
        }
        public async Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker)
        {
            return await _lazyWorkerRepository.UpdateAsync(lazyWorker);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _lazyWorkerRepository.DeleteAsync(id);
        }

        public async Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee)
        {
            return await _lazyWorkerRepository.GetlazyWorkerByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync()
        {
            return await _lazyWorkerRepository.GetAllLazyWorkersAsync();
        }

    }
}