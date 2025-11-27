using BYSResults;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ProjectWebApp.Components;
using ProjectWebApp.Components.Pages.Servicing;
using ReceivingSystem.BLL;
using ReceivingSystem.ViewModels;
using ServicingSystem.Entities;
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
        private List<string> errorDetails = new List<string>();
        public PurchaseOrderView po = new();
        private bool hasDataChanged = false;

        private string UOItemDescription { get; set; } = string.Empty;
        private string VendorPartNum { get; set; } = string.Empty;
        private int quantity { get; set; } = 0;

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
                    return;
                    var result = ReceivingService.AddEditOrder(po);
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
        private bool ReceiveDisabled => HasRowErrors();
        private bool HasRowErrors()
        {
            foreach (var item in po.PurchaseOrderDetails)
            {
                if (item.Received < 0)
                    return true;

                if (item.Received > item.Outstanding)
                    return true;

                if (item.Returned < 0)
                    return true;

                if (item.Returned > 0 && string.IsNullOrWhiteSpace(item.Reason))
                    return true;
            }
            return false;
        }

        private async Task AddUnOrderedItem()
        {
            if (!string.IsNullOrWhiteSpace(UOItemDescription) && !string.IsNullOrWhiteSpace(VendorPartNum) && quantity != 0)
            {
                int itemId = po.UnorderedPurchaseItemCartView.Any() ? po.UnorderedPurchaseItemCartView.Max(x => x.UnorderedItemID + 1) : 1;
                po.UnorderedPurchaseItemCartView.Add(new UnorderedPurchaseItemCartView()
                {
                    UnorderedItemID = itemId,
                    Description = UOItemDescription,
                    VendorPartNumber = VendorPartNum,
                    Quantity = quantity
                });
                //reset form
                await InvokeAsync(StateHasChanged);
                UOItemDescription = string.Empty;
                VendorPartNum = string.Empty;
                quantity = 0;
            }
            else
            {
                errorMessage = "One of the following is missing: Item Description, Vendor Part Number , Quantity.";
            }
        }
        private void RemoveItem(int itemID)
        {
            var selectedItem = po.UnorderedPurchaseItemCartView.FirstOrDefault(x => x.UnorderedItemID == itemID);
            if (selectedItem != null)
            {
                po.UnorderedPurchaseItemCartView.Remove(selectedItem);
            }
        }

        private async Task ClearItems()
        {
            bool? result = await DialogService.ShowMessageBox(
                    "Confirm Reset",
                    "Are you sure you want to clear? All unsaved changes will be lost.",
                    yesText: "Yes",
                    cancelText: "Cancel"
                );

            if (result == true)
            {
                UOItemDescription = string.Empty;
                VendorPartNum = string.Empty;
                quantity = 0;
            }
        }

        public void ForceClose()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;
            
            try
            {
                return;
                var result = ReceivingService.AddEditOrder(po);
                if (result.IsSuccess)
                feedbackMessage = "Order has successfully been closed!";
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

        public async Task ResetForm()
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
