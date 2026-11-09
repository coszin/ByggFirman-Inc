using Application.Interfaces;
using Entities.Entities;
using Infrastructure.Repositories.Shifts;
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

    }
}
