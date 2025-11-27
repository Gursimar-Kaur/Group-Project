using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchasingSystem.ViewModels
{
    public class VendorDetailsView
    {
        public int VendorID { get; set; }
        public string VendorName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string ProvinceID { get; set; }
        public string PostalCode { get; set; }
        public int? PurchaseOrderNumber { get; set; }
        public bool RemoveFromViewFlag { get; set; }
    }
}
