using BYSResults;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ProjectWebApp.Components;
using ReceivingSystem.BLL;
using ReceivingSystem.ViewModels;
using static MudBlazor.CategoryTypes;
namespace ProjectWebApp.Components.Pages.Receiving
{
    public partial class PODetail
    {
        #region Fiels
        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;

        [Parameter]
        public int orderID { get; set; }
        public string ForceCloseReason { get; set; }
        private List<string> errorDetails = new List<string>();
        public PurchaseOrderView po = new();
        private bool hasDataChanged = false;


        private MudForm receivingForm = new();
        [Inject]
        protected ReceivingService ReceivingService { get; set; } = default!;
        [Inject] IDialogService DialogService { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        #endregion
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            //	clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ReceivingService.GetOrderDetail(orderID);
                if (result.IsSuccess)
                    po = result.Value;
                else

                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        

        public async Task AddEditPO()
        {
            if(po.PurchaseOrderDetails.Any(i=>i.Returned > 0 && string.IsNullOrEmpty(i.Reason)))
            {
                errorMessage = "Any returned item must have a valid reason before submitting.";
                return;
            }
            if(!hasDataChanged)
            {
                await DialogService.ShowMessageBox(
                    "Nothing To Save",
                    "There is no data to Save.",
                    yesText: "Ok");
                return;
            }
            else
            {
                errorDetails.Clear();
                errorMessage = string.Empty;
                feedbackMessage = String.Empty;
                try
                {
                    var result = ReceivingService.AddEditOrder(po, false);
                    if (result.IsSuccess)
                    {
                        feedbackMessage = "Data successfully saved!";
                    }
                    else
                    {
                        errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                        errorMessage = "There was error saving Data!";
                    }

                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                }
            }
                
        }

        public PurchaseOrderView ForceClose()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;
            
            try
            {
                var result = ReceivingService.AddEditOrder(po, true);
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

        public async Task ResetForm()
        {
            {
                bool? result = await DialogService.ShowMessageBox(
                    "Confirm Reset",
                    "Are you sure you want to reset? All unsaved changes will be lost.",
                    yesText: "Yes",
                    cancelText: "Cancel"
                );

                if (result == true)
                {
                    // Reload the page
                    NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true);
                }
            }
        }
    }
}

//QOO update