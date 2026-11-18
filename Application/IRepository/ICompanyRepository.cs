using Domain.Entities;

namespace Application.IRepository
{
    public interface ICompanyRepository
    {
        Task CreateAsync(Company company);
        Task<Company> GetByIdAsync(int id);
        Task UpdateAsync(Company company);
        Task <bool> DeleteAsync(Company company);

        Task<List<Company>> GetAllAsync();

    }
}