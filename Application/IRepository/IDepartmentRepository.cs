using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepository;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task CreateAsync(Department department);
    Task DeleteAsync(Department department);
    Task UpdateAsync(Department department);
    Task SaveChangesAsync();
}
