using Microsoft.AspNetCore.Components;
using ProjectWebApp.Components.Pages.Receiving;
using PurchasingSystem.BLL;
using PurchasingSystem.ViewModels;

namespace ProjectWebApp.Components.Pages.Purchasing
{
    public partial class PurchaseParts
    {
        #region Fields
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

        //error list
        private List<string> errorDetails = new List<string>();
        #endregion

        #region Properties
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        protected PurchasingService PurchasingService { get; set; } = default!;

        protected VendorDetailsView Detail { get; set; } = new();

        protected List<POLinesAndPartsView> PartsInOrder = new();

        protected List<POLinesAndPartsView> AvailableParts = new();

        [Parameter]
        public int vendorID { get; set; } = 0;

        #endregion

        #region Methods
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            GetVendorDetails(vendorID);
            GetPartsInOrder(vendorID);
            GetAvailableParts(vendorID, PartsInOrder);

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
        private async Task ResetQTO(int partID)
        {
            //// clear previous error details and messages
            //errorDetails.Clear();
            //errorMessage = string.Empty;
            //feedbackMessage = String.Empty;

            //// wrap the service call in a try/catch to handle unexpected exceptions
            //try
            //{
            //    var result = PurchasingService.GetPart(partID);
            //    if (result.IsSuccess)
            //    {
            //        var part = result.Value;
            //        if (part != null)
            //        {
            //            part.QuantityToOrder = (part.ReorderLevel - (part.QuantityOnHand + part.QuantityOnOrder));
            //            result = part;
            //            RemovePartFromCart(partID);
            //            AddPartToCart(partID);
            //        }
            //    }
            //    else
            //    {
            //        errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            //    }
            //}
            //catch (Exception ex)
            //{
            //    // capture any exception message for display
            //    errorMessage = ex.Message;
            //}

            await InvokeAsync(StateHasChanged);
        }

        // Action Buttons
        private async Task Something()
        {
            Console.Write("Hello");
            await InvokeAsync(StateHasChanged);
        }

        #endregion
    }
}
