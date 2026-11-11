using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EmpolyeeService : IEmpolyeeService
    {
        private readonly IEmployeeRepository _iEmployeeRepository;
        public EmpolyeeService(IEmployeeRepository iEmployeeRepository)
        {
            _iEmployeeRepository = iEmployeeRepository;
        }

        public async Task CreateAsync(Employee employee)
        {
            await _iEmployeeRepository.CreateAsync(employee);
        }
        public async Task<Employee> UpdateAsync(Employee employee)
        {
            return await _iEmployeeRepository.UpdateAsync(employee);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _iEmployeeRepository.DeleteAsync(id);
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _iEmployeeRepository.GetEmployeeByIdAsync(id);
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _iEmployeeRepository.GetAllEmployeesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _iEmployeeRepository.SaveChangesAsync();
        }

    }
}