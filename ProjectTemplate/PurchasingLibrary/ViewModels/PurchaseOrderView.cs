using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchasingSystem.ViewModels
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
        public string VendorName { get; set; }
        public List<POLinesAndPartsView> PartsInOrder { get; set; } = new List<POLinesAndPartsView>();
        public bool RemoveFromViewFlag { get; set; }
    }
}
