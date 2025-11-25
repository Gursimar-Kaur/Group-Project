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

        #region Fields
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
        private int? selectedStandardJobId;
        public int? SelectedStandardJobId
        {
            get => selectedStandardJobId;
            set
            {
                selectedStandardJobId = value;
                UpdateJobDetailFromStandardJob(value);
            }
        }
        private int? selectedPartCategoryId;
        public int? SelectedPartCategoryId
        {
            get => selectedPartCategoryId;
            set
            {
                selectedPartCategoryId = value;
            }
        }
        private decimal Subtotal => (Job.JobParts.Sum(j => (j.Quantity * j.SellingPrice))) + (Job.JobDetails.Sum(j => (j.JobHours * 65.5M)));
        private decimal Discount => Subtotal * (Coupon.CouponDiscount * (decimal) 0.01);
        private decimal Gst => Subtotal * (decimal) 0.05;
        private decimal Total => Subtotal + Gst - Discount;
        #endregion

        #region Validation
        private bool isFormValid = false;
        private bool hasDataChanged = false;
        private bool CanSave()
        {
            if (hasDataChanged)
            {
                return true;
            }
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
        public List<PartView> Parts = default!;
        public List<JobPartView> JobParts = default!;
        public PartView Part { get; set; } = new();
        public CouponView Coupon { get; set; } = new();
        public List<CategoryView> PartCategories { get; set; } = new ();
        public StandardJobView StandardJob { get; set; } = new();
        public JobDetailView JobDetail { get; set; } = new();
        public JobView Job { get; set; } = new()
        {
            JobDetails = new List<JobDetailView>()
        };
        public List<JobDetailView> JobDetails { get; set; } = new();

        public decimal ShopRate = 65.50M;
        public string lastName = string.Empty;
        private bool _couponValid = false;

        #endregion

        #region Buttons
        private async Task AddService()
        {
            await orderEditForm.Validate();
            if (!isFormValid)
                return;

            // ensure collection is not null
            Job.JobDetails ??= new List<JobDetailView>();

            Job.JobDetails.Add(new JobDetailView
            {
                Description = JobDetail.Description,
                JobHours = JobDetail.JobHours,
                Comments = JobDetail.Comments
            });

            hasDataChanged = true;
            StateHasChanged();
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
        private void UpdateJobDetailFromStandardJob(int? jobId)
        {
            if (jobId == null)
            {
                // No selection -> clear custom job
                JobDetail = new JobDetailView();
                StandardJob = new StandardJobView();
                hasDataChanged = true;
                return;
            }

            var selected = StandardJobs?.FirstOrDefault(x => x.StandardJobID == jobId);

            if (selected != null)
            {
                JobDetail.Description = selected.Description;
                JobDetail.JobHours = selected.StandardHours;
            }

            hasDataChanged = true;
            StateHasChanged(); // Ensure UI updates immediately
        }
        private void RemoveJobDetail(JobDetailView detail)
        {
            if (Job.JobDetails == null)
                return;

            Job.JobDetails.Remove(detail);
            hasDataChanged = true;

            StateHasChanged();
        }
        private void AddPartToJob(PartView part)
        {
            if (part.TempQty <= 0)
                return;

            Job.JobParts ??= new List<JobPartView>();

            var jobPart = new JobPartView
            {
                PartID = part.PartID,
                Quantity = part.TempQty,
                SellingPrice = part.SellingPrice,
                RemoveFromViewFlag = part.RemoveFromViewFlag
            };

            var existing = Job.JobParts.FirstOrDefault(x => x.PartID == jobPart.PartID);
            if (existing != null)
            {
                existing.Quantity += jobPart.Quantity;
            }
            else
            {
                Job.JobParts.Add(jobPart);
            }

            part.QuantityOnHand -= part.TempQty;

            part.TempQty = 0;

            hasDataChanged = true;
            StateHasChanged();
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
        public void GetParts()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetParts();

                if (result.IsSuccess)
                {
                    Parts = result.Value;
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
        public void GetPartCategories()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetPartCategories();

                if (result.IsSuccess)
                {
                    PartCategories = result.Value;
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
        public void GetJobParts()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetJobParts();

                if (result.IsSuccess)
                {
                    JobParts = result.Value;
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
        public void GetCoupon(string CouponIDValue)
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ServicingService.GetCoupon(CouponIDValue);

                if (result.IsSuccess)
                {
                    Coupon = result.Value;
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
        public void ValidateCoupon(string CouponIDValue)
        {
            GetCoupon(CouponIDValue);

            if (Coupon == null)
            {
                _couponValid = false;
            }

            if (Coupon.StartDate < DateTime.Today && DateTime.Today < Coupon.EndDate )
            {
                _couponValid = true;
            }
            else
            {
                _couponValid = false;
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
                GetPartCategories();
                GetParts();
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
