using System.Collections.Generic;

namespace LinqAssignment.Models
{
    public class Customer
    {
        public string CustomerID { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Country { get; set; } = "";
        public List<Order> Orders { get; set; } = new();
    }
}
