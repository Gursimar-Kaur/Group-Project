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
        #region Validation
        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;

        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);
        private bool hasError =>  !string.IsNullOrEmpty(errorMessage) || errorDetails.Count() > 0;
        #endregion

        #region Fields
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
                //get all order details
                var result = ReceivingService.GetOrderDetail(orderID);
                if (result.IsSuccess)
                    po = result.Value;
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

        private MudForm form;

        public async Task AddEditPO()
        { 
            //if nothing change throw a dialogue box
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
                    var result = ReceivingService.AddEditOrder(po);
                    if (result.IsSuccess)
                    {
                        await DialogService.ShowMessageBox(
                                "Order saved Successfully",
                                "Order have been received successfully",
                                yesText: "Ok");
                        NavigationManager.NavigateTo($"/Receiving/Receiving");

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
        //if all business rules met then enable receive btn
        private bool ReceiveDisabled => HasRowErrors();
        private bool HasRowErrors()
        {
            bool hasChanged = po.PurchaseOrderDetails.All(x => x.Received == 0 && x.Returned == 0 && po.UnorderedPurchaseItemCartView.Count() == 0);
            if (hasChanged)
            {
                return true;
            }

            foreach (var item in po.PurchaseOrderDetails)
            {
                // if received item is less than 0 then hasRowErrors = true
                if (item.Received < 0)
                    return true;

                // if received item is more than outstanding then hasRowErrors = true
                if (item.Received > item.Outstanding)
                    return true;

                // if returned item is less than 0 then hasRowErrors = true
                if (item.Returned < 0)
                    return true;

                // if there is a  returned item but no reason given then hasRowErrors = true
                if (item.Returned > 0 && string.IsNullOrWhiteSpace(item.Reason))
                    return true;
            }
            return false;
        }

        private async Task AddUnOrderedItem()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            // add the unordered purchase item to po but will only be saved when receive btn is clicked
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
                //reset values
                UOItemDescription = string.Empty;
                VendorPartNum = string.Empty;
                quantity = 0;
                hasDataChanged = true;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(UOItemDescription))
                {
                    errorDetails.Add("Item Description is required ");
                }
                if (string.IsNullOrWhiteSpace(VendorPartNum))
                {
                    errorDetails.Add("Vendor Part Number is required ");
                }
                if (quantity == 0)
                {
                    errorDetails.Add("Quantity is required ");
                }
            }
        }
        private void RemoveItem(int itemID)
        {
           // remove items from the list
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

        public async void ForceClose()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = String.Empty;
            
            try
            {
                var result = ReceivingService.AddEditOrder(po);
                if (result.IsSuccess)
                {
                    await DialogService.ShowMessageBox(
                                    "Order closed Successfully",
                                    "Order have been closed successfully",
                                    yesText: "Ok");
                    NavigationManager.NavigateTo($"/Receiving/Receiving");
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

        public async Task ResetForm()
        {
            if (hasDataChanged)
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
