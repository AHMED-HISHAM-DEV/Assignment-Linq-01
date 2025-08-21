using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_Linq
{
    public class Order
    {
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

    // ✅ Customer model used by LINQ queries
    public class Customer
    {
        public string CompanyName { get; set; } = "";
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
