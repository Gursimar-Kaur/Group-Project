using Microsoft.AspNetCore.Components;
using MudBlazor;
using ServicingSystem.BLL;
using ServicingSystem.Entities;
using ServicingSystem.ViewModels;
using static MudBlazor.CategoryTypes;

namespace ProjectWebApp.Components.Pages.Servicing
{
    public partial class Servicing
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

        [Inject]
        protected ServicingService ServicingService { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;

        [Parameter]
        public string VehicleIdentification { get; set; } = default!;

        private MudForm? orderEditForm;
        #endregion

        #region Validation
        private bool isFormValid = false;
        private bool hasDataChanged = false;
        private bool CanSave()
        {
            // ADD MORE
            return false;
        }
        private string closeButtonText => hasDataChanged ? "Cancel" : "Close";

        #endregion

        #region Fields to hold resulting data

        public List<CustomerView> Customers = [];
        public CustomerVehicleView CustomerVehicle = default!;
        public List<CustomerVehicleView> CustomerVehicles = default!;
        public List<StandardJobView> StandardJobs = default!;
        public StandardJobView StandardJob { get; set; } = new();
        public JobDetailView JobDetail { get; set; } = new();
        public JobView Job { get; set; } = new()
        {
            JobDetails = new List<JobDetailView>()
        };
        public List<JobDetailView> JobDetails { get; set; } = new();

        public decimal ShopRate = 65.50M;
        public string lastName = string.Empty;

        #endregion

        #region Buttons
        private async Task AddService()
        {
            await orderEditForm.Validate();
            Job.JobDetails.Add(JobDetail);

            hasDataChanged = true;
            StateHasChanged(); // Ensure UI updates immediately
        }
        private async Task Reset()
        {
            if (hasDataChanged)
            {
                bool? result = await DialogService.ShowMessageBox("Confirm Reset",
                    "Do you wish to reset the editor?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                //  true means affirmative action (e.g. "Yes")
                //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
                if (result == null)
                {
                    return;
                }
            }
            StandardJob = null;
            JobDetail.Description = string.Empty;
            JobDetail.JobHours = 0;
            JobDetail.Comments = string.Empty;
        }
        private async Task Save()
        {
            //	clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            //	wrap the service call in a try/catch to handle unexpected exception
            try
            {
                bool? confirm = await DialogService.ShowMessageBox("Confirm Save",
                    "Are you sure that this service is finished? Please confirm before saving",
                    yesText: "Yes", cancelText: "No");

                //  true means affirmative action (e.g. "Yes")
                //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
                if (confirm == null)
                {
                    return;
                }

                var result = ServicingService.AddEditJob(Job);
                if (result.IsSuccess)
                {
                    Job = result.Value;
                    feedbackMessage = "Data was successfully saved!";

                    //  reset change tracking
                    hasDataChanged = false;
                    orderEditForm.ResetTouched();  //  reset the touched
                }
                else
                {
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                }
            }
            catch (Exception ex)
            {
                //	capture any exception message for display
                errorMessage = ex.Message;
            }
        }
        private async Task Cancel()
        {
            if (hasDataChanged)
            {
                bool? result = await DialogService.ShowMessageBox("Confirm Cancel",
                    "Do you wish to close the editor?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                //  true means affirmative action (e.g. "Yes")
                //  null means the user dismissed the dialog (e.g. clicking "No" or closing the dialog)
                if (result == null)
                {
                    return;
                }
            }

            NavigationManager.NavigateTo("servicing");
        }

        #endregion

        #region 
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
                {
                    StandardJobs = result.Value;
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
        public void GetJob(string VIN)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetJob(VIN);

                if (result.IsSuccess)
                {
                    Job = result.Value;
                    JobDetails = Job.JobDetails;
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
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            //	clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                GetJob(VehicleIdentification);
                GetStandardJobs();
            }
            catch (Exception ex)
            {
                //	capture any exception message for display
                errorMessage = ex.Message;
            }
        }
        #endregion


    }
}
