using BYSResults;
using ProjectWebApp.Components;
using Microsoft.AspNetCore.Components;
using ReceivingSystem.BLL;
using ReceivingSystem.ViewModels;


namespace ProjectWebApp.Components.Pages.Receiving
{
    public partial class Receiving
    {
        #region Fiels
        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;
        private List<string> errorDetails = new List<string>();
        #endregion
        #region Properties
        private bool noRecords;
        public List<PurchaseOrderView> Orders = [];


        //Injects the ReceivingService dependency
        [Inject]
        protected ReceivingService ReceivingService { get; set; } = default!;
        //  inject the NavigationManager dependency
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        
        #endregion

        #region Methods
        public void GetOrders()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                var result = ReceivingService.GetPurchaseOrders();
                if
                    (result.IsSuccess)
                    Orders = result.Value;
                else 
                    if (result.Errors.Any(e => e.Code == "No Customers"))
                    {
                        noRecords = true;
                    }
                    errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            //    clear previous error details and messages
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            try
            {
                GetOrders();
            }
            catch (Exception ex)
            {
                //    capture any exception message for display
                errorMessage = ex.Message;
            }
        }
        private void ViewOrder(int orderID)
        {
            NavigationManager.NavigateTo($"/Receiving/Receiving/{orderID}");
        }

        #endregion
    }
}
