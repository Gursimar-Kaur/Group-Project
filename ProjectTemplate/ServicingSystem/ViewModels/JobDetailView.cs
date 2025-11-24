using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicingSystem.ViewModels
{
    public class JobDetailView
    {
        public int JobDetailID { get; set; }
        public int JobID { get; set; }
        public string Description { get; set; }
        public decimal JobHours { get; set; }
        public string Comments { get; set; }
        public int? CouponID { get; set; }
        public string StatusCode { get; set; }
        public string EmployeeID { get; set; }
        public bool RemoveFromViewFlag { get; set; }
    }
}
