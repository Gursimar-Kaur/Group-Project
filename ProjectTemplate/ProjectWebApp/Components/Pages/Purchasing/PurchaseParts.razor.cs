using Microsoft.AspNetCore.Components;
using PurchasingSystem.BLL;
using PurchasingSystem.ViewModels;

namespace ProjectWebApp.Components.Pages.Purchasing
{
    public partial class PurchaseParts
    {
        #region Fields
        //  VendorID
        private int vendorID = 0;
        private int partID = 0;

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

        #endregion
    }
}
