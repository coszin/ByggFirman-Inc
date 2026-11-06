using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;

namespace Entities.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public required string AspNetUser_Id { get; set; }
        public int CompanyID { get; set; }
        public string Adress { get; set; } = string.Empty;

        //Navigation props
        public Company company { get; set; } = null!;
        public ICollection<CustomerDocuments> customerDocuments { get; set; } = new List<CustomerDocuments>();
    }

}

