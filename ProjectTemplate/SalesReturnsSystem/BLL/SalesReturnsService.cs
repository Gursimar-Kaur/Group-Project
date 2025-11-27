using SalesReturnsSystem.DAL;
using SalesReturnsSystem.Entities;
using SalesReturnsSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BYSResults;

namespace SalesReturnsSystem.BLL
{
    public class SalesReturnsService
    {
        #region Data Context Setup

        private readonly eBike2025Context _eBike2025Context;

        internal SalesReturnsService(eBike2025Context context)
        {
            _eBike2025Context = context
                        ?? throw new ArgumentNullException(nameof(context));
        }
        #endregion

        #region Methods
        public Result<List<CustomerSelectView>> GetCustomers(string name, string phoneNumber)
        {
            // result container
            var result = new Result<List<CustomerSelectView>>();

            #region Business Rules
            // at least one field must be filled out
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(phoneNumber))
            {
                return result.AddError(new Error("Missing Information", "Phone number or last name is required."));
            }

            #endregion

            var customers = _eBike2025Context.Customers.Where(c => !c.RemoveFromViewFlag &&
            c.LastName.ToUpper().Contains(name.ToUpper()) && c.ContactPhone.Contains(phoneNumber))
            .Select(c => new CustomerSelectView
            {
                CustomerID = c.CustomerID,
                Name = c.FirstName + " " + c.LastName,
                Address = c.Address,
                ContactPhone = c.ContactPhone
            })
            .ToList();

            // if no customers match criteria, returns error
            if (customers == null || customers.Count() == 0)
            {
                return result.AddError(new Error("No Customers", "No customers were found."));
            }

            // if found, returns result
            return result.WithValue(customers);
        }

        public Result<List<CategorySelectView>> GetCategories()
        {
            var result = new Result<List<CategorySelectView>>();

            var categories = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag)
            .GroupBy(c => new { c.Category.CategoryID, c.Category.Description })
            .Select(c => new CategorySelectView
            {
                CategoryID = c.Key.CategoryID,
                Description = c.Key.Description,
                PartCount = c.Count()
            })
            .ToList();

            // if no categories come up for some reason, throw error
            if (categories == null || categories.Count() == 0)
            {
                return result.AddError(new Error("No Categories", "No categories were found."));
            }

            return result.WithValue(categories);
        }

        public Result<List<PartSelectView>> GetParts(int categoryID, List<int> existingPartIDs)
        {
            var result = new Result<List<PartSelectView>>();

            #region Business Rules

            // categoryID cannot be empty
            if (categoryID == 0)
            {
                return result.AddError(new Error("Missing information", "Category ID must be provided"));
            }

            #endregion

            var parts = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && !existingPartIDs.Contains(p.PartID) && p.CategoryID == categoryID)
                                       .Select(p => new PartSelectView
                                       {
                                           PartID = p.PartID,
                                           CategoryID = p.CategoryID,
                                           Description = p.Description,
                                           SellingPrice = p.SellingPrice,
                                           QuantityOnHand = p.QuantityOnHand,
                                           Refundable = p.Refundable
                                       })
                                       .ToList();

            // if no parts come up for some reason, throw error.
            if (parts == null || parts.Count() == 0)
            {
                return result.AddError(new Error("No Parts", "No parts were found."));
            }

            return result.WithValue(parts);
        }

        public Result<List<PartSelectView>> GetParts(List<int> partsList)
        {
            var result = new Result<List<PartSelectView>>();

            #region Business Rules

            // parts list cannot be empty
            if (partsList.Count() == 0)
            {
                return result.AddError(new Error("Missing information", "Part list is empty"));
            }

            #endregion

            var parts = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && partsList.Contains(p.PartID))
                                       .Select(p => new PartSelectView
                                       {
                                           PartID = p.PartID,
                                           CategoryID = p.CategoryID,
                                           Description = p.Description,
                                           SellingPrice = p.SellingPrice,
                                           QuantityOnHand = p.QuantityOnHand,
                                           Refundable = p.Refundable
                                       })
                                       .ToList();

            // if no parts come up for some reason, throw error.
            if (parts == null || parts.Count() == 0)
            {
                return result.AddError(new Error("No Parts", "No parts were found."));
            }

            return result.WithValue(parts);
        }

        public Result<CouponView> GetCoupon(string couponCode)
        {
            var result = new Result<CouponView>();

            #region Business Rules

            // couponID cannot be empty
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                return result.AddError(new Error("Missing information", "Coupon Code must be provided"));
            }

            #endregion

            var coupon = _eBike2025Context.Coupons.Where(c => !c.RemoveFromViewFlag && string.Equals(c.CouponIDValue, couponCode))
                                        .Select(c => new CouponView
                                        {
                                            CouponID = c.CouponID,
                                            CouponIDValue = c.CouponIDValue,
                                            StartDate = c.StartDate,
                                            EndDate = c.EndDate,
                                            CouponDiscount = c.CouponDiscount,
                                            SalesOrService = c.SalesOrService,
                                        }).FirstOrDefault();

            if (coupon == null)
            {
                return result.AddError(new Error("No Coupon Exists", "Coupon not found"));
            }

            return result.WithValue(coupon);
        }

        // sale detail view or sale view
        public Result<SaleView> AddSale(SaleView newSale)
        {
            var result = new Result<SaleView>();
            #region Business Rules
            // rule: saleview is necessary to complete method
            if (newSale == null)
            {
                //	must exit because there is no sale object
                return result.AddError(new Error("Missing Sale", "No sale was supplied"));
            }

            //	rule: CustomerID must be supplied
            if (newSale.CustomerID == 0)
            {
                result.AddError(new Error("Missing Information", "Please provide a valid customer ID"));
            }

            //	rule: EmployeeID must be supplied
            if (string.IsNullOrWhiteSpace(newSale.EmployeeID))
            {
                result.AddError(new Error("Missing Information", "Please provide a valid employee ID"));
            }

            //	rule: PaymentType must be supplied
            if (string.IsNullOrWhiteSpace(newSale.PaymentType))
            {
                result.AddError(new Error("Missing Information", "Please provide a valid payment type"));
            }

            //	rule: There must be sale details included
            if (newSale.SaleDetails.Count() == 0)
            {
                result.AddError(new Error("Missing Information", "Sale details are required"));
            }

            // rule: foreach saleDetailLine, part ID must be valid
            // rule: foreach saleDetailLine, quantity must be more than 0
            // rule: foreach saleDetailLine, purchase quantity cannot exceed quantity on hand
            foreach (var saleDetailLine in newSale.SaleDetails)
            {
                var partName = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
                             .Select(p => p.Description).FirstOrDefault();
                int partQuantity = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
                  .Select(p => p.QuantityOnHand).FirstOrDefault();

                if (saleDetailLine.PartID == 0)
                {
                    return result.AddError(new Error("Missing Information", "Please provide a valid partID"));
                }
                if (saleDetailLine.Quantity < 1)
                {
                    result.AddError(new Error("Invalid Quantity", $"Part {partName} has a purchase quantity less than one"));
                }
                if (saleDetailLine.Quantity > partQuantity)
                {
                    result.AddError(new Error("Invalid Quantity", $"Purchase quantity of {saleDetailLine.Quantity} exceeds QOH: Part {partName} quantity on hand is {partQuantity}"));
                }

                // rule: no parts can be duplicated on more than one line
                List<string?> duplicatedParts = newSale.SaleDetails.GroupBy(sd => new { sd.PartID })
                                                       .Where(gb => gb.Count() > 1)
                                                       .OrderBy(gb => gb.Key.PartID)
                                                       .Select(gb => _eBike2025Context.Parts
                                                                        .Where(p => p.PartID == gb.Key.PartID)
                                                                     .Select(p => p.Description)
                                                                     .FirstOrDefault())
                                                                     .ToList();

                if (duplicatedParts.Count > 0)
                {
                    foreach (var name in duplicatedParts)
                    {
                        result.AddError(new Error("Duplicate Sale Detail Items",
                                $"Part {name} can only be added to the sale detail lines once."));
                    }
                }
            }

            //	exit if we have any outstanding errors
            if (result.IsFailure)
            {
                return result;
            }
            #endregion

            //	initialize new sale
            var sale = new Sale();

            //	set the current date for the new sale
            sale.SaleDate = DateTime.Now;
            sale.CustomerID = newSale.CustomerID;
            sale.EmployeeID = newSale.EmployeeID;
            sale.CouponID = newSale.CouponID;
            sale.PaymentType = newSale.PaymentType;
            sale.RemoveFromViewFlag = newSale.RemoveFromViewFlag;
            // to be calculated by details
            sale.TaxAmount = 0;
            sale.SubTotal = 0;

            // then, process each sale detail line
            foreach (SaleDetailView saleDetailLineView in newSale.SaleDetails)
            {
                SaleDetail saleDetailLine = new SaleDetail();
                saleDetailLine.PartID = saleDetailLineView.PartID;
                saleDetailLine.Quantity = saleDetailLineView.Quantity;
                // gets the selling price from part
                var sellingPrice = _eBike2025Context.Parts.Where(sd => sd.PartID == saleDetailLine.PartID)
                                                              .Select(sd => sd.SellingPrice)
                                                              .FirstOrDefault();
                saleDetailLine.SellingPrice = sellingPrice;
                saleDetailLine.RemoveFromViewFlag = saleDetailLineView.RemoveFromViewFlag;

                //	add new sale detail line to sale
                sale.SaleDetails.Add(saleDetailLine);

                Part part = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
                                                 .Select(p => p).FirstOrDefault();
                part.QuantityOnHand = (int)(part.QuantityOnHand - saleDetailLine.Quantity);

                if (!saleDetailLine.RemoveFromViewFlag)
                {
                    // if not set to remove from view, updates the price
                    sale.SubTotal += saleDetailLine.SellingPrice * saleDetailLine.Quantity;
                    sale.TaxAmount += saleDetailLine.Quantity * saleDetailLine.SellingPrice * 0.05m;
                }
            }

            _eBike2025Context.Sales.Add(sale);
            // Disable Save Changes until Deliverable 2
            try
            {
                return result.AddError(new Error("Changes Saved Theoretically", "This would be a successful save if SaveChanges() wasn't commented out!"));
                //_eBike2025Context.SaveChanges();
            }
            catch (Exception ex)
            {
                //	clear change to maintain data integrity
                _eBike2025Context.ChangeTracker.Clear();
                return result.AddError(new Error("Error Saving Changes", ex.InnerException.Message));
            }
            return GetSale(sale.SaleID);
        }

        public Result<SaleView> GetSale(int saleID)
        {
            var result = new Result<SaleView>();

            #region Business Rules

            // rule: saleID must be provided
            if (saleID == 0)
            {
                return result.AddError(new Error("Missing Information", "Valid Sale ID must be provided"));
            }

            #endregion

            var sale = _eBike2025Context.Sales.Where(s => !s.RemoveFromViewFlag && s.SaleID == saleID)
                                            .Select(s => new SaleView
                                            {
                                                SaleID = s.SaleID,
                                                SaleDate = s.SaleDate,
                                                CustomerID = s.CustomerID,
                                                CustomerName = s.Customer.FirstName + " " + s.Customer.LastName,
                                                EmployeeID = s.EmployeeID,
                                                TaxAmount = s.TaxAmount,
                                                SubTotal = s.SubTotal,
                                                CouponID = s.CouponID,
                                                CouponName = s.Coupon.CouponIDValue,
                                                CouponDiscount = s.Coupon.CouponDiscount,
                                                PaymentType = s.PaymentType,
                                                RemoveFromViewFlag = s.RemoveFromViewFlag,
                                                SaleDetails = s.SaleDetails.Select(sd => new SaleDetailView
                                                {
                                                    SaleDetailID = sd.SaleDetailID,
                                                    SaleID = sd.SaleID,
                                                    PartID = sd.PartID,
                                                    PartName = sd.Part.Description,
                                                    Quantity = sd.Quantity,
                                                    Refundable = sd.Part.Refundable,
                                                    SellingPrice = sd.SellingPrice,
                                                    RemoveFromViewFlag = sd.RemoveFromViewFlag
                                                })
                                                .ToList()
                                            }).FirstOrDefault();

            if (sale == null)
            {
                //	need to exit because no sale was found
                return result.AddError(new Error("No Sale Exists", "No sale was found"));
            }

            return result.WithValue(sale);
        }

        public Result<SaleRefundView> AddSaleRefund(SaleRefundView saleRefundView)
        {
            var result = new Result<SaleRefundView>();

            #region Business Rules
            // saleRefundView must be provided
            if (saleRefundView == null)
            {
                return result.AddError(new Error("Missing Information", "No sale refund object was provided"));
            }

            // saleID must be valid
            if (saleRefundView.SaleID == 0)
            {
                result.AddError(new Error("Missing Information", "No sale ID was provided"));
            }

            // employeeID must be provided
            if (string.IsNullOrWhiteSpace(saleRefundView.EmployeeID))
            {
                result.AddError(new Error("Missing Information", "No employee ID was provided"));
            }

            // saleRefundDetail must have one line or more
            if (saleRefundView.SaleRefundDetails.Count() == 0)
            {
                result.AddError(new Error("Missing Information", "Sale refund details required"));
            }

            if (saleRefundView.SaleRefundDetails.All(sr => sr.Quantity == 0))
            {
                result.AddError(new Error("Quantity Unchanged", "No part quantities are above zero"));
            }

            foreach (var saleRefundDetailLine in saleRefundView.SaleRefundDetails)
            {
                var partName = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetailLine.PartID)
                                    .Select(p => p.Description).FirstOrDefault();

                // check if part is refundable
                string isRefundable = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetailLine.PartID)
                                                  .Select(p => p.Refundable)
                                                  .FirstOrDefault();
                if (isRefundable == "N")
                {
                    return result.AddError(new Error("Invalid Refund", $"Part {partName} is not refundable"));
                }
                // can only refund the amount originally sold or less
                // get the quantity sold (saleDetail)
                // then compare it to the amount that has been refunded + will be refunded
                // if quantity refunded > original sale, deny transaction/throw error 
                var purchaseQuantity = _eBike2025Context.SaleDetails.Where(sd => !sd.RemoveFromViewFlag &&
                                                                  sd.SaleID == saleRefundView.SaleID && sd.PartID == saleRefundDetailLine.PartID)
                                                                  .Select(sd => sd.Quantity).FirstOrDefault();
                var refundQuantity = _eBike2025Context.SaleRefundDetails.Where(sd => !sd.RemoveFromViewFlag &&
                                                                  sd.SaleRefund.SaleID == saleRefundView.SaleID && sd.PartID == saleRefundDetailLine.PartID)
                                                                  .Select(sd => sd.Quantity).ToList();
                var totalRefundQuantity = 0;
                foreach (var quantity in refundQuantity)
                {
                    totalRefundQuantity += quantity;
                }
                totalRefundQuantity = totalRefundQuantity >= 1 ? totalRefundQuantity : 0;
                totalRefundQuantity += saleRefundDetailLine.Quantity;

                if (totalRefundQuantity > purchaseQuantity)
                {
                    return result.AddError(new Error("Invalid Refund Quantity", $"Cannot refund {partName} with quantity: {saleRefundDetailLine.Quantity}. Including previous returns, it would total {totalRefundQuantity}, which exceeds the original purchase quantity of {purchaseQuantity}"));
                }

                // partID must be valid
                if (saleRefundDetailLine.PartID == 0)
                {
                    result.AddError(new Error("Missing Information", "Please provide a valid partID"));
                }

                // must have a reason for return
                if (string.IsNullOrWhiteSpace(saleRefundDetailLine.Reason))
                {
                    result.AddError(new Error("Missing Information", "A reason for the return must be provided"));
                }
            }

            if (result.IsFailure)
            {
                return result;
            }
            #endregion

            SaleRefund saleRefund = new SaleRefund();
            saleRefund.SaleID = saleRefundView.SaleID;
            saleRefund.SaleRefundDate = DateTime.Now;
            saleRefund.EmployeeID = saleRefundView.EmployeeID;
            saleRefund.RemoveFromViewFlag = false;
            // to be calculated by saleRefundDetails
            saleRefund.TaxAmount = 0;
            saleRefund.SubTotal = 0;

            // adds SaleRefundDetails to new SaleRefund
            foreach (SaleRefundDetailView saleRefundDetailLine in saleRefundView.SaleRefundDetails)
            {
                // maybe change this so it only goes through if the quantity > 0
                SaleRefundDetail saleRefundDetail = new SaleRefundDetail();
                saleRefundDetail.PartID = saleRefundDetailLine.PartID;
                saleRefundDetail.Quantity = saleRefundDetailLine.Quantity;
                // grab the selling price from the original sale
                var sellingPrice = _eBike2025Context.SaleDetails.Where(sd => !sd.RemoveFromViewFlag && sd.SaleID == saleRefund.SaleID)
                                                              .Select(sd => sd.SellingPrice)
                                                              .FirstOrDefault();
                saleRefundDetail.SellingPrice = sellingPrice;
                saleRefundDetail.Reason = saleRefundDetailLine.Reason;
                saleRefundDetail.RemoveFromViewFlag = saleRefundDetailLine.RemoveFromViewFlag;

                saleRefund.SaleRefundDetails.Add(saleRefundDetail);

                if (!saleRefundDetail.RemoveFromViewFlag)
                {
                    saleRefund.SubTotal += saleRefundDetail.Quantity * saleRefundDetail.SellingPrice;
                    saleRefund.TaxAmount += saleRefundDetail.Quantity * saleRefundDetail.SellingPrice * 0.05m;
                }

                Part part = _eBike2025Context.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetail.PartID)
                                                 .Select(p => p).FirstOrDefault();
                part.QuantityOnHand = (int)(part.QuantityOnHand + saleRefundDetail.Quantity);
            }

            _eBike2025Context.Add(saleRefund);

            // Disable Save Changes until Deliverable 2
            try
            {
                return result.AddError(new Error("Changes Saved Theoretically", "This would be a successful save if SaveChanges() wasn't commented out!"));
                //_eBike2025Context.SaveChanges();
            }
            catch (Exception ex)
            {
                // clear change to maintain data integrity
                _eBike2025Context.ChangeTracker.Clear();
                return result.AddError(new Error("Error Saving Changes", ex.InnerException.Message));
            }

            return result;

        }

        public Result<List<SaleRefundView>> GetSaleRefunds(int saleID)
        {
            var result = new Result<List<SaleRefundView>>();

            #region Business Rules

            // rule: saleID must be provided
            if (saleID == 0)
            {
                return result.AddError(new Error("Missing Information", "Valid Sale ID must be provided"));
            }

            #endregion

            var sale = _eBike2025Context.SaleRefunds.Where(s => !s.RemoveFromViewFlag && s.SaleID == saleID)
                                            .Select(s => new SaleRefundView
                                            {
                                                SaleID = s.SaleID,
                                                EmployeeID = s.EmployeeID,
                                                TaxAmount = s.TaxAmount,
                                                SubTotal = s.SubTotal,
                                                RemoveFromViewFlag = s.RemoveFromViewFlag,
                                                SaleRefundDetails = s.SaleRefundDetails.Select(sd => new SaleRefundDetailView
                                                {
                                                    
                                                    PartID = sd.PartID,
                                                    Quantity = sd.Quantity,
                                                    SellingPrice = sd.SellingPrice,
                                                    Reason = sd.Reason,
                                                    RemoveFromViewFlag = sd.RemoveFromViewFlag
                                                })
                                                .ToList()
                                            }).ToList();

            if (sale == null)
            {
                //	need to exit because no sale was found
                return result.AddError(new Error("No Sale Exists", "No sale was found"));
            }

            return result.WithValue(sale);
        }
        #endregion
    }

}
