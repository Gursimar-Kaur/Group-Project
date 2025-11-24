using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyModel;
using ServicingSystem.ViewModels;
using ServicingSystem.BLL;
using ServicingSystem.DAL;


namespace ProjectWebApp.Components.Pages.Servicing
{
    public partial class CustomerService
    {
        #region Supporting Members (Do not modify)
        // exposes the collected error details
        public List<string> ErrorDetails => errorDetails;
        #endregion

        #region Fields from Blazor Page Code-Behind
        // feedback message to display to the user.
        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;
        private List<string> errorDetails = new List<string>();
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;
        #endregion

        [Inject]
        protected ServicingService ServicingService { get; set; } = default!;
        //  inject the NavigationManager dependency
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        //Injects the ReceivingService dependency
        #endregion

        #region Fields to hold resulting data

        public List<CustomerView> Customers = [];
        public CustomerVehicleView CustomerVehicle = new();
        public List<CustomerVehicleView> CustomerVehicles = new();
        public List<StandardJobView> StandardJobs = new();
        public JobView Job = new();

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

        public void GetVehicle(int vehicleID)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetVehicle(vehicleID);

                if (result.IsSuccess)
                    CustomerVehicle = result.Value;
                else
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public void GetStandardJobs()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetStandardJobs();

                if (result.IsSuccess)
                    StandardJobs = result.Value;
                else
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public void GetJob(int jobID)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetJob(jobID);

                if (result.IsSuccess)
                    Job = result.Value;
                else
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public JobView AddEditJob(JobView jobView)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;

            try
            {
                var result = ServicingService.AddEditJob(jobView);
                if (result.IsSuccess)
                    return result.Value;
                else
                {
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                    return null;
                }

            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }
    }
}
