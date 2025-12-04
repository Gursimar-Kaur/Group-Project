using Microsoft.AspNetCore.Components;
using MudBlazor;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Sales.Returns
{
    public partial class SaleReturn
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

        private MudDataGrid<SaleDetailView> grid = new();

        private bool noRecords = false,
                        isValid = false,
                        hasDataChanged = false;

        private int saleID;

        private bool isReturnComplete = false;

        private decimal subtotal => SaleDetailView.Sum(x => x.SellingPrice * x.Quantity);
        private decimal tax => SaleDetailView.Sum(x => x.SellingPrice * x.Quantity * (decimal)0.05);
        private decimal discount => SaleView.CouponID > 0 ? subtotal * ((decimal)SaleView.CouponDiscount / 100) : 0;
        private decimal total => discount > 0 ? subtotal + tax - discount : subtotal + tax;

        // auth fields
        private string? userID;
        private string? username;
        private string? email;
        private List<string> roles = new();

        #endregion

        #region Properties
        [Inject]
        protected SalesReturnsService SalesReturnsService { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;

        protected SaleView SaleView { get; set; } = new();
        protected List<SaleDetailView> SaleDetailView { get; set; } = new();
        protected List<SaleRefundView> SaleRefundView { get; set; } = new();
        #endregion

        #region Methods


        /// <summary>
        /// Clears cart if one exists.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            await InvokeAsync(StateHasChanged);

            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity is not null && user.Identity.IsAuthenticated)
            {
                userID = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                username = user.Identity.Name;
                email = user.FindFirst(ClaimTypes.Email)?.Value;
                roles = user.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            }
        }

        /// <summary>
        /// Searches for the sale with SaleID given and populates necessary views.
        /// </summary>
        private void Search()
        {
            //	clear the previous error details and messages
            ClearFeedback();

            //	wrap the service call in a try/catch to handle unexpected exceptions
            try
            {
                var result = SalesReturnsService.GetSale(saleID);
                if (result.IsSuccess)
                {
                    SaleView = result.Value;
                    SaleDetailView = SaleView.SaleDetails;

                    // get old sale refunds matching current sale ID so the returned quantity can be populated
                    var refundResult = SalesReturnsService.GetSaleRefunds(SaleView.SaleID);
                    if (refundResult.IsSuccess)
                    {
                        SaleRefundView = refundResult.Value;

                        // need to go through each line in current sale in order to check previous refund amounts
                        foreach (var line in SaleDetailView)
                        {
                            // for each loop to go through every sale refund that matches the saleID
                            foreach (var saleRefundInvoice in SaleRefundView)
                            {
                                // for each sale refund, compares each detail line to the lines in new sale refund
                                // if the parts match, add to the quantity of previously returned parts
                                foreach (var saleRefundLine in saleRefundInvoice.SaleRefundDetails)
                                {
                                    if (line.PartID == saleRefundLine.PartID)
                                    {
                                        line.Returned += saleRefundLine.Quantity;
                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                    }
                }
                else
                {
                    if (result.Errors.Any(e => e.Code == "No Sale"))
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

            StateHasChanged();
        }


        /// <summary>
        /// Adds a new sale refund to the database.
        /// </summary>
        private async Task AddSaleRefund()
        {
            bool? confirmation = await DialogService.ShowMessageBox("Confirm Add Sale Return",
            "Are you sure you want to complete this sale return? No changes can be made once return is confirmed.",
            yesText: "Yes", cancelText: "No");

            if (confirmation == null)
            {
                return;
            }

            ClearFeedback();
            SaleRefundView newSaleRefund = new();
            // set up sale object with necessary information
            newSaleRefund.SaleID = SaleView.SaleID;
            newSaleRefund.EmployeeID = userID;

            foreach (var line in SaleDetailView)
            {
                if (line.ReturnQuantity > 0)
                {
                    SaleRefundDetailView newSaleRefundDetails = new();
                    newSaleRefundDetails.PartID = line.PartID;
                    newSaleRefundDetails.SellingPrice = line.SellingPrice;
                    newSaleRefundDetails.Quantity = line.ReturnQuantity;
                    newSaleRefundDetails.Reason = line.Reason;
                    newSaleRefund.SaleRefundDetails.Add(newSaleRefundDetails);
                }
            }

            try
            {
                var result = SalesReturnsService.AddSaleRefund(newSaleRefund);
                if (result.IsSuccess)
                {
                    newSaleRefund = result.Value;
                    feedbackMessage = $"Sale refund was successfully processed!";
                    isReturnComplete = true;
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
        /// Clears return and returns to home page.
        /// </summary>
        /// <param name="customerID"></param>
        private async Task CancelSaleRefund()
        {
            if (SaleView != null)
            {
                bool? answer = await DialogService.ShowMessageBox("Confirm Cancel",
                    "Do you wish to cancel the sale return and return to the home page?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                if (answer == null)
                {
                    return;
                }
            }
            Clear();
            NavigationManager.NavigateTo($"/");
        }

        /// <summary>
        /// Changes QtyRefund Dynamically. Updates UI.
        /// </summary>
        private async Task OnQtyRefundChanged(SaleDetailView item, int newValue)
        {
            hasDataChanged = true;
            item.ReturnQuantity = newValue;
            StateHasChanged(); // Ensure UI updates immediately
        }

        /// <summary>
        /// Changes Reason for refund dynamically. Updates UI.
        /// </summary>
        private async Task OnReasonChanged(SaleDetailView item, string
        newValue)
        {
            hasDataChanged = true;
            item.Reason = newValue;
            StateHasChanged(); // Ensure UI updates immediately
        }

        private void Clear()
        {
            // clear previous error details and messages
            ClearFeedback();
            SaleView = new();
            saleID = 0;
            noRecords = false;
            isReturnComplete = false;
            StateHasChanged(); // ensure UI updates immediately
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
