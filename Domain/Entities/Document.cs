using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public enum DOCUMENT_TYPE
{
    Value = 0,
    Offer = 1,
    Reciept = 2
}
public class Document
{
    public int Id { get; set; }
    public DOCUMENT_TYPE DOCUMENT_TYPE { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public int? ServiceId { get; set; }
    public int? For_RentId { get; set; }
    public int EmployeeId { get; set; }
    public decimal Hours { get; set; }
    public decimal HourlyRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    //Navigation props
    public Service? service { get; set; } = null!;
    public For_Rent? for_Rent { get; set; } = null!;
    public Employee employee { get; set; } = null!;
    public ICollection<CustomerDocuments> customerDocuments { get; set; } = new List<CustomerDocuments>();
}
