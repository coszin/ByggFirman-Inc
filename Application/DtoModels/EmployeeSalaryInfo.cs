using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DtoModels
{
    public class EmployeeSalaryInfo
    {
        public decimal HourlyWage { get; set; }
        public string BankInfo { get; set; } = string.Empty;
        public decimal TaxBracket { get; set; }
    }
}
