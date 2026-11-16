using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public string Description { get; set; } = string.Empty;
}
