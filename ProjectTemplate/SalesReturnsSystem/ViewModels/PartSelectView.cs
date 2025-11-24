using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesReturnsSystem.ViewModels
{
    public class PartSelectView
    {
        public int PartID { get; set; }
        public int CategoryID { get; set; }
        public string Description { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityOnHand { get; set; }
        public int Quantity { get; set; }
        public int Returned { get; set; }
        public decimal ExtPrice => SellingPrice * Quantity;
        public string Refundable { get; set; }
    }

}
