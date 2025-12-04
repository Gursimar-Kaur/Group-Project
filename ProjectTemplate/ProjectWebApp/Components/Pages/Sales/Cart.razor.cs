using Microsoft.AspNetCore.Components;
using MudBlazor;
using SalesReturnsSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Sales
{
    public partial class Cart
    {
        #region Fields

        // feedback message
        private string feedbackMessage = string.Empty;

        //  error message
        private string errorMessage = string.Empty;

        // has feedback
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);

        //  has error
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;

        //error list
        private List<string> errorDetails = new List<string>();

        /// <summary>
        /// Reference to the MudForm.
        /// </summary>
        private MudForm? cartEditForm;

        /// <summary>
        /// The list of items currently being edited in the cart.
        /// This is loaded from CartState on initialization.
        /// </summary>
        private List<PartSelectView> shoppingCart { get; set; } = new List<PartSelectView>();
        #endregion

        #region Properties
        [Inject]
        protected CartState CartState { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public int CustomerID { get; set; } = 0;

        private decimal subtotal => shoppingCart.Sum(x => x.ExtPrice);
        private decimal tax => shoppingCart.Sum(x => x.ExtPrice * (decimal)0.05);
        private decimal total => subtotal + tax;

        // auth fields
        private string? userID;
        private string? username;
        private string? email;
        private List<string> roles = new();

        #endregion

        #region Methods
        /// <summary>
        /// Loads the current cart from CartState into the local shoppingCart list.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity is not null && user.Identity.IsAuthenticated)
            {
                userID = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                username = user.Identity.Name;
                email = user.FindFirst(ClaimTypes.Email)?.Value;
                roles = user.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            }

            if (CartState.Cart != null)
            {
                shoppingCart = CartState.Cart.ToList();
            }

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// After the component has rendered for the first time, force validation
        /// to run so that any invalid quantities (e.g., 0) are immediately marked
        /// as invalid and display their error messages.
        /// </summary>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender && cartEditForm is not null)
            {
                // Force all validators (including ValidateQuantity) to run on initial load
                await cartEditForm.Validate();
            }
        }

        /// <summary>
        /// Removes the selected part from the cart.
        /// </summary>
        /// <param name="partID">The ID of the part to remove.</param>
        private async Task RemovePartFromCart(int partID)
        {
            var part = shoppingCart.FirstOrDefault(x => x.PartID == partID);
            if (part != null)
            {
                part.Quantity = 0;
                shoppingCart.Remove(part);
            }
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Assigns item to new quantity and validates form.
        /// </summary>
        private async Task OnQtyPickedChanged(PartSelectView item, int newValue)
        {
            item.Quantity = newValue;
            await cartEditForm.Validate();
            StateHasChanged(); // Ensure UI updates immediately
        }

        // Navigation Methods

        /// <summary>
        /// Saves cart and goes to product select page.
        /// </summary>
        private void GoToProductSelect(int customerID)
        {
            CartState.Cart = shoppingCart;
            NavigationManager.NavigateTo($"/Sales/ProductSelect/{customerID}");
        }

        /// <summary>
        /// Saves cart and goes to checkout page.
        /// </summary>
        private void GoToCartCheckOut(int customerID)
        {
            CartState.Cart = shoppingCart;
            NavigationManager.NavigateTo($"/Sales/Checkout/{customerID}");
        }
        #endregion
    }
}
