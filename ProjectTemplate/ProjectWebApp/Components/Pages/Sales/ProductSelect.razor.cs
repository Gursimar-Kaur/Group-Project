using Microsoft.AspNetCore.Components;
using MudBlazor;
using SalesReturnsSystem.BLL;
using SalesReturnsSystem.ViewModels;
using System.Security.Claims;

namespace ProjectWebApp.Components.Pages.Sales
{
    public partial class ProductSelect
    {
        #region Fields
        // feedback message
        private string feedbackMessage = string.Empty;

        //  error message
        private string errorMessage = string.Empty;

        // has feedback
        private bool hasFeedback => !string.IsNullOrWhiteSpace(feedbackMessage);

        //  has error
        private bool hasError => !string.IsNullOrWhiteSpace(errorMessage) || errorDetails.Count() > 0;

        //error list
        private List<string> errorDetails = new List<string>();

        private bool noRecords = false,
                     isFormValid = false;

        private string phoneNumber = string.Empty,
                        name = string.Empty;

        // auth fields
        private string? userID;
        private string? username;
        private string? email;
        private List<string> roles = new();

        private List<PartSelectView> partsList { get; set; } = new();
        private List<PartSelectView> shoppingCart { get; set; } = new();

        private int categoryID = 0;
        #endregion

        #region Properties
        [Inject]
        protected SalesReturnsService SalesReturnsService { get; set; } = default!;
        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;
        [Inject]
        protected CartState CartState { get; set; }

        protected List<CategorySelectView> Categories { get; set; } = default!;
        protected List<int> existingCartItems = new List<int>();

        [Parameter]
        public int CustomerID { get; set; } = 0;
        #endregion

        #region

        /// <summary>
        /// Sets cart state.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity is not null && user.Identity.IsAuthenticated)
            {
                userID = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                username = user.Identity.Name;
                email = user.FindFirst(ClaimTypes.Email)?.Value;
                roles = user.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            }

            var result = SalesReturnsService.GetCategories();
            if (result.IsSuccess)
            {
                Categories = result.Value;
            }
            else
            {
                errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
            }

            try
            {
                // If a cart in the state, copy it to local list
                if (CartState.Cart != null)
                {
                    shoppingCart = CartState.Cart.ToList();
                    categoryID = shoppingCart.Select(x => x.CategoryID).FirstOrDefault();

                    // if any line is invalid, changes quantity to 1
                    foreach (var line in shoppingCart)
                    {
                        if (line.Quantity < 1)
                        {
                            line.Quantity = 1;
                        }
                    }

                    // Build list of PartIDs already in the cart so not shown in inventory
                    existingCartItems = shoppingCart.Select(x => x.PartID).ToList();
                    var partResults = SalesReturnsService.GetParts(categoryID, existingCartItems);

                    if (partResults.IsSuccess)
                    {
                        // populate the inventory with parts not currently in the cart
                        partsList = partResults.Value;
                    }
                    else
                    {
                        // this is to prevent an automatic error thrown on edge case that person has every part in their cart
                        if (partsList.Count > 0)
                        {
                            errorDetails = BlazorHelperClass.GetErrorMessages(partResults.Errors.ToList());
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                // capture any unexpected exception messages for display
                errorMessage = ex.Message;
            }

            await InvokeAsync(StateHasChanged);
        }


        /// <summary>
        /// Gets all parts within a given category ID.
        /// </summary>
        private void GetParts()
        {
            // clear previous error details and messages
            ClearFeedback();

            try
            {
                existingCartItems = shoppingCart.Select(x => x.PartID).ToList();
                if (categoryID == 5)
                {
                    var result = SalesReturnsService.GetParts(existingCartItems);
                    if (result.IsSuccess)
                    {
                        partsList = result.Value;
                    }
                    else
                    {
                        errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                    }
                }
                else { 
                    var result = SalesReturnsService.GetParts(categoryID, existingCartItems);
                    if (result.IsSuccess)
                    {
                        partsList = result.Value;
                    }
                    else
                    {
                        errorDetails = BlazorHelperClass.GetErrorMessages(result.Errors.ToList());
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

            StateHasChanged(); // Ensure UI updates immediately
        }

        /// <summary>
        /// Adds the part to the cart.
        /// </summary>
        private async Task AddPartToCart(int partID)
        {
            var part = partsList.FirstOrDefault(x => x.PartID == partID);
            if (part != null)
            {
                part.Quantity = 1;
                shoppingCart.Add(part);
                partsList.Remove(part);
            }
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Removes the part from the cart.
        /// </summary>
        private async Task RemovePartFromCart(int partID)
        {
            var part = shoppingCart.FirstOrDefault(x => x.PartID == partID);
            if (part != null)
            {
                part.Quantity = 0;
                partsList.Add(part);
                partsList = partsList.OrderBy(x => x.Description).ToList();
                shoppingCart.Remove(part);
            }
            await InvokeAsync(StateHasChanged);
        }


        /// <summary>
        /// Clears all data/resets page.
        /// </summary>
        private async Task Clear()
        {
            if (categoryID > 0 || shoppingCart.Count > 0 || partsList.Count > 0)
            {
                bool? answer = await DialogService.ShowMessageBox("Confirm Clear",
                    "Do you wish to clear all data?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                if (answer == null)
                {
                    return;
                }
            }
            ClearFeedback();
            shoppingCart.Clear();
            existingCartItems.Clear();
            partsList.Clear();
            categoryID = 0;

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Clears all items from the cart.
        /// </summary>
        private async Task ClearCart()
        {
            // if cart isn't empty, prompts user to confirm the action
            if (shoppingCart.Count > 0)
            {
                bool? answer = await DialogService.ShowMessageBox("Confirm Clear Cart",
                    "Do you wish to clear the cart?  All unsaved changes will be lost.",
                    yesText: "Yes", cancelText: "No");

                if (answer == null)
                {
                    return;
                }
            }
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;

            // resets the quantity for each item in the cart
            // and re-adds it back to the selectedParts list
            foreach (var cartItem in shoppingCart)
            {
                cartItem.Quantity = 0;
                partsList.Add(cartItem);
            }

            shoppingCart.Clear();

            await InvokeAsync(StateHasChanged);
        }

        // Navigation Methods

        /// <summary>
        /// Saves cart state and goes to to cart page.
        /// </summary>
        /// <param name="customerID"></param>
        private void GoToCart(int customerID)
        {
            CartState.Cart = shoppingCart;
            NavigationManager.NavigateTo($"/Sales/Cart/{customerID}");
        }

        // Helper

        ///  <summary>
        /// Helper method to clean up code a bit by clearing all feedback.
        /// </summary>
        private void ClearFeedback()
        {
            feedbackMessage = string.Empty;
            errorMessage = string.Empty;
            errorDetails.Clear();
        }
        #endregion
    }
}
