using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivingSystem.ViewModels
{
    public class PurchaseOrderDetailView
    {
        public int PurchaseOrderDetailID { get; set; }
        public string PartDescription { get; set; }
        public int OrderQty { get; set; }
        public int Outstanding { get; set; }
        public int Received { get; set; }
        public int Returned { get; set; }
        public int PurchaseOrderID { get; set; }
        public int PartID { get; set; }
        public string Reason { get; set; }
        public List<UnorderedPurchaseItemCartView> UnorderedPurchaseItemCart { get; set; } = new();
        public string EmployeeID { get; set; }
    }
}
