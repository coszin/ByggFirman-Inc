using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Department>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Department?> GetAsync(int id) => _repository.GetByIdAsync(id);
    public Task CreateAsync(Department department) => _repository.CreateAsync(department);
    public Task UpdateAsync(Department department) => _repository.UpdateAsync(department);
    public Task DeleteAsync(Department department) => _repository.DeleteAsync(department);
}