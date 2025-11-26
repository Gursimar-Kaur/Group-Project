using ServicingSystem.Entities;
using ServicingSystem.ViewModels;
using ServicingSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BYSResults;

namespace ServicingSystem.BLL
{
    public class ServicingService
    {
        #region Setup
        private readonly eBike2025CleanContext _hogWildContext;
        public ServicingService(eBike2025CleanContext context)
        {
            _hogWildContext = context
                        ?? throw new ArgumentNullException(nameof(context));
        }
        #endregion
        public Result<List<CustomerView>> GetCustomers(string lastName)
        {

            var result = new Result<List<CustomerView>>();

            #region Business Rules

            if (string.IsNullOrWhiteSpace(lastName))
            {
                return result.AddError(new Error("Missing Information", "Please provide a valid customer last name"));
            }

            #endregion

            var customers = _hogWildContext.Customers
                            .Where(c => c.LastName.Contains(lastName)
                                && !c.RemoveFromViewFlag)
                            .Select(c => new CustomerView
                            {
                                CustomerID = c.CustomerID,
                                LastName = c.LastName,
                                FirstName = c.FirstName,
                                Address = c.Address,
                                City = c.City,
                                Province = c.Province,
                                PostalCode = c.PostalCode,
                                ContactPhone = c.ContactPhone,
                                Textable = c.Textable,
                                EmailAddress = c.EmailAddress,
                                RemoveFromViewFlag = c.RemoveFromViewFlag
                            }).ToList();

            //	if no customer was found with the customer ID
            if (customers == null || customers.Count() == 0)
            {
                return result.AddError(new Error("No Customers", "No customers were found."));
            }

            return result.WithValue(customers);
        }
        public Result<List<CustomerVehicleView>> GetCustomerVehicles(int customerID)
        {

            var result = new Result<List<CustomerVehicleView>>();

            #region Business Rules

            if (customerID == 0)
            {
                return result.AddError(new Error("Missing Information",
                                    "Please provide a customer id."));
            }

            #endregion

            var vehicles = _hogWildContext.CustomerVehicles
                            .Where(c => c.CustomerID == customerID
                                && !c.RemoveFromViewFlag)
                            .Select(c => new CustomerVehicleView
                            {
                                CustomerVehicleID = c.CustomerVehicleID,
                                CustomerID = c.CustomerID,
                                VehicleIdentification = c.VehicleIdentification,
                                Make = c.Make,
                                Model = c.Model,
                                RemoveFromViewFlag = c.RemoveFromViewFlag
                            }).ToList();

            //	if no customer was found with the customer ID
            if (vehicles == null || vehicles.Count() == 0)
            {
                return result.AddError(new Error("No Vehicles", "No vehicles were found."));
            }

            return result.WithValue(vehicles);
        }
        public Result<CustomerVehicleView> GetVehicle(int vehicleID)
        {
            var result = new Result<CustomerVehicleView>();

            #region Business Rules

            if (vehicleID == 0)
            {
                return result.AddError(new Error("Missing Information", "VehicleID needs to be provided"));
            }

            #endregion

            var vehicle = _hogWildContext.CustomerVehicles
                            .Where(cv => cv.CustomerVehicleID == vehicleID)
                            .Select(cv => new CustomerVehicleView
                            {
                                CustomerID = cv.CustomerID,
                                CustomerVehicleID = cv.CustomerVehicleID,
                                Make = cv.Make,
                                Model = cv.Model,
                                VehicleIdentification = cv.VehicleIdentification,
                                RemoveFromViewFlag = cv.RemoveFromViewFlag
                            })
                            .FirstOrDefault();

            if (vehicle == null)
            {
                return result.AddError(new Error("No Vehicle", $"No vehicle was found with ID: {vehicleID}."));
            }

            return result.WithValue(vehicle);
        }
        public Result<CouponView> GetCoupon(string couponIDValue)
        {
            var result = new Result<CouponView>();

            #region Business Rules

            if (string.IsNullOrEmpty(couponIDValue))
            {
                return result.AddError(new Error("Missing Information", "Coupon needs needs to be provided"));
            }

            #endregion

            var vehicle = _hogWildContext.Coupons
                            .Where(c => c.CouponIDValue == couponIDValue && c.SalesOrService == 2)
                            .Select(c => new CouponView
                            {
                                CouponID = c.CouponID,
                                CouponIDValue = c.CouponIDValue,
                                StartDate = c.StartDate,
                                EndDate = c.EndDate,
                                CouponDiscount = c.CouponDiscount,
                                SalesOrService = c.SalesOrService,
                                RemoveFromViewFlag = c.RemoveFromViewFlag
                            })
                            .FirstOrDefault();

            if (vehicle == null)
            {
                return result.AddError(new Error("No Coupon", $"No coupon was found with ID: {couponIDValue}."));
            }

            return result.WithValue(vehicle);
        }

        public Result<List<StandardJobView>> GetStandardJobs()
        {
            var result = new Result<List<StandardJobView>>();

            var jobs = _hogWildContext
                            .StandardJobs
                            .Where(sj => !sj.RemoveFromViewFlag)
                            .Select(sj => new StandardJobView
                            {
                                StandardJobID = sj.StandardJobID,
                                Description = sj.Description,
                                StandardHours = sj.StandardHours,
                                RemoveFromViewFlag = sj.RemoveFromViewFlag
                            })
                            .ToList();

            if (jobs.Count == 0)
            {
                return result.AddError(new Error("Database Error", "No Jobs found in database"));
            }

            return result.WithValue(jobs);
        }
        public Result<JobView> GetJobByID(int JobID)
        {
            var result = new Result<JobView>();

            #region Business Rules

            if (JobID == 0)
            {
                return result.AddError(new Error("Missing Information", "Vehicle must be provided"));
            }

            #endregion

            var jobs = _hogWildContext.Jobs
                        .Where(j => j.JobID == JobID
                        && !j.RemoveFromViewFlag)
                        .Select(x => new JobView
                        {
                            JobID = x.JobID,
                            CustomerVehicleID = x.CustomerVehicleID,
                            JobDateIn = x.JobDateIn,
                            JobDateStarted = x.JobDateStarted,
                            JobDateDone = x.JobDateDone,
                            JobDateOut = x.JobDateOut,
                            EmployeeID = x.EmployeeID,
                            ShopRate = x.ShopRate,
                            VehicleIdentification = x.VehicleIdentification,
                            CouponID = x.CouponID,
                            RemoveFromViewFlag = x.RemoveFromViewFlag,
                            JobDetails = x.JobDetails
                                            .Where(x => !x.RemoveFromViewFlag)
                                            .Select(x => new JobDetailView
                                            {
                                                JobDetailID = x.JobDetailID,
                                                JobID = x.JobID,
                                                Description = x.Description,
                                                JobHours = x.JobHours,
                                                Comments = x.Comments,
                                                CouponID = x.CouponID,
                                                StatusCode = x.StatusCode,
                                                EmployeeID = x.EmployeeID,
                                                RemoveFromViewFlag = x.RemoveFromViewFlag
                                            })
                                            .ToList()
                        })
                        .FirstOrDefault();


            if (jobs == null)
            {
                return result.AddError(new Error("No Job", $"No jobs were found with ID: {JobID}."));
            }

            return result.WithValue(jobs);
        }
        public Result<JobView> GetJob(string VehicleIdentification)
        {
            var result = new Result<JobView>();

            #region Business Rules

            if (string.IsNullOrEmpty(VehicleIdentification))
            {
                return result.AddError(new Error("Missing Information", "Vehicle must be provided"));
            }

            #endregion

            var job = _hogWildContext.Jobs
                        .Where(j => j.VehicleIdentification == VehicleIdentification
                        && !j.RemoveFromViewFlag)
                        .Select(x => new JobView
                        {
                            JobID = x.JobID,
                            CustomerVehicleID = x.CustomerVehicleID,
                            JobDateIn = x.JobDateIn,
                            JobDateStarted = x.JobDateStarted,
                            JobDateDone = x.JobDateDone,
                            JobDateOut = x.JobDateOut,
                            EmployeeID = x.EmployeeID,
                            ShopRate = x.ShopRate,
                            VehicleIdentification = x.VehicleIdentification,
                            CouponID = x.CouponID,
                            RemoveFromViewFlag = x.RemoveFromViewFlag,
                            JobDetails = x.JobDetails
                                            .Where(x => !x.RemoveFromViewFlag)
                                            .Select(x => new JobDetailView
                                            {
                                                JobDetailID = x.JobDetailID,
                                                JobID = x.JobID,
                                                Description = x.Description,
                                                JobHours = x.JobHours,
                                                Comments = x.Comments,
                                                CouponID = x.CouponID,
                                                StatusCode = x.StatusCode,
                                                EmployeeID = x.EmployeeID,
                                                RemoveFromViewFlag = x.RemoveFromViewFlag
                                            })
                                            .ToList()
                        })
                        .FirstOrDefault();


            if (job == null)
            {
                return result.AddError(new Error("No Job", $"No jobs were found with ID: {VehicleIdentification}."));
            }

            return result.WithValue(job);
        }
        public Result<JobView> AddEditJob(JobView jobView)
        {

            var result = new Result<JobView>();

            #region Business Rules

            if (jobView == null)
            {
                return result.AddError(new Error("Missing Information", "No job was supplied."));
            }
            if (jobView.CustomerVehicleID == null)
            {
                result.AddError(new Error("Missing Information", "Customer is required."));
            }

            if (String.IsNullOrEmpty(jobView.EmployeeID))
            {
                result.AddError(new Error("Missing Information", "Employee is required."));
            }


            if (result.IsFailure)
            {
                return result;
            }

            #endregion

            Job job = _hogWildContext.Jobs
                            .Where(x => x.JobID == jobView.JobID)
                            .Select(x => x)
                            .FirstOrDefault();

            if (job == null)
            {
                job = new Job();
                job.JobDateIn = DateTime.Now;
                job.CustomerVehicleID = jobView.CustomerVehicleID;
                job.EmployeeID = jobView.EmployeeID;
            }

            foreach (JobDetailView jobDetailView in jobView.JobDetails)
            {

                JobDetail jobDetails = _hogWildContext.JobDetails
                                        .Where(x => x.JobDetailID == jobDetailView.JobDetailID
                                        && !x.RemoveFromViewFlag)
                                        .Select(x => x)
                                        .FirstOrDefault();

                if (jobDetails == null)
                {
                    jobDetails = new JobDetail();
                    jobDetails.EmployeeID = jobDetailView.EmployeeID;
                }

                jobDetails.Description = jobDetailView.Description;
                jobDetails.JobHours = jobDetailView.JobHours;
                jobDetails.Comments = jobDetailView.Comments;
                jobDetails.CouponID = jobDetailView.CouponID;
                jobDetails.StatusCode = jobDetailView.StatusCode;
                jobDetails.RemoveFromViewFlag = jobDetailView.RemoveFromViewFlag;

                if (jobDetails.JobDetailID == 0)
                {
                    job.JobDetails.Add(jobDetails);
                }
                else
                {
                    _hogWildContext.JobDetails.Update(jobDetails);
                }

            }

            foreach (JobPartView jobPartView in jobView.JobParts)
            {
                JobPart jobPart = _hogWildContext.JobParts
                                .Where(p => p.JobPartID == jobPartView.JobPartID
                                && !p.RemoveFromViewFlag)
                                .Select(x => x)
                                .FirstOrDefault();

                if (jobPart == null)
                {
                    jobPart = new JobPart();
                    jobPart.PartID = jobPartView.PartID;
                }

                jobPart.Quantity = jobPartView.Quantity;
                jobPart.SellingPrice = jobPartView.SellingPrice;
                jobPart.RemoveFromViewFlag = jobPartView.RemoveFromViewFlag;

                if (jobPart.JobPartID == 0)
                {
                    job.JobParts.Add(jobPart);
                }
                else
                {
                    _hogWildContext.JobParts.Update(jobPart);
                }
            }

            job.JobDateIn = jobView.JobDateIn;
            job.JobDateStarted = jobView.JobDateStarted;
            job.JobDateDone = jobView.JobDateDone;
            job.JobDateOut = jobView.JobDateOut;
            job.ShopRate = 65.50M;
            job.VehicleIdentification = jobView.VehicleIdentification;
            job.CouponID = jobView.CouponID;
            job.RemoveFromViewFlag = jobView.RemoveFromViewFlag;

            if (job.JobID == 0)
            {
                _hogWildContext.Jobs.Add(job);
            }
            else
            {
                _hogWildContext.Jobs.Update(job);
            }

            // SAVE CHANGES HERE

            return GetJobByID(job.JobID);
        }
        public Result<List<PartView>> GetParts()
        {
            var result = new Result<List<PartView>>();

            var parts = _hogWildContext.Parts
                        .Where(p => !p.RemoveFromViewFlag)
                        .Select(x => new PartView
                        {
                            PartID = x.PartID,
                            Description = x.Description,
                            PurchasePrice = x.PurchasePrice,
                            SellingPrice = x.SellingPrice,
                            QuantityOnHand = x.QuantityOnHand,
                            ReorderLevel = x.ReorderLevel,
                            QuantityOnOrder = x.QuantityOnOrder,
                            CategoryID = x.CategoryID,
                            Refundable = x.Refundable,
                            Discontinued = x.Discontinued,
                            VendorID = x.VendorID,
                            RemoveFromViewFlag = x.RemoveFromViewFlag
                        })
                        .ToList();

            if (parts.Count == 0)
            {
                return result.AddError(new Error("Database Error", "No Parts found in database"));
            }

            return result.WithValue(parts);
        }
        public Result<List<CategoryView>> GetPartCategories()
        {
            var result = new Result<List<CategoryView>>();

            var categories = _hogWildContext.Categories
                        .Where(p => !p.RemoveFromViewFlag)
                        .Select(x => new CategoryView
                        {
                            CategoryID = x.CategoryID,
                            Description = x.Description,
                            RemoveFromViewFlag = x.RemoveFromViewFlag
                        })
                        .ToList();

            if (categories.Count == 0)
            {
                return result.AddError(new Error("Database Error", "No Categories found in database"));
            }

            return result.WithValue(categories);
        }
        public Result<List<JobPartView>> GetJobParts()
        {
            var result = new Result<List<JobPartView>>();

            var parts = _hogWildContext.JobParts
                        .Where(p => !p.RemoveFromViewFlag)
                        .Select(x => new JobPartView
                        {
                            JobPartID = x.JobPartID,
                            JobID = x.JobID,
                            PartID = x.PartID,
                            Quantity = x.Quantity,
                            SellingPrice = x.SellingPrice,
                            RemoveFromViewFlag = x.RemoveFromViewFlag
                        })
                        .ToList();

            if (parts.Count == 0)
            {
                return result.AddError(new Error("Database Error", "No Job Parts found in database"));
            }

            return result.WithValue(parts);
        }


    }
}

