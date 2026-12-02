using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Application.DtoModels;
using Application.IRepository;

namespace Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(Employee employee)
        {
            await _repository.CreateAsync(employee);
        }
        public async Task<Employee> UpdateAsync(Employee employee)
        {
            return await _repository.UpdateAsync(employee);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetEmployeeByIdAsync(id);
        }

        public async Task<Employee?> GetEmployeeByAspNetUserIdAsync(string aspNetUserId)
        {
            return await _repository.GetEmployeeByAspNetUserIdAsync(aspNetUserId);
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync() 
        {
            return await _repository.GetAllEmployeesAsync();
        }
        
        public async Task<IEnumerable<EmployeeUserDto>> GetUsersByDepartment(int departmentId)
        {
            return await _repository.GetUsersByDepartment(departmentId);
        }
        
        public async Task<IEnumerable<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee)
        {
            return await _repository.GetTaxbracketsAndSalary(employee);
        }

        public async Task SaveChangesAsync()
        {
            await _repository.SaveChangesAsync();
        }

    }
}