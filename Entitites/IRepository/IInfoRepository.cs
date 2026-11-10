using Domain.Entities;

namespace Infrastructure.Repositories
{
    public interface IInfoRepository
    {
        Task CreateAsync(Info info);
        Task<Info> UpdateAsync(Info info);
        Task<bool> DeleteAsync(int id);
        Task<Info> GetInfoByEmployeeAsync(Employee employee);
        Task<IEnumerable<Info>> GetAllInfoAsync();
        Task SaveChangesAsync();
    }
}