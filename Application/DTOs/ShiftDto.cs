using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class ShiftDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime PlannedStart { get; set; }
    public DateTime PlannedEnd { get; set; }
    public DateTime ActualStart { get; set; }
    public DateTime ActualEnd { get; set; }
}
