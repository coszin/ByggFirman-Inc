using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities;

public class Company
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public ICollection<Customer> customers { get; set; } = new List<Customer>();
}
