using Domain.Entities;

namespace Infrastructure.Repositories
{
    public interface IFor_RentRepository
    {
        Task CreateAsync(For_Rent for_Rent);
        Task<For_Rent> UpdateAsync(For_Rent for_Rent);
        Task<bool> DeleteAsync(int id);
        Task<For_Rent> GetFor_RentByIdAsync(int id);
        Task<IEnumerable<For_Rent>> GetAllFor_RentAsync();
    }
}