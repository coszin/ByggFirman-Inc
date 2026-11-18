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
        private readonly IShiftRepository _shiftRepository;

        public ShiftService(IShiftRepository shiftRepository)
        {
            _shiftRepository = shiftRepository;
        }

        public async Task CreateAsync(Shift shift)
        {
            await _shiftRepository.CreateAsync(shift);
        }

        public async Task<Shift> UpdateAsync(Shift shift)
        {
           return await _shiftRepository.UpdateAsync(shift);
        }

        public async Task<bool> DeleteAsync(int id) 
        { 
            return await _shiftRepository.DeleteAsync(id);
        }

        public async Task<Shift> GetShiftByEmployeeAsync(Employee employee)
        {
            return await _shiftRepository.GetShiftByEmployeeAsync(employee);
        }

        public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
        {
            return await _shiftRepository.GetAllShiftsAsync();
        }

    }
}
