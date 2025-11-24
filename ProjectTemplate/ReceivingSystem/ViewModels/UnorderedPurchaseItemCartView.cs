using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivingSystem.ViewModels
{
    public class UnorderedPurchaseItemCartView
    {
        public int UnorderedItemID { get; set; }
        public int ReceiveOrderID { get; set; }
        public string Description { get; set; }
        public string VendorPartNumber { get; set; }
        public int Quantity { get; set; }
        public bool RemoveFromViewFlag { get; set; }
    }
}
