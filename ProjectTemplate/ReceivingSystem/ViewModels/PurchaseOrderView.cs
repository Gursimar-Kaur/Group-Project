using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivingSystem.ViewModels
{
    public class PurchaseOrderView
    {
        public int PurchaseOrderID { get; set; }
        public int PurchaseOrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal SubTotal { get; set; }
        public bool Closed { get; set; }
        public string Notes { get; set; }
        public string EmployeeID { get; set; }
        public int VendorID { get; set; }
        public bool RemoveFromViewFlag { get; set; }
        public List<PurchaseOrderDetailView> PurchaseOrderDetails { get; set; } = new();
        public List<UnorderedPurchaseItemCartView> UnorderedPurchaseItemCartView { get; set; } = new();
        //can we add extras?
        public string VendorName { get; set; }
        public string Phone { get; set; }
    }
}
