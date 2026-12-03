using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Service
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal HourlyRate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
}
