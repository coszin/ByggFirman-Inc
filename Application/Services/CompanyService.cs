using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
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
        public async Task<bool> DeleteAsync(Company company)
        {
            //var company = await _companyRepository.GetByIdAsync(_company.Id);
            if (company != null)
            {
                await _companyRepository.DeleteAsync(company);
                return true;
            }
                return false;
            }
        

      public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _companyRepository.GetAllAsync();
        }
    }
}
