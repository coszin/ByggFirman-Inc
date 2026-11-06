using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string WorkTask { get; set; } = string.Empty;

        //Navigation Props
        public ICollection<Employee> employees { get; set; } = new List<Employee>();
    }
}
