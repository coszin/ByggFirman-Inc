using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.CreateDTO;

public class CreateCustomerComplaintDto
{
    [Required, StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}
