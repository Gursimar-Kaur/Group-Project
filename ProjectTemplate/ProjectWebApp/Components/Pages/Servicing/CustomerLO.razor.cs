using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyModel;
using MudBlazor;
using ProjectWebApp.Components.Account.Pages.Manage;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using ServicingSystem.BLL;
using ServicingSystem.DAL;
using ServicingSystem.ViewModels;
using System.Data;
using System.Security.Claims;


namespace ProjectWebApp.Components.Pages.Servicing
{
    public partial class CustomerLO
    {
        #region Supporting Members (Do not modify)
        // exposes the collected error details
        public List<string> ErrorDetails => errorDetails;
        #endregion

        #region Blazor Fields
        // feedback message to display to the user.
        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;
        private List<string> errorDetails = new List<string>();

        private string? userId;
        private string? userName;
        private string? email;
        private List<string> roles = new();

        [Inject]
        protected ServicingService ServicingService { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;
        #endregion

        #region Validation
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;
        #endregion

        #region Fields to hold resulting data

        public List<CustomerView> Customers = [];
        public CustomerVehicleView CustomerVehicle = default!;
        public List<CustomerVehicleView> CustomerVehicles = default!;
        public string lastName = string.Empty;

        #endregion

        public void GetCustomers(string lastName)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetCustomers(lastName);
                if (result.IsSuccess)
                    Customers = result.Value;
                else
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

        }
        public void GetCustomerVehicles(int customerID)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetCustomerVehicles(customerID);

                if (result.IsSuccess)
                    CustomerVehicles = result.Value;
                else
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        private void EditVehicle(string vehicleIdentification)
        {
            NavigationManager.NavigateTo($"servicing/job/{vehicleIdentification}");
        }
        private void Search()
        {
            //	clear the previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            //  clear customer list
            Customers.Clear();

            //	wrap the service call in a try/catch to handle unexpected exceptions
            try
            {
                GetCustomers(lastName);
            }
            catch (Exception ex)
            {
                // for display of errors
                errorMessage = ex.Message;
            }
        }
        private async Task Clear()
        {
            bool? confirm = await DialogService.ShowMessageBox("Confirm Clear",
    "Are you sure that you would like to clear? You will lose all data.",
    yesText: "Yes", cancelText: "No");

            //  true means affirmative action (e.g. "Yes")
            //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
            if (confirm == null)
            {
                return;
            }
            // clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;
            lastName = string.Empty;
            //  clear customer list
            Customers.Clear();
            CustomerVehicles.Clear();
            StateHasChanged(); // ensure UI updates immediately
        }

        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity is not null && user.Identity.IsAuthenticated)
            {
                roles = user.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            }
        }
    }
}

