using Microsoft.AspNetCore.Components;
using PurchasingSystem.BLL;
using PurchasingSystem.ViewModels;

namespace ProjectWebApp.Components.Pages.Purchasing
{
    public partial class Search
    {
        #region Fields
        //  VendorID
        private int vendorID = 0;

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

        protected List<VendorDetailsView> Vendors { get; set; } = new();

        #endregion

        #region Methods
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            GetVendors();

            await InvokeAsync(StateHasChanged);
        }

        public void GetVendors()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = PurchasingService.GetVendors();
                if (result.IsSuccess)
                {
                    Vendors = result.Value;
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

        private void GoToPurchase(int vendorID)
        {
            NavigationManager.NavigateTo($"/Purchasing/PurchaseParts/{vendorID}");
        }
        #endregion
    }

}
