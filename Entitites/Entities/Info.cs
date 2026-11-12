using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Info
{
    public int Id { get; set; }
    public string BankInfo { get; set; } = string.Empty;
    public decimal TaxBracket { get; set; }
    public double VacationDays { get; set; }
    public string SocialSecurityNum { get; set; } = string.Empty;

    //Navigation Props
    public Employee employee { get; set; } = null!;
    public int EmployeeId { get; set; }
}
