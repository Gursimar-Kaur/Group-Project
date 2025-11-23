using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivingSystem.ViewModels
{
    public class ReceiveOrderView
    {
        public int ReceiveOrderID { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string EmployeeID { get; set; }
        public bool RemoveFromViewFlag { get; set; }
        public List<UnorderedPurchaseItemCartView> UnorderedPurchaseItemCart { get; set; } = new();
        public string PartDescription { get; set; }
        public int OrderQty { get; set; }
        public int Outstanding { get; set; }
        public int Received { get; set; }
        public int Returned { get; set; }
        //public int PurchaseOrderID { get; set; }
        public int PartID { get; set; }
        public string Reason { get; set; }
    }
}
