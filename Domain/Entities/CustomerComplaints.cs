using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Domain.Entities
{
    public class CustomerComplaints
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public bool IsReviewed { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime Resolved { get; set; } = new DateTime(0);

        //Navigation Props
        public Customer customer { get; set; } = null!;
        public int CustomerId { get; set; }
    }
}
