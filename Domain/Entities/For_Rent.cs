using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class For_Rent
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal HourlyRate { get; set; }
    public int Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
}
