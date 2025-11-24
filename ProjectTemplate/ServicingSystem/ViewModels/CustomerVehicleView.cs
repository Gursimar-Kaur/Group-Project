using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicingSystem.ViewModels
{
    public class CustomerVehicleView
    {
        public int CustomerVehicleID { get; set; }
        public int CustomerID { get; set; }
        public string VehicleIdentification { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public bool RemoveFromViewFlag { get; set; }
    }
}
