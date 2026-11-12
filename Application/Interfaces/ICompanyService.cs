using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ICompanyService
    {
        Task CreateAsync(Company company);
        Task<Company> GetByIdAsync(int id);
        Task UpdateAsync(Company company);
        Task <bool> DeleteAsync(int id);
        Task <IEnumerable<Company>> GetAllAsync();
        Task SaveChangesAsync();
    }
}
