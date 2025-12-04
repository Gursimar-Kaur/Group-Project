using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using PurchasingSystem.BLL;
using PurchasingSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Purchasing
{
    public partial class Search
    {
        #region Fields
        //  VendorID
        private int vendorID = 0;

        // EmployeeID (for authentication and po add/edit)
        private string? employeeID;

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

            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity != null && user.Identity.IsAuthenticated)
            {
                employeeID = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }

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
