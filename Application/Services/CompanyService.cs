using Application.Interfaces;
using Entities.Entities;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }
        public async Task CreateAsync(Company company)
        {
            await _companyRepository.CreateAsync(company);
        }
    
       public async Task<Company> GetByIdAsync(int id)
        {
            return await _companyRepository.GetByIdAsync(id);
        }
        public async Task UpdateAsync(Company company)
        {
            await _companyRepository.UpdateAsync(company);
        }
        public async Task <bool> DeleteAsync(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company != null)
            {
                await _companyRepository.DeleteAsync(id);
                return true;
            }
            return false;
            }
        

      public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _companyRepository.GetAllAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _companyRepository.SaveChangesAsync();
        }
    }
}
