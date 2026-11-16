using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WorkTask { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
}