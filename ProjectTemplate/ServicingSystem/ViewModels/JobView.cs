using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicingSystem.ViewModels
{
    public class JobView
    {
        public int JobID { get; set; }
        public int? CustomerVehicleID { get; set; }
        public DateTime JobDateIn { get; set; }
        public DateTime? JobDateStarted { get; set; }
        public DateTime? JobDateOut { get; set; }
        public DateTime? JobDateDone { get; set; }
        public string EmployeeID { get; set; }
        public decimal ShopRate { get; set; }
        public string VehicleIdentification { get; set; }
        public int? CouponID { get; set; }
        public List<JobDetailView> JobDetails { get; set; } = new List<JobDetailView>();
        public List<JobPartView> JobParts { get; set; } = new List<JobPartView>();
        public bool RemoveFromViewFlag { get; set; }
    }
}
