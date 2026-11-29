using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Application.Services
{
    public class ShiftService : IShiftService
    {
        private readonly IShiftRepository _repository;

        public ShiftService(IShiftRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(Shift shift)
        {
            await _repository.CreateAsync(shift);
        }

        public async Task<Shift> UpdateAsync(Shift shift)
        {
           return await _repository.UpdateAsync(shift);
        }

        public async Task<bool> DeleteAsync(int id) 
        { 
            return await _repository.DeleteAsync(id);
        }

        public async Task<Shift> GetShiftByEmployeeAsync(Employee employee)
        {
            return await _repository.GetShiftByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<Shift>> GetShiftsByEmployeeIdAsync(int employeeId)
        {
            return await _repository.GetShiftsByEmployeeIdAsync(employeeId);
        }

        public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
        {
            return await _repository.GetAllShiftsAsync();
        }

    }
}
