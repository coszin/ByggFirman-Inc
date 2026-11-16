using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class AbsenceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;   // enum as string
}
