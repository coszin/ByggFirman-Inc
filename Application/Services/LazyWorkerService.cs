using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class LazyWorkerService : ILazyWorkerService
    {
        private readonly ILazyWorkerRepository _repository;
        public LazyWorkerService(ILazyWorkerRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(LazyWorker lazyWorker)
        {
            await _repository.CreateAsync(lazyWorker);
        }
        public async Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker)
        {
            return await _repository.UpdateAsync(lazyWorker);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee)
        {
            return await _repository.GetlazyWorkerByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync()
        {
            return await _repository.GetAllLazyWorkersAsync();
        }

    }
}