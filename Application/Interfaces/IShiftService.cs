using Entities.Entities;

namespace Application.Interfaces
{
    public interface IShiftService
    {
        Task CreateAsync(Shift shift);
    }
}