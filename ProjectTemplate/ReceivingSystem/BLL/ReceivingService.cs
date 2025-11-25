using ReceivingSystem.DAL;
using ReceivingSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using ReceivingSystem.ViewModels;
using BYSResults;
namespace ReceivingSystem.BLL
{
    public class ReceivingService
    {
        private readonly eBike_2025CleanContext _hogWildContext;

        //  constructor for the WorkingVersionsService class.
        internal ReceivingService(eBike_2025CleanContext hogWildContext)
        {
            //  Initialize the _hogWildContext field with the provided HogWildContext instance.
            _hogWildContext = hogWildContext;
        }

        public Result<List<PurchaseOrderView>> GetPurchaseOrders()
        {
            var result = new Result<List<PurchaseOrderView>>();

            #region Business Logic and Parameter Exceptions
            //	Business Rules
            // 	These are processing rules that need to be satisfied
            //		for valid data
            //		Rule:  Orders that have already been closed should not be displayed.
            #endregion

            //  artist that meet our criteria
            var orders = _hogWildContext.PurchaseOrders
                        .Where(x => x.OrderDate != null && x.Closed == false)
                        .Select(po => new PurchaseOrderView
                        {
                            PurchaseOrderID = po.PurchaseOrderID,
                            OrderDate = po.OrderDate,
                            VendorName = po.Vendor.VendorName,
                            Phone = po.Vendor.Phone

                        }).ToList();

            // if no orders were found 
            if (orders.Count() == 0)
            {
                result.AddError(new BYSResults.Error("No Order", $"There is no order to display"));
                //	need to exit because we will not be able to add a null artist
                //	to the result if there are any errors
                return result;
            }
            //	return the result
            return result.WithValue(orders);
        }

        public Result<List<PurchaseOrderDetailView>> GetOrderDetail(int orderID)
        {
            var result = new Result<List<PurchaseOrderDetailView>>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		rule:	orderID must be valid ///we are passing it so do we need to check?
            if (orderID == 0)
            {
                return result.AddError(new BYSResults.Error("Missing Information",
                                "Please provide a invoice id."));
            }
            //		rule: 	removeFromViewFlag must be false

            #endregion

            var orderDetails = _hogWildContext.PurchaseOrderDetails
                                    .Where(o => (o.PurchaseOrderID == orderID
                                                 && !o.RemoveFromViewFlag))
                                    .Select(o => new PurchaseOrderDetailView
                                    {
                                        PartID = o.PartID,
                                        PartDescription = o.Part.Description,
                                        OrderQty = o.Quantity,
                                        Outstanding = o.Quantity - o.ReceiveOrderDetails.Sum(x => x.QuantityReceived),
                                        //Received = o.ReceiveOrderDetails.Sum(x => x.QuantityReceived),
                                        //Returned = o.ReturnedOrderDetails.Sum(t => t.Quantity),
                                        //Reason = o.ReturnedOrderDetails.Select(t => t.Reason).FirstOrDefault(),
                                    }).ToList();


            return result.WithValue(orderDetails);
        }

        public Result<List<PurchaseOrderDetailView>> AddEditOrder(PurchaseOrderView orderView, bool forceClose)
        {
            var result = new Result<List<PurchaseOrderDetailView>>();
            #region Business Rule
            //	These are processing rules that need to be satisfied for valid data

            foreach (PurchaseOrderDetailView purchaseOrderDetailView in orderView.PurchaseOrderDetails)
            {
                //		rule:	Any returned item must have a valid reason before submitting.
                if (purchaseOrderDetailView.Returned > 0 && string.IsNullOrEmpty(purchaseOrderDetailView.Reason))
                {
                    return result.AddError(new BYSResults.Error("Invalid Information", "Any returned item must have a valid reason before submitting."));
                }

                PurchaseOrderDetail orderDetail = _hogWildContext.PurchaseOrderDetails
                                .Where(i => i.PurchaseOrderID == orderView.PurchaseOrderID && i.PartID == purchaseOrderDetailView.PartID
                                                && !i.RemoveFromViewFlag
                                ).Select(i => i).FirstOrDefault();

                var outstanding = orderDetail.Quantity - orderDetail.ReceiveOrderDetails.Sum(r => r.QuantityReceived);

                //		rule: 	Received quantity must not exceed the outstanding amount.
                if (purchaseOrderDetailView.Received > outstanding)
                {
                    return result.AddError(new BYSResults.Error("Invalid Information", "Received quantity must not exceed the outstanding amount."));
                }


                foreach (var UnorderedPurchaseItem in orderView.UnorderedPurchaseItemCartView)
                {
                    //rule: Unordered Purchase Item's description cannot be null

                    if (string.IsNullOrEmpty(UnorderedPurchaseItem.Description))
                    {
                        return result.AddError(new BYSResults.Error("Missing Information", "Unordered Purchase Item's description cannot be null."));
                    }

                    //rule: Vendor Part Number cannot be null
                    if (string.IsNullOrEmpty(UnorderedPurchaseItem.VendorPartNumber))
                    {
                        return result.AddError(new BYSResults.Error("Missing Information", "Vendor Part Number cannot be null."));
                    }
                    //rule:  quantity must be at least 1
                    if (UnorderedPurchaseItem.Quantity < 1)
                    {
                        result.AddError(new BYSResults.Error("Invalid Data", $"Quantity of unordered Items to Return should be atleast one"));
                    }
                }

            }

            if (result.IsFailure)
            {
                return result;
            }
            #endregion

            var receiveOrder = new ReceiveOrder
            {
                PurchaseOrderID = orderView.PurchaseOrderID,
                ReceiveDate = DateTime.Now,
                EmployeeID = orderView.EmployeeID
            };
            //if all qty are received close the order or forceClosed
            var po = _hogWildContext.PurchaseOrders
                                    .FirstOrDefault(i => i.PurchaseOrderID == orderView.PurchaseOrderID
                                    && !i.RemoveFromViewFlag);
            if (forceClose)
            {
                po.Closed = true;
                po.Notes = orderView.Notes;
            }
            else
            {
                foreach (PurchaseOrderDetailView purchaseOrderDetailView in orderView.PurchaseOrderDetails)
                {
                    PurchaseOrderDetail? orderDetail = _hogWildContext.PurchaseOrderDetails
                                        .Where(i => i.PurchaseOrderID == orderView.PurchaseOrderID && i.PartID == purchaseOrderDetailView.PartID
                                                        && !i.RemoveFromViewFlag
                                        ).Select(i => i).FirstOrDefault();

                    var outstanding = orderDetail.Quantity - orderDetail.ReceiveOrderDetails.Sum(r => r.QuantityReceived) - purchaseOrderDetailView.Received;
                    if (outstanding == 0)
                    {
                        po.Closed = true;
                    }
                }
            }

            if (orderView.UnorderedPurchaseItemCartView.Count() != 0)
            {
                foreach (UnorderedPurchaseItemCartView unorderedPurchaseItemCartView in orderView.UnorderedPurchaseItemCartView)
                {

                    var unorderedPurchaseItem = new UnorderedPurchaseItemCart();
                    //unorderedPurchaseItem.ReceiveOrder = receiveOrder;
                    unorderedPurchaseItem.Description = unorderedPurchaseItemCartView.Description;
                    unorderedPurchaseItem.VendorPartNumber = unorderedPurchaseItemCartView.VendorPartNumber;
                    unorderedPurchaseItem.Quantity = unorderedPurchaseItemCartView.Quantity;

                    receiveOrder.UnorderedPurchaseItemCarts.Add(unorderedPurchaseItem);//is this right ?
                }

            }

            foreach (PurchaseOrderDetailView purchaseOrderDetailView in orderView.PurchaseOrderDetails)
            {

                var poDetailID = _hogWildContext.PurchaseOrderDetails
                                        .FirstOrDefault(i => i.PurchaseOrderID == orderView.PurchaseOrderID
                                        && i.PartID == purchaseOrderDetailView.PartID
                                        && !i.RemoveFromViewFlag);

                var receiveOrderDetail = new ReceiveOrderDetail
                {
                    PurchaseOrderDetailID = poDetailID.PurchaseOrderDetailID,
                    QuantityReceived = purchaseOrderDetailView.Received
                };

                receiveOrder.ReceiveOrderDetails.Add(receiveOrderDetail);// similarly

                if (purchaseOrderDetailView.Returned > 0)
                {
                    var returnOrderDetail = new ReturnedOrderDetail
                    {
                        //ReceiveOrder = receiveOrder,
                        PurchaseOrderDetailID = poDetailID.PurchaseOrderDetailID,
                        ItemDescription = poDetailID.Part.Description, //itemdescription is part name & what about VendorPartNumber ?
                        Quantity = purchaseOrderDetailView.Returned,
                        Reason = purchaseOrderDetailView.Reason,
                    };

                    receiveOrder.ReturnedOrderDetails.Add(returnOrderDetail);
                }

                var part = _hogWildContext.Parts.FirstOrDefault(p => p.PartID == purchaseOrderDetailView.PartID);
                //partID update
                part.QuantityOnHand = part.QuantityOnHand + purchaseOrderDetailView.Received;
                part.QuantityOnOrder = part.QuantityOnOrder - purchaseOrderDetailView.Received;

                //_hogWildContext.Parts.Update(poDetailID.Part);
            }

            _hogWildContext.ReceiveOrders.Add(receiveOrder);
            try
            {
                //	NOTE: YOU CAN ONLY HAVE ONE SAVE CHANGES IN A METHOD
                _hogWildContext.SaveChanges();

            }
            catch (Exception ex)
            {
                //	clear change to maintain data integrity
                _hogWildContext.ChangeTracker.Clear();
                //	we  do not have to throw an exception, just need to log the erro message
                return result.AddError(new BYSResults.Error("Error Saving Changes", ex.InnerException.Message));
            }
            return GetOrderDetail(orderView.PurchaseOrderID);

        }
    }
}
