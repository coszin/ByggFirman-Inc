using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.CreateDTO;

public class CreateEmployeeDto
{
    [Required]
    public string AspNetUserId { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }

    [Range(0, 10000)]
    public decimal HourlyWage { get; set; }
}
