using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.CreateDTO;

public class CreateServiceDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal HourlyRate { get; set; }

    public string Description { get; set; } = string.Empty;
}
