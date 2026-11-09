using Entities.Entities;

namespace Infrastructure.Repositories.Shifts
{
    public interface IShiftRepository
    {
        Task CreateAsync(Shift shift);
    }
}