using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _repository;

        public ServiceService(IServiceRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(Service service)
        {
            await _repository.CreateAsync(service);
        }
        public async Task<Service> UpdateAsync(Service service)
        {
            return await _repository.UpdateAsync(service);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Service> GetServiceAsync(int id)
        {
            return await _repository.GetServiceAsync(id);
        }

        public async Task<IEnumerable<Service>> GetAllServicesAsync()
        {
            return await _repository.GetAllServicesAsync();
        }

    }
}