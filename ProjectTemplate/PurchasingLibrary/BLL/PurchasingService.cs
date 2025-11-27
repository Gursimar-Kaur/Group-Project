using BYSResults;
using PurchasingSystem.DAL;
using PurchasingSystem.ViewModels;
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
        #endregion
    }
}
