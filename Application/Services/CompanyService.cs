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
        private readonly ICompanyRepository _repository;
        public CompanyService(ICompanyRepository repository)
        {
            _repository = repository;
        }
        public async Task CreateAsync(Company company)
        {
            await _repository.CreateAsync(company);
        }
    
       public async Task<Company> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
        public async Task UpdateAsync(Company company)
        {
            await _repository.UpdateAsync(company);
        }
        public async Task<bool> DeleteAsync(Company company)
        {
            //var company = await _companyRepository.GetByIdAsync(_company.Id);
            if (company != null)
            {
                await _repository.DeleteAsync(company);
                return true;
            }
            return false;
        }
        

      public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
