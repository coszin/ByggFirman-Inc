using Domain.Entities;

namespace Application.Interfaces
{
    public interface IFor_RentService
    {
        Task CreateAsync(For_Rent for_rent);
        Task<For_Rent> UpdateAsync(For_Rent for_rent);
        Task<bool> DeleteAsync(int id);
        Task<For_Rent> GetFor_RentByIdAsync(int id);
        Task<IEnumerable<For_Rent>> GetAllFor_RentAsync();
    }
}