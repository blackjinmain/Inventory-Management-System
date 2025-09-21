using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Classes
{
    public class PurchaseClass
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string SupplierName { get; set; }
        public int Quantity { get; set; }
        public decimal SupplierPrice { get; set; }
        public decimal Bill { get; set; }
        public DateTime PurchaseDate { get; set; }
    }
}
