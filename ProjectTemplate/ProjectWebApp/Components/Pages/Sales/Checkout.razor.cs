using Microsoft.AspNetCore.Components;
using MudBlazor;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Sales
{
    public partial class Checkout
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

        // bool indicating if records found or not
        private bool noRecords = false;

        /// <summary>
        /// True if all cart lines have a quantity greater than zero.
        /// Used to enable/disable the "Go to Cart Check Out" button.
        /// </summary>
        private bool isCartValid => shoppingCart.All(c => c.Quantity > 0);

        /// <summary>
        /// The list of items currently being edited in the cart.
        /// This is loaded from CartState on initialization.
        /// </summary>
        private List<PartSelectView> shoppingCart { get; set; } = new List<PartSelectView>();
        private CouponView coupon { get; set; } = new();

        private string[] paymentTypes = ["M", "D", "C"];
        private string selectedPayment = string.Empty;

        public bool couponFound = false,
                    saleComplete = false,
                    isFormValid = false;

        private string couponCode = string.Empty;

        private decimal subtotal => shoppingCart.Sum(x => x.ExtPrice);
        private decimal tax => shoppingCart.Sum(x => x.ExtPrice * (decimal)0.05);
        private decimal discount;
        private decimal total => discount > 0 ? subtotal + tax - discount : subtotal + tax;

        private int discountPercent;

        private DateTime currentDate = DateTime.Today;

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
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected SalesReturnsService SalesReturnsService { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;

        [Parameter]
        public int CustomerID { get; set; } = 0;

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
        /// Adds new sale to the database.
        /// </summary>
        private async Task AddSale()
        {
            bool? confirmation = await DialogService.ShowMessageBox("Confirm Add Sale",
            "Are you sure you want to add this sale? No changes can be made once sale is confirmed.",
            yesText: "Yes", cancelText: "No");

            if (confirmation == null)
            {
                return;
            }

            ClearFeedback();
            SaleView newSale = new();
            // set up sale object with necessary information
            newSale.CustomerID = CustomerID;
            newSale.EmployeeID = userID;
            if (couponFound)
            {
                newSale.CouponID = coupon.CouponID;
            }
            newSale.PaymentType = selectedPayment;

            // set up sale detail views for each part in the cart
            foreach (var part in shoppingCart)
            {
                SaleDetailView saleDetailView = new();
                saleDetailView.PartID = part.PartID;
                saleDetailView.Quantity = part.Quantity;
                newSale.SaleDetails.Add(saleDetailView);
            }

            try
            {
                var result = SalesReturnsService.AddSale(newSale);
                if (result.IsSuccess)
                {
                    newSale = result.Value;
                    feedbackMessage = $"Sale with ID {newSale.SaleID} was successfully saved!";
                    saleComplete = true;
                }
                else
                {
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Validates coupon in the database by checking if today's date is between the start and end date.
        /// </summary>
        private void ValidateCoupon(string couponCode)
        {
            try
            {
                var result = SalesReturnsService.GetCoupon(couponCode);
                if (result.IsSuccess)
                {
                    ClearFeedback();
                    coupon = result.Value;
                    if (currentDate >= coupon.StartDate && currentDate <= coupon.EndDate)
                    {
                        feedbackMessage = $"Coupon {coupon.CouponIDValue} has been successfully verified for a discount of {coupon.CouponDiscount}%!";
                        couponFound = true;
                        discountPercent = coupon.CouponDiscount;
                        discount = subtotal * (decimal)coupon.CouponDiscount / 100;
                    }
                    else
                    {
                        errorMessage = $"Cannot apply coupon {coupon.CouponIDValue} as today's date is not within the coupon's time span. Start date: {coupon.StartDate.ToShortDateString()} | End date: {coupon.EndDate.ToShortDateString()}";
                    }
                }
                else
                {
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
        /// Clears current coupon and discount.
        /// </summary>
        private void ClearCoupon()
        {
            ClearFeedback();
            couponCode = string.Empty;
            couponFound = false;
            discountPercent = 0;
            discount = 0;
        }

        // Navigation Methods

        /// <summary>
        /// Saves cart state and goes to to cart page.
        /// </summary>
        /// <param name="customerID"></param>
        private void GoToCart(int customerID)
        {
            CartState.Cart = shoppingCart;
            NavigationManager.NavigateTo($"/Sales/Cart/{customerID}");
        }

        /// <summary>
        /// Deletes cart state (cancels sale) and returns to customer select. Prompts user if data will be lost.
        /// </summary>
        /// <param name="customerID"></param>
        private async Task CancelSale()
        {
            if (shoppingCart.Count > 0)
            {
                bool? answer = await DialogService.ShowMessageBox("Confirm Cancel",
                    "Do you wish to cancel the sale and return to the home page?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                if (answer == null)
                {
                    return;
                }
            }
            shoppingCart.Clear();
            CartState.Cart = shoppingCart;
            NavigationManager.NavigateTo($"/");
        }

        // Helper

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
