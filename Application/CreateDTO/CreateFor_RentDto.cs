using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.CreateDTO;

public class CreateFor_RentDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal HourlyRate { get; set; }

    public int Amount { get; set; }

    public string Description { get; set; } = string.Empty;
}
