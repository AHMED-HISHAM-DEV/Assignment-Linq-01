using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_Linq
{
    public class Product
    {
        public string ProductName { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }

        public override string ToString()
            => $"{ProductName} | {Category} | {UnitPrice:C} | Stock={UnitsInStock}";
    }
}
