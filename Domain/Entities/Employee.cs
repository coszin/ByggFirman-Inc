namespace Domain.Entities;
public class Employee
{
    public int Id { get; set; }
    public required string AspNetUser_Id { get; set; }
    public decimal HourlyWage { get; set; }
    public required string Description { get; set; }
    public DateTime RecrutmentDay { get; set; } = DateTime.Now;

    //Navigation Props
    public Department department { get; set; } = null!;
    public int DepartmentId { get; set; }

    public Info info{ get; set; } = null!;
}

