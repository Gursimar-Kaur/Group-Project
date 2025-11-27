using Microsoft.AspNetCore.Components;
using MudBlazor;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;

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

            try
            {
                // If a cart in the state, copy it to local list
                if (CartState.Cart != null)
                {
                    shoppingCart = CartState.Cart.ToList();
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
            if (shoppingCart.Count > 0)
            {
                bool? answer = await DialogService.ShowMessageBox("Confirm Select Customer",
                    "If you select a new customer, the current cart will be reset and unsaved changes will be lost. Do you wish to continue?",
                    yesText: "Yes", cancelText: "No");

                if (answer == null)
                {
                    return;
                }
                shoppingCart.Clear();
                CartState.Cart = shoppingCart;
            }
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
