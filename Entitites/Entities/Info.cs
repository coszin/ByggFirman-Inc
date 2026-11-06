using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities;

public class Info
{
    public int Id { get; set; }
    public required string BankInfo { get; set; }
    public required decimal TaxBracket { get; set; }
    public required double VacationDays { get; set; }
    public required string SocialSecurityNum { get; set; }
}
