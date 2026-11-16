using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime RecruitmentDay { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}
