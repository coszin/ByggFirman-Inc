using Entities.Entities;

namespace Infrastructure.Repositories
{
    public interface ICompanyRepository
    {
        Task CreateAsync(Company company);
        Task<Company> GetByIdAsync(int id);
        Task UpdateAsync(Company company);
        Task <bool> DeleteAsync(int id);

        Task<List<Company>> GetAllAsync();
        Task SaveChangesAsync();

    }
}