using BYSResults;
using ProjectWebApp.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ReceivingSystem.BLL;
using ReceivingSystem.ViewModels;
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
        public List<PurchaseOrderDetailView> poDetail = new();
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
                    poDetail = result.Value;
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
                var orderView = new PurchaseOrderView
                {
                    PurchaseOrderID = orderID,
                    //EmployeeID = Order.e          PASS FROM PREVIOUS PAGE
                    PurchaseOrderDetails = poDetail,
                };
                try
                {
                    var result = ReceivingService.AddEditOrder(orderView, false);
                    if (result.IsSuccess)
                        feedbackMessage = "Data successfully saved!";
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

        public List<PurchaseOrderDetailView> ForceClose()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;
            var orderView = new PurchaseOrderView
            {
                PurchaseOrderID = orderID,
                //EmployeeID = Order.e          PASS FROM PREVIOUS PAGE
                PurchaseOrderDetails = poDetail,
                Notes = ForceCloseReason
            };
            try
            {
                var result = ReceivingService.AddEditOrder(orderView, true);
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