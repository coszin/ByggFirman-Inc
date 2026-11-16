using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Adress { get; set; } = string.Empty;
    public int DocumentCount { get; set; }
}
