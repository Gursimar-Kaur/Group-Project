using Microsoft.AspNetCore.Components;
using MudBlazor;
using ProjectWebApp.Components.Account.Pages.Manage;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Sales
{
    public partial class CustomerSearch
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

        private bool noRecords = false;

        private int customerID = 0;

        private string phoneNumber = string.Empty,
               lastName = string.Empty;

        // auth fields
        private string? userID;
        private string? username;
        private string? email;
        private List<string> roles = new();

        #endregion

        #region Properties
        [Inject]
        protected CartState CartState { get; set; } = default!;
        [Inject]
        protected SalesReturnsService SalesReturnsService { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;

        protected List<CustomerSelectView> CustomerSelectViews { get; set; } = new();
        private List<PartSelectView> shoppingCart { get; set; } = new();
        #endregion

        #region Methods

        /// <summary>
        /// Initializes the cart depending on state.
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

            try
            {
                if (CartState.Cart != null)
                {
                    shoppingCart.Clear();
                    CartState.Cart = shoppingCart;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        /// <summary>
        /// Search for customers using a last name or phone number.
        /// </summary>
        private void Search()
        {
            //	clear the previous error details and messages
            ClearFeedback();
            //  clear customer list
            CustomerSelectViews.Clear();
            //	wrap the service call in a try/catch to handle unexpected exceptions
            try
            {
                var result = SalesReturnsService.GetCustomers(lastName, phoneNumber);
                if (result.IsSuccess)
                {
                    CustomerSelectViews = result.Value;
                }
                else
                {
                    if (result.Errors.Any(e => e.Code == "No Customers"))
                    {
                        noRecords = true;
                    }
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                }

            }
            catch (Exception ex)
            {
                // for display of errors
                errorMessage = ex.Message;
            }
        }


        /// <summary>
        /// Clear all data.
        /// </summary>
        private void Clear()
        {
            // clear previous error details and messages
            ClearFeedback();
            noRecords = false;
            phoneNumber = string.Empty;
            lastName = string.Empty;
            //  clear customer list
            CustomerSelectViews.Clear();
            shoppingCart.Clear();
            CartState.Cart = shoppingCart;
            StateHasChanged(); // ensure UI updates immediately
        }

        /// <summary>
        /// Select customer and go to product select page.
        /// </summary>
        private async Task SelectCustomer(int selectedCustomerID)
        {
            customerID = selectedCustomerID;
            NavigationManager.NavigateTo($"/Sales/ProductSelect/{customerID}");
        }

        ///  <summary>
        /// Helper method to clean up code a bit by clearing all feedback.
        /// </summary>
        private void ClearFeedback()
        {
            feedbackMessage = string.Empty;
            errorMessage = string.Empty;
            errorDetails.Clear();
        }
        #endregion
    }
}
