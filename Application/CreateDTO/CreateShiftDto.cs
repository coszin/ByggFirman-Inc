using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.CreateDTO;

public class CreateShiftDto
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public DateTime PlannedStart { get; set; }

    [Required]
    public DateTime PlannedEnd { get; set; }
}
