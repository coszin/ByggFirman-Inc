using Domain.Entities;

namespace Application.Interfaces
{
    public interface IInfoService
    {
        Task CreateAsync(Info info);
        Task<Info> UpdateAsync(Info info);
        Task<bool> DeleteAsync(int id);
        Task<Info> GetInfoByEmployeeAsync(Employee employee);
        Task<IEnumerable<Info>> GetAllInfoAsync();
        Task SaveChangesAsync();
    }
}