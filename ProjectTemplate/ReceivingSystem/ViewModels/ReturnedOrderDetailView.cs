using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivingSystem.ViewModels
{
    public class ReturnedOrderDetailView
    {
        public string PartDescription { get; set; }
        public int OrderQty { get; set; }
        public int Outstanding { get; set; }
        public int Received { get; set; }
        public int Returned { get; set; }
        //public int PurchaseOrderID { get; set; }
        public int PartID { get; set; }
        public int ReturnedOrderDetailID { get; set; }
        public int ReceiveOrderID { get; set; }
        public int? PurchaseOrderDetailID { get; set; }
        public string ItemDescription { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
        public string VendorPartNumber { get; set; }
    }
}
