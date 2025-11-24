<Query Kind="Program">
  <Connection>
    <ID>99959a73-08cb-4cbf-abb9-36422bf9e8b2</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Driver Assembly="(internal)" PublicKeyToken="no-strong-name">LINQPad.Drivers.EFCore.DynamicDriver</Driver>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <Server>GABESLAPTOP\SQLEXPRESS</Server>
    <Database>eBike_2025-Clean</Database>
    <DisplayName>eBike_2025-Clean</DisplayName>
    <DriverData>
      <EncryptSqlTraffic>True</EncryptSqlTraffic>
      <PreserveNumeric1>True</PreserveNumeric1>
      <EFProvider>Microsoft.EntityFrameworkCore.SqlServer</EFProvider>
    </DriverData>
  </Connection>
  <NuGetReference>BYSResults</NuGetReference>
</Query>

// 	Lightweight result types for explicit success/failure 
//	 handling in .NET applications.
using BYSResults;

// —————— PART 1: Main → UI ——————
//	Driver is responsible for orchestrating the flow by calling 
//	various methods and classes that contain the actual business logic 
//	or data processing operations.
void Main()
{
	#region Setup
	CodeBehind codeBehind = new CodeBehind(this); // “this” = LINQPad TypedDataContext
	#endregion

	#region Test Toggles
	bool verbose = true;

	bool runCustomerTests = true;
	bool runCustomerVehicleTests = true;
	bool runVehicleTests = true;
	bool runStandardJobTests = true;
	bool runGetJobTests = true;
	bool runAddEditJobTests = true;
	#endregion

	// DO NOT CHANGE TESTS ONCE YOU'RE HAPPY WITH THEM
	// Use the error messages from your Library so the tests match.

	#region GetCustomers Tests
	if (runCustomerTests)
	{
		Console.WriteLine("*********************************************");
		Console.WriteLine("***********   Customer Tests (3+)  **********");
		Console.WriteLine("*********************************************");

		// 1) Missing last name -> validation error
		codeBehind.GetCustomers("");
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "Missing Information: Please provide a valid customer last name")
		{
			Util.WithStyle("Pass - Empty last name not accepted", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing error for empty last name", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 2) Random last name that won't match -> "No Customers"
		string randomLastName = Guid.NewGuid().ToString();
		codeBehind.GetCustomers(randomLastName);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "No Customers: No customers were found.")
		{
			Util.WithStyle("Pass - Random last name correctly returned no customers", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing error for random last name", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 3) Valid last name from the database -> at least one matching customer
		var anyCustomer = this.Customers.FirstOrDefault(c => !c.RemoveFromViewFlag);
		if (anyCustomer == null)
		{
			Util.WithStyle("WARN - No customers exist in DB to run positive GetCustomers test", "color:orange; font-weight: bold").Dump();
		}
		else
		{
			codeBehind.GetCustomers(anyCustomer.LastName);

			if (codeBehind.ErrorDetails.Count == 0 &&
				codeBehind.Customers.Count > 0 &&
				codeBehind.Customers.Any(c => c.CustomerID == anyCustomer.CustomerID))
			{
				Util.WithStyle("Pass - Valid last name returns expected customer(s)", "color:green").Dump();
			}
			else
			{
				string errorMsg = "";
				if (codeBehind.ErrorDetails.Count > 0)
					errorMsg = "Fail - Unexpected error when searching by valid last name";
				else if (codeBehind.Customers.Count == 0)
					errorMsg = "Fail - No customers returned for valid last name";
				else if (!codeBehind.Customers.Any(c => c.CustomerID == anyCustomer.CustomerID))
					errorMsg = "Fail - Returned customers do not include expected customer from DB";

				Util.WithStyle(errorMsg, "color:red; font-weight: bold").Dump();
			}

			if (verbose)
				codeBehind.Customers.Dump();
		}
	}
	#endregion

	#region GetCustomerVehicles Tests
	if (runCustomerVehicleTests)
	{
		Console.WriteLine("*************************************************");
		Console.WriteLine("********  Customer Vehicles Tests (3+)  *********");
		Console.WriteLine("*************************************************");

		// 1) customerID == 0 -> validation error
		codeBehind.GetCustomerVehicles(0);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "Missing Information: Please provide a customer id.")
		{
			Util.WithStyle("Pass - CustomerID '0' not accepted", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect error or no error when CustomerID '0' given", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 2) Non-existent customerID -> "No Vehicles"
		int fakeCustomerId = (this.CustomerVehicles.Any() ? this.CustomerVehicles.Max(cv => cv.CustomerID) + 9999 : 9999);
		codeBehind.GetCustomerVehicles(fakeCustomerId);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "No Vehicles: No vehicles were found.")
		{
			Util.WithStyle("Pass - Non-existent customerID correctly returns no vehicles", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing error for non-existent customerID", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 3) Valid customer with vehicles -> verify mapping
		var anyCustomerVehicle = this.CustomerVehicles.FirstOrDefault(cv => !cv.RemoveFromViewFlag);
		if (anyCustomerVehicle == null)
		{
			Util.WithStyle("WARN - No customer vehicles exist in DB to run positive GetCustomerVehicles test", "color:orange; font-weight: bold").Dump();
		}
		else
		{
			codeBehind.GetCustomerVehicles(anyCustomerVehicle.CustomerID);

			if (codeBehind.ErrorDetails.Count == 0 &&
				codeBehind.CustomerVehicles.Count > 0 &&
				codeBehind.CustomerVehicles.All(v => v.CustomerID == anyCustomerVehicle.CustomerID))
			{
				Util.WithStyle("Pass - Valid customerID returns only vehicles for that customer", "color:green").Dump();
			}
			else
			{
				string errorMsg = "";
				if (codeBehind.ErrorDetails.Count > 0)
					errorMsg = "Fail - Unexpected error when searching by valid customerID";
				else if (codeBehind.CustomerVehicles.Count == 0)
					errorMsg = "Fail - No vehicles returned for valid customerID";
				else if (codeBehind.CustomerVehicles.Any(v => v.CustomerID != anyCustomerVehicle.CustomerID))
					errorMsg = "Fail - Vehicles returned for multiple customers instead of just one";

				Util.WithStyle(errorMsg, "color:red; font-weight: bold").Dump();
			}

			if (verbose)
				codeBehind.CustomerVehicles.Dump();
		}
	}
	#endregion

	#region GetVehicle Tests
	if (runVehicleTests)
	{
		Console.WriteLine("*********************************************");
		Console.WriteLine("*************  Vehicle Tests (3)  ***********");
		Console.WriteLine("*********************************************");

		// 1) vehicleID == 0 -> validation error
		codeBehind.GetVehicle(0);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "Missing Information: VehicleID needs to be provided")
		{
			Util.WithStyle("Pass - VehicleID '0' not accepted", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect error or no error when VehicleID '0' given", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 2) Non-existent vehicleID -> "No Vehicle"
		int fakeVehicleId = (this.CustomerVehicles.Any() ? this.CustomerVehicles.Max(cv => cv.CustomerVehicleID) + 9999 : 9999);
		codeBehind.GetVehicle(fakeVehicleId);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == $"No Vehicle: No vehicle was found with ID: {fakeVehicleId}.")
		{
			Util.WithStyle("Pass - Non-existent vehicleID correctly returns no vehicle", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing error for non-existent vehicleID", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// 3) Valid vehicleID -> verify mapping to view model
		var existingVehicle = this.CustomerVehicles.FirstOrDefault(cv => !cv.RemoveFromViewFlag);
		if (existingVehicle == null)
		{
			Util.WithStyle("WARN - No vehicles exist in DB to run positive GetVehicle test", "color:orange; font-weight: bold").Dump();
		}
		else
		{
			codeBehind.GetVehicle(existingVehicle.CustomerVehicleID);

			if (codeBehind.ErrorDetails.Count == 0 &&
				codeBehind.CustomerVehicle.CustomerVehicleID == existingVehicle.CustomerVehicleID &&
				codeBehind.CustomerVehicle.CustomerID == existingVehicle.CustomerID &&
				codeBehind.CustomerVehicle.Make == existingVehicle.Make &&
				codeBehind.CustomerVehicle.Model == existingVehicle.Model &&
				codeBehind.CustomerVehicle.VehicleIdentification == existingVehicle.VehicleIdentification)
			{
				Util.WithStyle("Pass - Vehicle returned with expected values", "color:green").Dump();
			}
			else
			{
				string errorMsg = "";
				if (codeBehind.ErrorDetails.Count > 0)
					errorMsg = "Fail - Unexpected error when retrieving valid vehicle ID";
				else if (codeBehind.CustomerVehicle.CustomerVehicleID != existingVehicle.CustomerVehicleID)
					errorMsg = "Fail - VehicleID mismatch between DB and view model";
				else if (codeBehind.CustomerVehicle.CustomerID != existingVehicle.CustomerID)
					errorMsg = "Fail - CustomerID mismatch between DB and view model";
				else if (codeBehind.CustomerVehicle.Make != existingVehicle.Make ||
						 codeBehind.CustomerVehicle.Model != existingVehicle.Model)
					errorMsg = "Fail - Make/Model mismatch between DB and view model";
				else if (codeBehind.CustomerVehicle.VehicleIdentification != existingVehicle.VehicleIdentification)
					errorMsg = "Fail - VIN mismatch between DB and view model";

				Util.WithStyle(errorMsg, "color:red; font-weight: bold").Dump();
			}

			if (verbose)
				codeBehind.CustomerVehicle.Dump();
		}
	}
	#endregion

	#region GetStandardJobs Tests
	if (runStandardJobTests)
	{
		Console.WriteLine("************************************************");
		Console.WriteLine("************  Standard Job Tests (2)  *********");
		Console.WriteLine("************************************************");

		codeBehind.GetStandardJobs();

		// 1) No errors & at least one job
		if (codeBehind.ErrorDetails.Count == 0 &&
			codeBehind.StandardJobs.Count > 0)
		{
			Util.WithStyle("Pass - Standard jobs returned successfully", "color:green").Dump();
		}
		else if (codeBehind.ErrorDetails.Count > 0)
		{
			Util.WithStyle("Fail - Errors returned when fetching standard jobs", "color:red; font-weight: bold").Dump();
			if (verbose)
				codeBehind.ErrorDetails.Dump();
		}
		else
		{
			Util.WithStyle("Fail - No standard jobs returned and no errors raised", "color:red; font-weight: bold").Dump();
		}

		// 2) All jobs should be active (RemoveFromViewFlag == false)
		if (codeBehind.StandardJobs.Any() &&
			codeBehind.StandardJobs.All(sj => sj.RemoveFromViewFlag == false))
		{
			Util.WithStyle("Pass - All standard jobs have RemoveFromViewFlag = false", "color:green").Dump();
		}
		else if (codeBehind.StandardJobs.Any())
		{
			Util.WithStyle("Fail - Some standard jobs have RemoveFromViewFlag = true", "color:red; font-weight: bold").Dump();
		}

		if (verbose)
			codeBehind.StandardJobs.Dump();
	}
	#endregion

	#region GetJob Tests
	if (runGetJobTests)
	{
		Console.WriteLine("**********************************************");
		Console.WriteLine("*************   Get Job Tests (3)  ***********");
		Console.WriteLine("**********************************************");

		// 1) JobID == 0 -> validation error
		codeBehind.GetJob(0);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "Missing Information: JobID must be provided")
		{
			Util.WithStyle("Pass - JobID '0' not accepted", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect error or no error when JobID '0' given", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// Grab any job from DB to derive a fake and a real ID
		var anyDbJob = this.Jobs.OrderBy(j => j.JobID).FirstOrDefault();
		if (anyDbJob == null)
		{
			Util.WithStyle("WARN - No jobs exist in DB to run GetJob tests", "color:orange; font-weight: bold").Dump();
		}
		else
		{
			// 2) Non-existent JobID -> "No Job"
			int fakeJobId = this.Jobs.Max(j => j.JobID) + 9999;
			codeBehind.GetJob(fakeJobId);

			if (codeBehind.ErrorDetails.Count > 0 &&
				codeBehind.ErrorDetails[0] == $"No Job: No job was found with ID: {fakeJobId}.")
			{
				Util.WithStyle("Pass - Non-existent JobID correctly returns 'No Job' error", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - Incorrect or missing error for non-existent JobID", "color:red; font-weight: bold").Dump();
			}
			if (verbose)
				codeBehind.ErrorDetails.Dump();

			// 3) Valid JobID -> check mapping and JobDetails count
			var validDbJob = this.Jobs.FirstOrDefault(j => !j.RemoveFromViewFlag);
			if (validDbJob == null)
			{
				Util.WithStyle("WARN - No active jobs exist in DB to run positive GetJob test", "color:orange; font-weight: bold").Dump();
			}
			else
			{
				codeBehind.GetJob(validDbJob.JobID);

				int expectedDetailCount = this.JobDetails
					.Where(jd => jd.JobID == validDbJob.JobID && !jd.RemoveFromViewFlag)
					.Count();

				if (codeBehind.ErrorDetails.Count == 0 &&
					codeBehind.Job.JobID == validDbJob.JobID &&
					codeBehind.Job.CustomerVehicleID == validDbJob.CustomerVehicleID &&
					codeBehind.Job.VehicleIdentification == validDbJob.VehicleIdentification &&
					codeBehind.Job.RemoveFromViewFlag == validDbJob.RemoveFromViewFlag &&
					codeBehind.Job.JobDetails.Count == expectedDetailCount)
				{
					Util.WithStyle("Pass - GetJob returned correct Job header and detail count", "color:green").Dump();
				}
				else
				{
					string errorMsg = "";
					if (codeBehind.ErrorDetails.Count > 0)
						errorMsg = "Fail - Unexpected error when retrieving valid JobID";
					else if (codeBehind.Job.JobID != validDbJob.JobID)
						errorMsg = "Fail - JobID mismatch between DB and JobView";
					else if (codeBehind.Job.CustomerVehicleID != validDbJob.CustomerVehicleID)
						errorMsg = "Fail - CustomerVehicleID mismatch between DB and JobView";
					else if (codeBehind.Job.VehicleIdentification != validDbJob.VehicleIdentification)
						errorMsg = "Fail - VehicleIdentification mismatch between DB and JobView";
					else if (codeBehind.Job.RemoveFromViewFlag != validDbJob.RemoveFromViewFlag)
						errorMsg = "Fail - RemoveFromViewFlag mismatch between DB and JobView";
					else if (codeBehind.Job.JobDetails.Count != expectedDetailCount)
						errorMsg = $"Fail - Expected {expectedDetailCount} JobDetails but got {codeBehind.Job.JobDetails.Count}";

					Util.WithStyle(errorMsg, "color:red; font-weight: bold").Dump();
				}

				if (verbose)
					codeBehind.Job.Dump();
			}
		}
	}
	#endregion

	#region AddEditJob Tests
	if (runAddEditJobTests)
	{
		Console.WriteLine("*************************************************");
		Console.WriteLine("************  Add/Edit Job Tests (Parts) ********");
		Console.WriteLine("*************************************************");

		JobView resultJob;

		// 1) JobView is null
		resultJob = codeBehind.AddEditJob(null);
		if (codeBehind.ErrorDetails.Count > 0 &&
			codeBehind.ErrorDetails[0] == "Missing Information: No job was supplied.")
		{
			Util.WithStyle("Pass - Correct error when JobView is null", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing error when JobView is null", "color:red; font-weight: bold").Dump();
			if (verbose)
				codeBehind.ErrorDetails.Dump();
		}

		// 2) Missing CustomerVehicleID, EmployeeID, and JobDetails
		JobView jobView = new JobView(); // defaults: CustomerVehicleID = null, EmployeeID = null, JobDetails empty
		resultJob = codeBehind.AddEditJob(jobView);

		bool hasCustomerError = codeBehind.ErrorDetails.Contains("Missing Information: Customer is required.");
		bool hasEmployeeError = codeBehind.ErrorDetails.Contains("Missing Information: Employee is required.");

		if (hasCustomerError && hasEmployeeError)
		{
			Util.WithStyle("Pass - Correct errors for missing Customer, and Employee", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Incorrect or missing errors for missing fields in JobView", "color:red; font-weight: bold").Dump();
			if (verbose)
				codeBehind.ErrorDetails.Dump();
		}

		// 3) Happy path: new job with one detail AND one part
		var anyVehicle = this.CustomerVehicles.FirstOrDefault(cv => !cv.RemoveFromViewFlag);
		var anyExistingJob = this.Jobs.FirstOrDefault(j => !j.RemoveFromViewFlag);
		var anyPart = this.Parts.FirstOrDefault(p => !p.RemoveFromViewFlag);

		if (anyVehicle == null || anyExistingJob == null || anyPart == null)
		{
			Util.WithStyle("WARN - Cannot run AddEditJob happy path test (need at least one Vehicle, Job, and Part in DB)", "color:orange; font-weight: bold").Dump();
		}
		else
		{
			jobView = new JobView
			{
				JobID = 0, // new job
				CustomerVehicleID = anyVehicle.CustomerVehicleID,
				JobDateIn = DateTime.Now,
				EmployeeID = anyExistingJob.EmployeeID,
				VehicleIdentification = anyVehicle.VehicleIdentification,
				CouponID = null,
				RemoveFromViewFlag = false,
				JobDetails = new List<JobDetailView>
			{
				new JobDetailView
				{
					JobDetailID = 0,
					JobID = 0,
					Description = "Test service",
					JobHours = 1.5m,
					Comments = "Unit test job detail",
					CouponID = null,
					StatusCode = "N",
					EmployeeID = anyExistingJob.EmployeeID,
					RemoveFromViewFlag = false
				}
			},
				JobParts = new List<JobPartView>
			{
				new JobPartView
				{
					JobPartID = 0,
					JobID = 0,
					PartID = anyPart.PartID,
					Quantity = 2,
					SellingPrice = anyPart.SellingPrice,
					RemoveFromViewFlag = false
				}
			}
			};

			resultJob = codeBehind.AddEditJob(jobView);

			// We don't assume SaveChanges or a non-zero JobID yet.
			// We just assert that the returned JobView mirrors what we sent in.
			bool headerOk =
				codeBehind.ErrorDetails.Count == 0 &&
				resultJob != null &&
				resultJob.CustomerVehicleID == jobView.CustomerVehicleID &&
				resultJob.EmployeeID == jobView.EmployeeID &&
				resultJob.VehicleIdentification == jobView.VehicleIdentification;

			bool detailOk =
				resultJob != null &&
				resultJob.JobDetails.Count == 1 &&
				resultJob.JobDetails[0].Description == "Test service" &&
				resultJob.JobDetails[0].JobHours == 1.5m;

			bool partsOk =
				resultJob != null &&
				resultJob.JobParts.Count == 1 &&
				resultJob.JobParts[0].PartID == anyPart.PartID &&
				resultJob.JobParts[0].Quantity == 2 &&
				resultJob.JobParts[0].SellingPrice == anyPart.SellingPrice &&
				resultJob.JobParts[0].RemoveFromViewFlag == false;

			if (headerOk && detailOk && partsOk)
			{
				Util.WithStyle("Pass - New job returned with correct header, detail, and part", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - New job not returned correctly in AddEditJob (header/detail/part mismatch)", "color:red; font-weight: bold").Dump();
				if (verbose)
				{
					codeBehind.ErrorDetails.Dump();
					resultJob?.Dump();
				}
			}

			// 4) Edit path: modify part on returned JobView and ensure AddEditJob returns the updated data
			if (resultJob != null)
			{
				// Simulate user editing the job in the UI:
				// - change quantity
				// - mark part as removed from view
				resultJob.JobParts[0].Quantity = 5;
				resultJob.JobParts[0].RemoveFromViewFlag = true;

				var editedJob = codeBehind.AddEditJob(resultJob);

				bool editPartsOk =
					codeBehind.ErrorDetails.Count == 0 &&
					editedJob != null &&
					editedJob.JobParts.Count == 1 &&
					editedJob.JobParts[0].PartID == anyPart.PartID &&
					editedJob.JobParts[0].Quantity == 5 &&
					editedJob.JobParts[0].SellingPrice == anyPart.SellingPrice &&
					editedJob.JobParts[0].RemoveFromViewFlag == true;

				if (editPartsOk)
				{
					Util.WithStyle("Pass - Existing job correctly returns updated part information on edit (no SaveChanges)", "color:green").Dump();
				}
				else
				{
					Util.WithStyle("Fail - Existing job not returned with updated part information in AddEditJob", "color:red; font-weight: bold").Dump();
					if (verbose)
					{
						codeBehind.ErrorDetails.Dump();
						editedJob?.Dump();
					}
				}
			}
		}
	}
	#endregion

}


// ———— PART 2: Code Behind → Code Behind Method ————
// This region contains methods used to test the functionality
// of the application's business logic and ensure correctness.
// NOTE: This class functions as the code-behind for your Blazor pages
#region Code Behind Methods
public class CodeBehind(TypedDataContext context)
{
	#region Supporting Members (Do not modify)
	// exposes the collected error details
	public List<string> ErrorDetails => errorDetails;

	// Mock injection of the service into our code-behind.
	// You will need to refactor this for proper dependency injection.
	// NOTE: The TypedDataContext must be passed in.
	private readonly Library YourService = new Library(context);
	#endregion

	#region Fields from Blazor Page Code-Behind
	// feedback message to display to the user.
	private string feedbackMessage = string.Empty;
	// collected error details.
	private List<string> errorDetails = new();
	// general error message.
	private string errorMessage = string.Empty;
	#endregion

	#region Fields to hold resulting data

	public List<CustomerView> Customers = [];
	public CustomerVehicleView CustomerVehicle = new();
	public List<CustomerVehicleView> CustomerVehicles = new();
	public List<StandardJobView> StandardJobs = new();
	public JobView Job = new();

	#endregion

	public void GetCustomers(string lastName)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetCustomers(lastName);
			if (result.IsSuccess)
				Customers = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}

	}

	public void GetCustomerVehicles(int customerID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetCustomerVehicles(customerID);

			if (result.IsSuccess)
				CustomerVehicles = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetVehicle(int vehicleID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetVehicle(vehicleID);

			if (result.IsSuccess)
				CustomerVehicle = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetStandardJobs()
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetStandardJobs();

			if (result.IsSuccess)
				StandardJobs = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetJob(int jobID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetJob(jobID);

			if (result.IsSuccess)
				Job = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public JobView AddEditJob(JobView jobView)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = String.Empty;

		try
		{
			var result = YourService.AddEditJob(jobView);
			if (result.IsSuccess)
				return result.Value;
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
				return null;
			}

		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			return null;
		}
	}


}
#endregion

// ———— PART 3: Database Interaction Method → Service Library Method ————
//	This region contains support methods for testing
#region Methods
public class Library
{
	#region Data Context Setup
	// The LINQPad auto-generated TypedDataContext instance used to query and manipulate data.
	private readonly TypedDataContext _hogWildContext;

	// The TypedDataContext provided by LINQPad for database access.
	// Store the injected context for use in library methods
	// NOTE:  This constructor is simular to the constuctor in your service
	public Library(TypedDataContext context)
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

	public Result<JobView> GetJob(int jobID)
	{
		var result = new Result<JobView>();

		#region Business Rules

		if (jobID == 0)
		{
			return result.AddError(new Error("Missing Information", "JobID must be provided"));
		}

		#endregion

		var job = _hogWildContext.Jobs
					.Where(j => j.JobID == jobID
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
			return result.AddError(new Error("No Job", $"No job was found with ID: {jobID}."));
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
		
		return GetJob(job.JobID);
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
}
#endregion

// ———— PART 4: View Models → Service Library View Model ————
//	This region includes the view models used to 
//	represent and structure data for the UI.
#region View Models

public class CustomerView
{
	public int CustomerID { get; set; }
	public string LastName { get; set; }
	public string FirstName { get; set; }
	public string Address { get; set; }
	public string City { get; set; }
	public string Province { get; set; }
	public string PostalCode { get; set; }
	public string ContactPhone { get; set; }
	public bool Textable { get; set; }
	public string EmailAddress { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class CustomerVehicleView
{
	public int CustomerVehicleID { get; set; }
	public int CustomerID { get; set; }
	public string VehicleIdentification { get; set; }
	public string Make { get; set; }
	public string Model { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class JobView
{
	public int JobID { get; set; }
	public int? CustomerVehicleID { get; set; }
	public DateTime JobDateIn { get; set; }
	public DateTime? JobDateStarted { get; set; }
	public DateTime? JobDateOut { get; set; }
	public DateTime? JobDateDone { get; set; }
	public string EmployeeID { get; set; }
	public decimal ShopRate { get; set; }
	public string VehicleIdentification { get; set; }
	public int? CouponID { get; set; }
	public List<JobDetailView> JobDetails { get; set; } = new List<JobDetailView>();
	public List<JobPartView> JobParts { get; set; } = new List<JobPartView>();
	public bool RemoveFromViewFlag { get; set; }
}

public class JobDetailView
{
	public int JobDetailID { get; set; }
	public int JobID { get; set; }
	public string Description { get; set; }
	public decimal JobHours { get; set; }
	public string Comments { get; set; }
	public int? CouponID { get; set; }
	public string StatusCode { get; set; }
	public string EmployeeID { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class StandardJobView
{
	public int StandardJobID { get; set; }
	public string Description { get; set; }
	public decimal StandardHours { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class CouponView
{
	public int CouponID { get; set; }
	public string CouponIDValue { get; set; }
	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }
	public int CouponDiscount { get; set; }
	public int SalesOrService { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class JobPartView
{
	public int JobPartID { get; set; }
	public int JobID { get; set; }
	public int PartID { get; set; }
	public int Quantity { get; set; }
	public decimal SellingPrice { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class PartView
{
	public int PartID { get; set; }
	public string Description { get; set; }
	public decimal PurchasePrice { get; set; }
	public decimal SellingPrice { get; set; }
	public int QuantityOnHand { get; set; }
	public int ReorderLevel { get; set; }
	public int QuantityOnOrder { get; set; }
	public int CategoryID { get; set; }
	public string Refundable { get; set; }
	public bool Discontinued { get; set; }
	public int VendorID { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class CategoryView
{
	public int CategoryID { get; set; }
	public string Description { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

#endregion

//	This region includes support methods
#region Support Method
// Converts a list of error objects into their string representations.
public static List<string> GetErrorMessages(List<Error> errorMessage)
{
	// Initialize a new list to hold the extracted error messages
	List<string> errorList = new();

	// Iterate over each Error object in the incoming list
	foreach (var error in errorMessage)
	{
		// Convert the current Error to its string form and add it to errorList
		errorList.Add(error.ToString());
	}

	// Return the populated list of error message strings
	return errorList;
}
#endregion