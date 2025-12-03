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
        private readonly eBike_2025CleanContext _receivingContext;

        //  constructor for the WorkingVersionsService class.
        internal ReceivingService(eBike_2025CleanContext receivingContext)
        {
            //  Initialize the receivingContext field with the provided HogWildContext instance.
            _receivingContext = receivingContext;
        }

        public Result<List<PurchaseOrderView>> GetPurchaseOrders()
        {
            var result = new Result<List<PurchaseOrderView>>();

            #region Business Logic and Parameter Exceptions
            //	Business Rules
            //		Rule:  Orders that have already been closed or not yet ordered should not be displayed.
            #endregion

            var orders = _receivingContext.PurchaseOrders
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
                return result;
            }
            //	return the result
            return result.WithValue(orders);
        }

        public Result<PurchaseOrderView> GetOrderDetail(int orderID)
        {
            var result = new Result<PurchaseOrderView>();

            #region Business Rules
            //		rule:	orderID must be valid 
            if (orderID == 0)
            {
                return result.AddError(new BYSResults.Error("Missing Information",
                                "Please provide a invoice id."));
            }

            #endregion

            var order = _receivingContext.PurchaseOrders
                                    .Where(o => (o.PurchaseOrderID == orderID
                                                 && !o.RemoveFromViewFlag && !o.Closed))
                                    .Select(o => new PurchaseOrderView
                                    {
                                        PurchaseOrderID = o.PurchaseOrderID,
                                        VendorName = o.Vendor.VendorName,
                                        EmployeeID = o.EmployeeID,
                                        Phone = o.Vendor.Phone,
                                        PurchaseOrderDetails = o.PurchaseOrderDetails
                                        .Select(l => new PurchaseOrderDetailView
                                        {
                                            PartID = l.PartID,
                                            PartDescription = l.Part.Description,
                                            OrderQty = l.Quantity,
                                            Outstanding = l.Quantity - l.ReceiveOrderDetails.Sum(x => x.QuantityReceived),
                                        }).ToList()
                                    }).FirstOrDefault();

            return result.WithValue(order);
        }

        public Result<PurchaseOrderView> AddEditOrder(PurchaseOrderView orderView)
        {
            var result = new Result<PurchaseOrderView>();
            #region Business Rule

            foreach (PurchaseOrderDetailView purchaseOrderDetailView in orderView.PurchaseOrderDetails)
            {
                //		rule:	Any returned item must have a valid reason before submitting.
                if (purchaseOrderDetailView.Returned > 0 && string.IsNullOrEmpty(purchaseOrderDetailView.Reason))
                {
                    return result.AddError(new BYSResults.Error("Invalid Information", "Any returned item must have a valid reason before submitting."));
                }

                PurchaseOrderDetail? orderDetail = _receivingContext.PurchaseOrderDetails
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
            #endregion

            if (result.IsFailure)
            {
                return result;
            }

            var receiveOrder = new ReceiveOrder
            {
                PurchaseOrderID = orderView.PurchaseOrderID,
                ReceiveDate = DateTime.Now,
                EmployeeID = orderView.EmployeeID
            };
            var po = _receivingContext.PurchaseOrders
                                    .FirstOrDefault(i => i.PurchaseOrderID == orderView.PurchaseOrderID
                                    && !i.RemoveFromViewFlag);
            //if there is a note force close the order
            if (!string.IsNullOrEmpty(orderView.Notes))
            {
                po.Closed = true;
                po.Notes = orderView.Notes;
                foreach (PurchaseOrderDetailView purchaseOrderDetailView in orderView.PurchaseOrderDetails)
                {
                    var part = _receivingContext.Parts.FirstOrDefault(p => p.PartID == purchaseOrderDetailView.PartID);
                    PurchaseOrderDetail? orderDetail = _receivingContext.PurchaseOrderDetails
                                        .Where(i => i.PurchaseOrderID == orderView.PurchaseOrderID && i.PartID == purchaseOrderDetailView.PartID
                                                        && !i.RemoveFromViewFlag
                                        ).FirstOrDefault();
                    var outstanding = orderDetail.Quantity - orderDetail.ReceiveOrderDetails.Sum(r => r.QuantityReceived) - purchaseOrderDetailView.Received;
                    part.QuantityOnOrder -= outstanding;
                }
            }
            else
            {
                //if all qty are received close the order or forceClosed
                po.Closed = orderView.PurchaseOrderDetails.All(purchaseOrderDetailView =>
                {
                    PurchaseOrderDetail? orderDetail = _receivingContext.PurchaseOrderDetails
                                        .Where(i => i.PurchaseOrderID == orderView.PurchaseOrderID && i.PartID == purchaseOrderDetailView.PartID
                                                        && !i.RemoveFromViewFlag
                                        ).FirstOrDefault();

                    var outstanding = orderDetail.Quantity - orderDetail.ReceiveOrderDetails.Sum(r => r.QuantityReceived) - purchaseOrderDetailView.Received;
                    return outstanding == 0;
                });
            }

            //if there are UnorderedPurchaseItemCartView then save it to the receive order
            if (orderView.UnorderedPurchaseItemCartView.Count() != 0)
            {
                foreach (UnorderedPurchaseItemCartView unorderedPurchaseItemCartView in orderView.UnorderedPurchaseItemCartView)
                {

                    var unorderedPurchaseItem = new UnorderedPurchaseItemCart();
                    unorderedPurchaseItem.Description = unorderedPurchaseItemCartView.Description;
                    unorderedPurchaseItem.VendorPartNumber = unorderedPurchaseItemCartView.VendorPartNumber;
                    unorderedPurchaseItem.Quantity = unorderedPurchaseItemCartView.Quantity;

                    receiveOrder.UnorderedPurchaseItemCarts.Add(unorderedPurchaseItem);
                }

            }

            var modifiedDetails = orderView.PurchaseOrderDetails
                               .Where(d => d.Received > 0 || d.Returned > 0)
                               .ToList();

            //only add modified purchaseOrderDetailView to the received order
            foreach (PurchaseOrderDetailView purchaseOrderDetailView in modifiedDetails)
            {

                var poDetailID = _receivingContext.PurchaseOrderDetails
                                        .FirstOrDefault(i => i.PurchaseOrderID == orderView.PurchaseOrderID
                                        && i.PartID == purchaseOrderDetailView.PartID
                                        && !i.RemoveFromViewFlag);
                var part = _receivingContext.Parts.FirstOrDefault(p => p.PartID == purchaseOrderDetailView.PartID);
                var receiveOrderDetail = new ReceiveOrderDetail
                {
                    PurchaseOrderDetailID = poDetailID.PurchaseOrderDetailID,
                    QuantityReceived = purchaseOrderDetailView.Received
                };

                receiveOrder.ReceiveOrderDetails.Add(receiveOrderDetail);

                if (purchaseOrderDetailView.Returned > 0)
                {
                    var returnOrderDetail = new ReturnedOrderDetail
                    {
                        PurchaseOrderDetailID = poDetailID.PurchaseOrderDetailID,
                        ItemDescription = part.Description, 
                        Quantity = purchaseOrderDetailView.Returned,
                        Reason = purchaseOrderDetailView.Reason,
                    };

                    receiveOrder.ReturnedOrderDetails.Add(returnOrderDetail);
                }


                //partID update
                part.QuantityOnHand = part.QuantityOnHand + purchaseOrderDetailView.Received;
                part.QuantityOnOrder = part.QuantityOnOrder - purchaseOrderDetailView.Received;

            }
            //save to the d
            _receivingContext.ReceiveOrders.Add(receiveOrder);
            try
            {
                _receivingContext.SaveChanges();

            }
            catch (Exception ex)
            {
                //	clear change to maintain data integrity
                _receivingContext.ChangeTracker.Clear();
                //	we  do not have to throw an exception, just need to log the erro message
                return result.AddError(new BYSResults.Error("Error Saving Changes", ex.InnerException.Message));
            }
            return GetOrderDetail(orderView.PurchaseOrderID);

        }
    }
}
