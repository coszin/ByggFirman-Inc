using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class CustomerComplaintDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsReviewed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? Resolved { get; set; }   // null = not resolved
}
