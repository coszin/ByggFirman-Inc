using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class DocumentDto
{
    public int Id { get; set; }
    public string DocumentType { get; set; } = string.Empty;   // enum as string
    public DateTime Date { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int ForRentId { get; set; }
    public string ForRentName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public decimal Hours { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal Total => Hours * HourlyRate;   // computed, not stored
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
