using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class For_RentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public int Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}
