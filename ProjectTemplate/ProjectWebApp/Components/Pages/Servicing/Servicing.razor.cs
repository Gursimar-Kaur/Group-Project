using Microsoft.AspNetCore.Components;

namespace ProjectWebApp.Components.Pages.Servicing
{
    public partial class Servicing
    {
        [Parameter]
        public string VehicleIdentification { get; set; } = default!;
    }
}
