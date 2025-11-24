using SalesReturnsSystem.ViewModels;

namespace ProjectWebApp.Components.Pages.Sales
{
    public class CartState
    {
        /// <summary>
        /// Holds shared shopping cart information for the application.
        /// This class is registered as a scoped service so that multiple
        /// Razor pages can access and update the same cart data.
        /// </summary>

            /// <summary>
            /// Represents the list of items currently in the cart.
            /// Each item is an PartSelectView, which includes details
            /// such as PartID, Description and Selling Price.
            /// </summary>
            public List<PartSelectView> Cart { get; set; }
    }
}
