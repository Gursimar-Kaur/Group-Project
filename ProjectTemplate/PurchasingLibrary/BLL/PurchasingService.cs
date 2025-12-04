using BYSResults;
using PurchasingSystem.DAL;
using PurchasingSystem.ViewModels;
using PurchasingSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchasingSystem.BLL
{
    public class PurchasingService
    {
        #region Data Context Setup
        // Purchasing context
        private readonly PurchasingContext _purchasingContext;

        //  constructor for the PurchasingService class.
        internal PurchasingService(PurchasingContext purchasingContext)
        {
            //  Initialize the _purchasingContext field with the provided purchasingContext instance.
            _purchasingContext = purchasingContext;
        }
        #endregion

        #region Methods
        // GetVendors
        public Result<List<VendorDetailsView>> GetVendors()
        {
            var result = new Result<List<VendorDetailsView>>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		for valid data
            //		rule:	RemoveFromViewFlag must be false

            #endregion

            var vendors = _purchasingContext.Vendors
                            .Where(v => !v.RemoveFromViewFlag)
                            .Select(v => new VendorDetailsView
                            {
                                VendorID = v.VendorID,
                                VendorName = v.VendorName,
                                Phone = v.Phone,
                                Address = v.Address,
                                City = v.City,
                                ProvinceID = v.ProvinceID,
                                PostalCode = v.PostalCode,
                                RemoveFromViewFlag = v.RemoveFromViewFlag
                            }).ToList();

            //  If no vendors were found
            if (vendors == null || vendors.Count() == 0)
            {
                return result.AddError(new Error("No Vendors", "No vendors were found"));
            }

            //	return the result
            return result.WithValue(vendors);
        }

        // GetVendorDetails
        public Result<VendorDetailsView> GetVendorDetails(int vendorID)
        {
            var result = new Result<VendorDetailsView>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		for valid data
            //		rule:	vendorID must be valid
            //		rule:	RemoveFromViewFlag must be false

            if (vendorID == 0)
            {
                return result.AddError(new Error("Missing Information",
                    "Please provide a valid vendor id."));
            }
            #endregion

            var detail = _purchasingContext.Vendors
                            .Where(v => v.VendorID == vendorID
                                        && !v.RemoveFromViewFlag)
                            .Select(v => new VendorDetailsView
                            {
                                VendorID = v.VendorID,
                                VendorName = v.VendorName,
                                Phone = v.Phone,
                                Address = v.Address,
                                City = v.City,
                                ProvinceID = v.ProvinceID,
                                PostalCode = v.PostalCode,
                                PurchaseOrderNumber = v.PurchaseOrders
                                                        .Where(po => po.OrderDate == null && !po.RemoveFromViewFlag)
                                                        .Select(po => po.PurchaseOrderNumber) // PO# == 0 if new
                                                        .FirstOrDefault(),
                                RemoveFromViewFlag = v.RemoveFromViewFlag
                            }).FirstOrDefault();

            //  If no vendors were found
            if (detail == null)
            {
                return result.AddError(new Error("No Vendors Details", "No details could be found for the provided vendor"));
            }

            //	return the result
            return result.WithValue(detail);
        }

        // GetPartsInOrder
        public Result<List<POLinesAndPartsView>> GetPartsInOrder(int vendorID)
        {
            var result = new Result<List<POLinesAndPartsView>>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		for valid data
            //		rule:	VendorID must be valid
            //		rule:	RemoveFromViewFlag must be false

            if (vendorID == 0)
            {
                return result.AddError(new Error("Missing Information",
                    "Please provide a valid vendor ID"));
            }
            #endregion

            var parts = new List<POLinesAndPartsView>();

            var activeOrder = _purchasingContext.PurchaseOrderDetails
                                        .Where(pod => pod.PurchaseOrder.VendorID == vendorID
                                                    && pod.PurchaseOrder.OrderDate == null
                                                    && !pod.RemoveFromViewFlag)
                                        .Select(pod => pod)
                                        .FirstOrDefault();

            // Creates parts list if activeOrder exists
            if (activeOrder != null)
            {
                parts = _purchasingContext.PurchaseOrderDetails
                           .Where(pod => pod.PurchaseOrder.VendorID == vendorID
                                       && pod.PurchaseOrderID == activeOrder.PurchaseOrderID
                                       && !pod.RemoveFromViewFlag)
                           .Select(pod => new POLinesAndPartsView
                           {
                               PurchaseOrderDetailID = pod.PurchaseOrderDetailID,
                               PartID = pod.PartID,
                               Description = pod.Part.Description,
                               QuantityOnHand = pod.Part.QuantityOnHand,
                               ReorderLevel = pod.Part.ReorderLevel,
                               QuantityOnOrder = pod.Part.QuantityOnOrder,
                               QuantityToOrder = pod.Quantity,
                               PurchasePrice = pod.PurchasePrice,
                               RemoveFromViewFlag = pod.Part.RemoveFromViewFlag
                           }).ToList();
            }
            // else new parts list is created
            else
            {
                parts = _purchasingContext.Parts
                            .Where(p => p.VendorID == vendorID
                                        && ((p.ReorderLevel - (p.QuantityOnHand + p.QuantityOnOrder)) > 0)
                                        && !p.RemoveFromViewFlag)
                            .Select(p => new POLinesAndPartsView
                            {
                                PartID = p.PartID,
                                Description = p.Description,
                                QuantityOnHand = p.QuantityOnHand,
                                ReorderLevel = p.ReorderLevel,
                                QuantityOnOrder = p.QuantityOnOrder,
                                QuantityToOrder = (p.ReorderLevel - (p.QuantityOnHand + p.QuantityOnOrder)),
                                PurchasePrice = p.PurchasePrice,
                                RemoveFromViewFlag = p.RemoveFromViewFlag
                            }).ToList();
            }

            // vendor doesn't exist or something else went wrong
            if (parts == null)
            {
                return result.AddError(new Error("Issue with generating suggested list."));
            }

            //	return the result
            return result.WithValue(parts);
        }

        // GetAvailableParts
        public Result<List<POLinesAndPartsView>> GetAvailableParts(int vendorID, List<POLinesAndPartsView> partsInOrder)
        {
            var result = new Result<List<POLinesAndPartsView>>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		for valid data
            //		rule:	VendorID must be valid
            //		rule:	Part may not exist in partsInOrder
            //		rule: 	The vendor must have at least one part
            //		rule:	RemoveFromViewFlag must be false

            if (vendorID == 0)
            {
                return result.AddError(new Error("Missing Information",
                    "Please provide a valid vendor ID"));
            }
            #endregion

            // Selects all parts that are from the same vendor and are not a part of the order already
            var orderPartIDs = partsInOrder
                            .Select(p => p.PartID)
                            .ToList();

            var parts = _purchasingContext.Parts
                            .Where(p => p.VendorID == vendorID
                                    && !orderPartIDs.Contains(p.PartID)
                                    && !p.RemoveFromViewFlag)
                            .Select(p => new POLinesAndPartsView
                            {
                                PartID = p.PartID,
                                Description = p.Description,
                                QuantityOnHand = p.QuantityOnHand,
                                ReorderLevel = p.ReorderLevel,
                                QuantityOnOrder = p.QuantityOnOrder,
                                PurchasePrice = p.PurchasePrice,
                                RemoveFromViewFlag = p.RemoveFromViewFlag
                            }).ToList();

            if ((parts == null || parts.Count() == 0) && partsInOrder.Count() == 0)
            {
                return result.AddError(new Error("No Parts Found", "No parts could be found for the provided Vendor."));
            }

            // return the result
            return result.WithValue(parts);
        }

        // GetPart
        public Result<POLinesAndPartsView> GetPart(int partID)
        {
            var result = new Result<POLinesAndPartsView>();

            #region Business Rules
            //	These are processing rules that need to be satisfied
            //		for valid data
            //		rule:	partID must be valid
            //		rule:	RemoveFromViewFlag must be false

            if (partID == 0)
            {
                return result.AddError(new Error("Missing Information",
                    "Please provide a valid part id."));
            }
            #endregion

            var part = _purchasingContext.Parts
                            .Where(p => p.PartID == partID
                                    && !p.RemoveFromViewFlag)
                            .Select(p => new POLinesAndPartsView
                            {
                                PartID = p.PartID,
                                Description = p.Description,
                                QuantityOnHand = p.QuantityOnHand,
                                ReorderLevel = p.ReorderLevel,
                                QuantityOnOrder = p.QuantityOnOrder,
                                PurchasePrice = p.PurchasePrice,
                                RemoveFromViewFlag = p.RemoveFromViewFlag
                            }).FirstOrDefault();

            //  If no vendors were found
            if (part == null)
            {
                return result.AddError(new Error("Part Not Found", "No part could be found for the provided ID"));
            }

            //	return the result
            return result.WithValue(part);
        }

        // GetPO
        public Result<PurchaseOrderView> GetPO(int poID)
        {
            //	Create a Result container that will hold either a
            //	PurchaseOrderView object on success or any accumulated errors on failure
            var result = new Result<PurchaseOrderView>();

            #region Business Rules
            //	These are processing rules that need to be satisfied for valid data
            //		rule:  poID must be provided
            if (poID == 0)
            {
                result.AddError(new Error("Missing Information", "Please provide a purchase order ID"));
            }

            // need to exit because we are missing key data
            if (result.IsFailure)
            {
                return result;
            }
            #endregion

            //	Handles both saved/unplaced and placed purchase orders 
            //	For a saved/unplaced purchase order, order date will be null
            var purchaseOrder = _purchasingContext.PurchaseOrders
                                    .Where(po => po.PurchaseOrderID == poID
                                                && !po.RemoveFromViewFlag)
                                    .Select(po => new PurchaseOrderView
                                    {
                                        PurchaseOrderID = po.PurchaseOrderID,
                                        PurchaseOrderNumber = po.PurchaseOrderNumber,
                                        OrderDate = po.OrderDate,
                                        TaxAmount = po.TaxAmount,
                                        SubTotal = po.SubTotal,
                                        Closed = po.Closed,
                                        Notes = po.Notes,
                                        EmployeeID = po.EmployeeID,
                                        VendorID = po.VendorID,
                                        VendorName = po.Vendor.VendorName,
                                        PartsInOrder = po.PurchaseOrderDetails
                                                            .Select(pod => new POLinesAndPartsView
                                                            {
                                                                PurchaseOrderDetailID = pod.PurchaseOrderDetailID,
                                                                PartID = pod.PartID,
                                                                Description = pod.Part.Description,
                                                                QuantityOnHand = pod.Part.QuantityOnHand,
                                                                ReorderLevel = pod.Part.ReorderLevel,
                                                                QuantityOnOrder = pod.Part.QuantityOnOrder,
                                                                QuantityToOrder = pod.Quantity,
                                                                PurchasePrice = pod.PurchasePrice,
                                                                RemoveFromViewFlag = pod.RemoveFromViewFlag
                                                            }).ToList(),
                                        RemoveFromViewFlag = po.RemoveFromViewFlag,
                                    }).FirstOrDefault();

            //	only happen if the purchase order was mark as remove
            if (purchaseOrder == null || purchaseOrder.PurchaseOrderID == 0)
            {
                //	need to exit because we did not find any purchase orders
                return result.AddError(new Error("No Purchase Order", "No Purchase Orders were found"));
            }
            return result.WithValue(purchaseOrder);
        }

        // AddEditPurchaseOrder
        public Result<PurchaseOrderView> AddEditPO(PurchaseOrderView poView, bool placeOrder)
        { // If placeOrder is true, then set OrderDate, else leave OrderDate as null
          //	Create a result container that will hold either a 
          //		PurchaseOrderView object on success or any accumulated errors on failure
            var result = new Result<PurchaseOrderView>();

            #region Business Rule
            //	These are processing rules that need to be satisfied for valid data

            //	poView rules
            //	rule:	poView cannot be null
            if (poView == null)
            {
                //	need to exit because we have no purchase order object
                return result.AddError(new Error("Missing Purchase Order", "No purchase order was supplied"));
            }

            //	rule:	vendorID must be valid
            if (poView.VendorID == 0)
            {
                return result.AddError(new Error("Missing Information", "Please provide a valid vendor ID"));
            }

            //	rule: there must be at least 1 part in purchase order object
            if (poView.PartsInOrder.Count() < 1)
            {
                //	need to exit because we have no part object
                return result.AddError(new Error("Missing Parts In Order", "No parts were supplied"));
            }

            // poView.PartsInOrder rules
            foreach (var part in poView.PartsInOrder)
            {
                //	rule:	for each part in order, there must be a part ID
                if (part.PartID == 0)
                {
                    //	need to exit because we have no part information to process
                    return result.AddError(new Error("Missing Information", "Missing part ID"));
                }

                //	rule:	for each part in order, price cannot be less than zero
                if (part.PurchasePrice < 0)
                {
                    string partName = part.Description;
                    result.AddError(new Error("Invalid Price", $"Part {partName} has a price less than zero"));
                }

                //	rule:	for each part in order, quantity cannot be less than 1
                if (part.QuantityToOrder < 1)
                {
                    string partName = part.Description;
                    result.AddError(new Error("Invalid Quanity", $"Part {partName} has a quantity less than one"));
                }

                // rule:    parts cannot be duplicated on more than one line.
                List<string?> duplicatedParts = poView.PartsInOrder
                                                .GroupBy(x => new { x.PartID })
                                                .Where(gb => gb.Count() > 1)
                                                .OrderBy(gb => gb.Key.PartID)
                                                .Select(gb => _purchasingContext.Parts
                                                                .Where(p => p.PartID == gb.Key.PartID)
                                                                .Select(p => p.Description)
                                                                .FirstOrDefault()
                                                ).ToList();
                if (duplicatedParts.Count > 0)
                {
                    foreach (var partName in duplicatedParts)
                    {
                        result.AddError(new Error("Duplicate parts in order",
                                $"Part {partName} can only be added to the order once."));
                    }
                }
            }

            //	exit if we have any outstanding errors
            if (result.IsFailure)
            {
                return result;
            }
            #endregion

            //	retrieve the purchase order from the database or create a new record/entity if it does not exist
            PurchaseOrder purchaseOrder = _purchasingContext.PurchaseOrders
                                            .Where(po => po.PurchaseOrderID == poView.PurchaseOrderID
                                                            && !po.RemoveFromViewFlag
                                            )
                                            .Select(po => po).FirstOrDefault();

            //	if the purchase order doesn't exist, initizlize it
            if (purchaseOrder == null)
            {
                purchaseOrder = new PurchaseOrder();
                // Purchase order number set for first time
                purchaseOrder.PurchaseOrderNumber = (_purchasingContext.PurchaseOrders
                                            .Max(po => po.PurchaseOrderNumber) + 1);
            }
            else
            {
                purchaseOrder.PurchaseOrderID = poView.PurchaseOrderID;
            }
            //	update purchase order properties (fields) from the view model
            purchaseOrder.VendorID = poView.VendorID;
            purchaseOrder.Vendor = _purchasingContext.Vendors
                                .Where(v => v.VendorID == poView.VendorID
                                                && !v.RemoveFromViewFlag
                                ).Select(v => v).FirstOrDefault();
            purchaseOrder.EmployeeID = poView.EmployeeID;
            purchaseOrder.Notes = poView.Notes;
            purchaseOrder.Closed = poView.Closed;
            purchaseOrder.RemoveFromViewFlag = poView.RemoveFromViewFlag;
            // 	order date set only if placeOrder is true
            if (placeOrder)
            {
                purchaseOrder.OrderDate = DateTime.Now;
            }
            else
            {
                purchaseOrder.OrderDate = null;
            }

            //	reset the subtotal & GST as this will be updated from the parts in order
            purchaseOrder.SubTotal = 0;
            purchaseOrder.TaxAmount = 0;

            //	process each part in order in the the provided view model
            foreach (POLinesAndPartsView partView in poView.PartsInOrder)
            {
                // record/entiry
                PurchaseOrderDetail purchaseOrderDetail = _purchasingContext.PurchaseOrderDetails
                                            .Where(pod => pod.PurchaseOrderDetailID == partView.PurchaseOrderDetailID
                                                    && !pod.RemoveFromViewFlag)
                                            .Select(pod => pod).FirstOrDefault();

                // if the purchase order detail does not exist, initialize it
                if (purchaseOrderDetail == null)
                {
                    purchaseOrderDetail = new PurchaseOrderDetail();  //  record/entity
                }

                // 	update the purchase order ID from existing or newly created PO above
                purchaseOrderDetail.PurchaseOrderID = purchaseOrder.PurchaseOrderID;
                //	update the purchaseOrderDetail properties/field from the view model
                purchaseOrderDetail.PartID = partView.PartID;
                purchaseOrderDetail.Quantity = partView.QuantityToOrder;
                purchaseOrderDetail.PurchasePrice = partView.PurchasePrice; // can be edited before order is placed
                purchaseOrderDetail.RemoveFromViewFlag = partView.RemoveFromViewFlag;

                //	handle new or existing purchase order detail item
                if (purchaseOrderDetail.PurchaseOrderDetailID == 0)
                {
                    //	add new purchase order detail item to the purchase order entity
                    purchaseOrder.PurchaseOrderDetails.Add(purchaseOrderDetail);
                }
                else
                {
                    //	update the database record with the existing line item
                    _purchasingContext.PurchaseOrderDetails.Update(purchaseOrderDetail);
                }

                //	need to update sub total and tax if the purchase order detail item 
                //	is not set to be removed from view
                if (!purchaseOrderDetail.RemoveFromViewFlag)
                {
                    purchaseOrder.SubTotal = purchaseOrderDetail.PurchasePrice * purchaseOrderDetail.Quantity;
                    purchaseOrder.TaxAmount = purchaseOrder.SubTotal * 0.05m;
                }
            }
            //	if it is a new purchase order, add it to the collection
            if (purchaseOrder.PurchaseOrderID == 0)
            {
                //  add the purchase order to the purchase order table
                _purchasingContext.PurchaseOrders.Add(purchaseOrder);
            }
            else
            {
                //	update the purchase order in the purchase order table
                _purchasingContext.PurchaseOrders.Update(purchaseOrder);
            }

            try
            {
                _purchasingContext.SaveChanges();
            }
            catch (Exception ex)
            {
                //	clear change to maintain data integrity
                _purchasingContext.ChangeTracker.Clear();
                //	we  do not have to throw an exception, just need to log the erro message
                return result.AddError(new Error("Error Saving Changes", ex.InnerException.Message));
            }
            return GetPO(purchaseOrder.PurchaseOrderID);
        }
        #endregion
    }
}
