using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Entities.Entities;

public enum Reason
{
    Sjukfrånvaro = 0,
    VAB = 1,
    Semster = 2
}

public class LazyWorker
{

    public int Id { get; set; }
    public required int EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Reason Reason { get; set; }

    //Navigation Props
    public Employee employee { get; set; } = null!;

}
