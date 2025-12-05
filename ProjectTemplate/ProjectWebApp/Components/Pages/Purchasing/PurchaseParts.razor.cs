using BYSResults;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using ProjectWebApp.Components.Pages.Receiving;
using PurchasingSystem.BLL;
using PurchasingSystem.ViewModels;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using ServicingSystem.Entities;
using System.Data;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Purchasing
{
    public partial class PurchaseParts
    {
        #region Fields
        // EmployeeID (for authentication and po add/edit)
        private string? employeeID = "";

        // Enables/disables place button
        private bool roleCanPlace = false;

        private bool orderPlaced = false;

        private decimal SubTotal => PartsInOrder.Sum(p => p.QuantityToOrder * p.PurchasePrice);
        private decimal GST => SubTotal * (decimal)0.05;
        private decimal Total => SubTotal + GST;

        //  Tells us if the search has been performed
        private bool noRecords;

        //  The feedback message
        private string feedbackMessage = string.Empty;

        //  The error message
        private string errorMessage = string.Empty;

        //  has feedback
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);

        //  has error
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;

        //  error list
        private List<string> errorDetails = new List<string>();

        //  affects whether certain buttons are enabled or disabled
        bool isOrderValid => SavePlaceValidation();
        #endregion

        #region Properties
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;

        [Inject] protected IDialogService DialogService { get; set; } = default!;

        [Inject]
        protected PurchasingService PurchasingService { get; set; } = default!;

        protected VendorDetailsView Detail { get; set; } = new();

        protected List<POLinesAndPartsView> PartsInOrder = new();

        protected List<POLinesAndPartsView> AvailableParts = new();

        [Parameter]
        public int vendorID { get; set; } = 0;
        [Parameter]
        public int poID { get; set; } = 0;
        [Parameter]
        public DateTime OrderDate { get; set; }


        #endregion

        #region Methods
        #region Setup
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity != null && user.Identity.IsAuthenticated)
            {
                employeeID = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                roleCanPlace = user.IsInRole("Shop Manager");
            }

            if (vendorID != 0)
            {
                GetVendorDetails(vendorID);
                GetPartsInOrder(vendorID);
                GetAvailableParts(vendorID, PartsInOrder);
            }

            await InvokeAsync(StateHasChanged);
        }

        public void GetVendorDetails(int vendorID)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = PurchasingService.GetVendorDetails(vendorID);
                if (result.IsSuccess)
                {
                    Detail = result.Value;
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
        }

        public void GetPartsInOrder(int vendorID)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = PurchasingService.GetPartsInOrder(vendorID);
                if (result.IsSuccess)
                {
                    PartsInOrder = result.Value;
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
        }

        public void GetAvailableParts(int vendorID, List<POLinesAndPartsView> partsInOrder)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = PurchasingService.GetAvailableParts(vendorID, partsInOrder);
                if (result.IsSuccess)
                {
                    AvailableParts = result.Value;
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
        }
        #endregion


        #region Table Action Buttons
        private async Task AddPartToCart(int partID)
        {
            var part = AvailableParts.FirstOrDefault(x => x.PartID == partID);
            if (part != null)
            {
                var invoiceLine = new POLinesAndPartsView();
                invoiceLine.PartID = partID;
                invoiceLine.Description = part.Description;
                invoiceLine.QuantityOnHand = part.QuantityOnHand;
                invoiceLine.ReorderLevel = part.ReorderLevel;
                invoiceLine.QuantityOnOrder = part.QuantityOnOrder;
                invoiceLine.QuantityToOrder = 0;
                invoiceLine.PurchasePrice = part.PurchasePrice;

                PartsInOrder.Add(invoiceLine);
                AvailableParts.Remove(part);
            }

            await InvokeAsync(StateHasChanged);
        }

        private async Task RemovePartFromCart(int partID)
        {
            // clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;

            // wrap the service call in a try/catch to handle unexpected exceptions
            try
            {
                var result = PurchasingService.GetPart(partID);
                if (result.IsSuccess)
                {
                    var part = result.Value;
                    if (part != null)
                    {
                        AvailableParts.Add(part);
                        AvailableParts = AvailableParts.OrderBy(x => x.Description).ToList();

                        var invoiceLine = PartsInOrder.FirstOrDefault(x => x.PartID == partID);
                        if (invoiceLine != null)
                        {
                            PartsInOrder.Remove(invoiceLine);
                        }
                    }
                }
                else
                {
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                }
            }
            catch (Exception ex)
            {
                // capture any exception message for display
                errorMessage = ex.Message;
            }

            await InvokeAsync(StateHasChanged);
        }
        #endregion


        #region Main Action Buttons
        //  Save
        private async Task SaveUpdate()
        {
            // clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;

            // wrap the service call in a try/catch to handle unexpected exceptions
            try
            {
                PurchaseOrderView poView = new();
                poView.PurchaseOrderID = poID;
                poView.PurchaseOrderNumber = poID;
                poView.TaxAmount = GST;
                poView.SubTotal = SubTotal;
                poView.EmployeeID = employeeID;
                poView.VendorID = vendorID;
                poView.PartsInOrder = PartsInOrder;

                var result = PurchasingService.AddEditPO(poView, false);
                
                if (result != null)
                {
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                }
            }
            catch (Exception ex)
            {
                // capture any exception message for display
                errorMessage = ex.Message;
            }

            orderPlaced = true;
            await InvokeAsync(StateHasChanged);
        }

        //  Place
        private async Task Place()
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Order",
                "Are you sure you want to place this purchase order? Once an order is placed it cannot be deleted or modified.",
                yesText: "Yes", cancelText: "No");

            //  true means affirmative action (e.g. "Yes")
            //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
            if (result == null)
            {
                // clear previous error details and messages
                errorDetails.Clear();
                errorMessage = string.Empty;
                feedbackMessage = String.Empty;

                PurchaseOrderView poView = new();

                poView.TaxAmount = GST;
                poView.SubTotal = SubTotal;
                poView.EmployeeID = employeeID;
                poView.VendorID = vendorID;
                poView.PartsInOrder = PartsInOrder;

                foreach (var part in PartsInOrder)
                {
                    POLinesAndPartsView partView = new();
                    partView.PartID = part.PartID;
                    partView.PurchaseOrderDetailID = part.PurchaseOrderDetailID;
                    partView.QuantityToOrder = part.QuantityToOrder;
                    poView.PartsInOrder.Add(partView);
                }

                try
                {
                    var poResult = PurchasingService.AddEditPO(poView, true);
                    if (poResult.IsSuccess)
                    {
                        poView = poResult.Value;
                        orderPlaced = true;
                    }
                    else
                    {
                        errorDetails = BlazorHelperClass.GetErrorMessages(poResult.Errors.ToList());
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                }

                await InvokeAsync(StateHasChanged);

            }
        }


        //  Delete (Needs to be implemented)
        private async Task Delete()
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete purchase order?  This purchase order will be deleted permanently.",
                yesText: "Yes", cancelText: "No");

            //  true means affirmative action (e.g. "Yes")
            //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
            if (result == null)
            {
                return;
            }

            if (result == true)
            {
                //  Clear vendor details and both tables
                Detail = new();
                PartsInOrder.Clear();
                AvailableParts.Clear();

                await InvokeAsync(StateHasChanged);
                NavigationManager.NavigateTo($"/Purchasing/Search");
            }
        }

        //  Clear
        private async Task Clear()
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Clear",
                "Are you sure you want to clear purchase order?  All unsaved changes will be lost.",
                yesText: "Yes", cancelText: "No");

            //  true means affirmative action (e.g. "Yes")
            //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
            if (result == null)
            {
                return;
            }

            if (result == true)
            {
                //  Clear vendor details and both tables
                Detail = new();
                PartsInOrder.Clear();
                AvailableParts.Clear();

                await InvokeAsync(StateHasChanged);
                NavigationManager.NavigateTo($"/Purchasing/Search");
            }
        }


        #endregion


        #region Validation
        private bool SavePlaceValidation()
        {
            //  Checks validation for disabling Save/Update and Place buttons
            bool isValid = true;

            if (vendorID == 0 || PartsInOrder.Count == 0)
            {
                isValid = false;
            }

            foreach (POLinesAndPartsView part in PartsInOrder)
            {
                if (part.QuantityToOrder == 0 || part.PurchasePrice < 0)
                {
                    isValid = false;
                }
            }

            return isValid;
        }

        #endregion
        #endregion
    }
}
