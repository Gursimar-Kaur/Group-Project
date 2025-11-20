<Query Kind="Program">
  <Connection>
    <ID>aede5eb2-08d3-4cad-81ab-d018f376a9b2</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Driver Assembly="(internal)" PublicKeyToken="no-strong-name">LINQPad.Drivers.EFCore.DynamicDriver</Driver>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <Database>eBike_2025-Clean</Database>
    <Server>ONCE\SQLEXPRESS02</Server>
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
	CodeBehind codeBehind = new CodeBehind(this); // “this” is LINQPad’s auto Context

	bool verbose = true;
	//Change any below to true once you have implemented the methods to run the tests
	bool runGetCustomersTests = true;
	bool runGetCategoriesTests = true;
	bool runGetPartsTests = true;
	bool runGetCouponTests = true;
	bool runAddSaleTests = false;
	bool runGetSaleTests = true;
	bool runAddSaleRefundTests = true;
	#region Tests
	#region GetCustomers
	if (runGetCustomersTests)
	{
		Console.WriteLine("Get Customers");
		Console.WriteLine("================================");
		//rule: Valid Artist ID must be supplied
		codeBehind.GetCustomers("", "");
		if (codeBehind.ErrorDetails.Count > 0)
		{
			if (codeBehind.ErrorDetails[0].Contains("Missing Information"))
			{
				Util.WithStyle("Pass - Invalid Name and Phone Provided", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - No error throw for an invalid name/phone", "color:red; font-weight: bold").Dump();
			}
		}
		else
		{
			Util.WithStyle("Fail - No error throw for an invalid artist ID", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// No Customer Found
		codeBehind.GetCustomers("sjkhfshfsf", "");
		if (codeBehind.ErrorDetails.Count > 0)
		{
			if (codeBehind.ErrorDetails[0].Contains("No Customers"))
			{
				Util.WithStyle("Pass - Customer Not Found", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - No error throw for a customer not found", "color:red; font-weight: bold").Dump();
			}
		}
		else
		{
			Util.WithStyle("Fail - No error throw for customer not found", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// Success with Name
		codeBehind.GetCustomers("Smith", "");
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Customer Found with Name", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Customer should have been found", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// Success with Name + Num
		codeBehind.GetCustomers("Smith", "780");
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Customer Found with Name and Partial Number", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Customer should have been found", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();

		// Success with Name + Num
		codeBehind.GetCustomers("Smith", "780-444-4444");
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Customer Found with Name and Full Number", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Customer should have been found", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
			codeBehind.ErrorDetails.Dump();
	}
	#endregion

	#region GetCategories
	Console.WriteLine("Get Categories");
	Console.WriteLine("================================");
	if (runGetCategoriesTests)
	{
		codeBehind.GetCategories();
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Categories Found", "color:green").Dump();
			codeBehind.Categories.Dump();
		}
		else
		{
			Util.WithStyle("Fail - Categories should have been found", "color:red; font-weight: bold").Dump();
		}
	}
	if (verbose)
	{
		codeBehind.ErrorDetails.Dump();
	}

	#endregion

	#region GetParts
	Console.WriteLine("Get Parts");
	Console.WriteLine("================================");
	// FAIL: invalid categoryid provided
	if (runGetPartsTests)
	{
		codeBehind.GetParts(0);
		if (codeBehind.ErrorDetails.Count > 0)
		{
			Util.WithStyle("Pass - Invalid category ID", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Error should have been thrown", "color:red; font-weight: bold").Dump();
		}
	}
	if (verbose)
	{
		codeBehind.ErrorDetails.Dump();
	}

	// FAIL: no parts found
	if (runGetPartsTests)
	{
		codeBehind.GetParts(5);
		if (codeBehind.ErrorDetails.Count > 0)
		{
			Util.WithStyle("Pass - No parts found under category ID provided", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Error should have been thrown", "color:red; font-weight: bold").Dump();
		}
	}
	if (verbose)
	{
		codeBehind.ErrorDetails.Dump();
	}

	// success
	if (runGetPartsTests)
	{
		codeBehind.GetParts(2);
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Parts Found", "color:green").Dump();
			codeBehind.Parts.Dump();
		}
		else
		{
			Util.WithStyle("Fail - Parts should have been found", "color:red; font-weight: bold").Dump();
		}
	}
	if (verbose)
	{
		codeBehind.ErrorDetails.Dump();
	}
	#endregion

	#region GetCoupon
	if (runGetCouponTests)
	{
		Console.WriteLine("Get Coupons");
		Console.WriteLine("================================");
		// fail: invalid coupon ID
		if (runGetCouponTests)
		{
			codeBehind.GetCoupon(0);
			if (codeBehind.ErrorDetails.Count > 0)
			{
				Util.WithStyle("Pass - Invalid Coupon ID throws error", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - Error should be thrown", "color:red; font-weight: bold").Dump();
			}
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}

		// fail: coupon not found
		if (runGetCouponTests)
		{
			codeBehind.GetCoupon(232);
			if (codeBehind.ErrorDetails.Count > 0)
			{
				Util.WithStyle("Pass - Null Coupon throws error", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - Error should be thrown", "color:red; font-weight: bold").Dump();
			}
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}
		// success
		if (runGetCouponTests)
		{
			codeBehind.GetCoupon(1);
			if (codeBehind.ErrorDetails.Count == 0)
			{
				Util.WithStyle("Pass - Coupon Found", "color:green").Dump();
				codeBehind.Coupon.Dump();
			}
			else
			{
				Util.WithStyle("Fail - Parts should have been found", "color:red; font-weight: bold").Dump();
			}
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}
	}
	#endregion

	#region AddSale
	if (runAddSaleTests)
	{
		// invoice cannot be null
		codeBehind.AddSale(null);
		codeBehind.ErrorDetails.Dump("Sale cannot be null");

		//setup 
		SaleView saleView = new SaleView();
		// ids must be supplied
		// sale details must exist
		codeBehind.AddSale(saleView);
		codeBehind.ErrorDetails.Dump("Fail - all rules except sale detail lines");

		// add missing fields
		saleView.EmployeeID = "1cb0fd7e-510a-4cb4-a23b-c20339846c68";
		saleView.CustomerID = 1;
		saleView.PaymentType = "D";

		// rule: missing part
		SaleDetailView saleDetailView = new();
		saleView.SaleDetails.Add(saleDetailView);
		codeBehind.AddSale(saleView);
		codeBehind.ErrorDetails.Dump("Fail - missing part ID");

		// price less than zero
		// quantity less than one
		saleView.SaleDetails[0].PartID = 1;
		saleView.SaleDetails[0].SellingPrice = -1;
		saleView.SaleDetails[0].Quantity = 0;

		codeBehind.AddSale(saleView);
		codeBehind.ErrorDetails.Dump("Fail - sell price under 0 and quantity at 0");

		saleView.SaleDetails[0].SellingPrice = 2.99m;
		saleView.SaleDetails[0].Quantity = 5;

		saleDetailView = new();
		saleDetailView.PartID = 1;
		saleDetailView.SellingPrice = 2.99m;
		saleDetailView.Quantity = 4;
		saleView.SaleDetails.Add(saleDetailView);
		codeBehind.AddSale(saleView);
		codeBehind.ErrorDetails.Dump("Fail - duplicate parts");

		// SUCCESS: new sale
		saleView.SaleDetails[1].PartID = 2;
		saleDetailView = new();
		saleDetailView.PartID = 27;
		saleDetailView.Quantity = 3;
		saleView.SaleDetails.Add(saleDetailView);
		codeBehind.AddSale(saleView);
		codeBehind.Sale.Dump("Pass - new sale");
	}
	#endregion

	#region GetSale
	if (runGetSaleTests)
	{
		Console.WriteLine("Get Sale");
		Console.WriteLine("================================");
		// fail: invalid sale ID
		if (runGetCouponTests)
		{
			codeBehind.GetSale(0);
			if (codeBehind.ErrorDetails.Count > 0)
			{
				Util.WithStyle("Pass - Invalid Sale ID throws error", "color:green").Dump();
			}
			else
			{
				Util.WithStyle("Fail - Error should be thrown", "color:red; font-weight: bold").Dump();
			}
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}

		// fail: sale not found
		codeBehind.GetSale(232);
		if (codeBehind.ErrorDetails.Count > 0)
		{
			Util.WithStyle("Pass - Null Sale throws error", "color:green").Dump();
		}
		else
		{
			Util.WithStyle("Fail - Error should be thrown", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}
		// success
		codeBehind.GetSale(21);
		if (codeBehind.ErrorDetails.Count == 0)
		{
			Util.WithStyle("Pass - Sale Found", "color:green").Dump();
			codeBehind.Sale.Dump();
		}
		else
		{
			Util.WithStyle("Fail - Sale should have been found", "color:red; font-weight: bold").Dump();
		}
		if (verbose)
		{
			codeBehind.ErrorDetails.Dump();
		}
	}

	#endregion

	#region AddSaleRefund
	if (runAddSaleRefundTests)
	{
		// invoice cannot be null
		codeBehind.AddSaleRefund(null);
		codeBehind.ErrorDetails.Dump("Sale refund cannot be null");

		//setup 
		SaleView saleView = new();
		SaleRefundView saleRefundView = new SaleRefundView();
		// ids must be supplied
		// sale details must exist
		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.ErrorDetails.Dump("Fail - all rules except sale refund detail lines");

		// add missing fields
		saleRefundView.EmployeeID = "1cb0fd7e-510a-4cb4-a23b-c20339846c68";
		saleRefundView.SaleID = 21;
		
		// missing details
		SaleRefundDetailView saleRefundDetailView = new();
		saleRefundView.SaleRefundDetails.Add(saleRefundDetailView);
		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.ErrorDetails.Dump("Fail - Missing part details");
		
		// no reason given + nonrefundable
		saleRefundDetailView.PartID = 1;
		saleRefundDetailView.SellingPrice = -1;
		saleRefundDetailView.Quantity = 0;
		
		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.ErrorDetails.Dump("Fail - bad selling price and no reason");

		// quantity over sale
		saleRefundDetailView.PartID = 1;
		saleRefundDetailView.Quantity = 1;
		saleRefundDetailView.Reason = "Faulty parts";

		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.ErrorDetails.Dump("Fail - higher quantity than og sale");
		
		// test nonrefundable part
		saleRefundDetailView.PartID = 27;
		saleRefundDetailView.Quantity = 1;
		saleRefundDetailView.Reason = "Broken";
		
		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.ErrorDetails.Dump("Fail - unrefundable part");

		// PASS: valid refund
		saleRefundView.SaleRefundDetails[0].PartID = 1;
		saleRefundDetailView.Quantity = 2;
		codeBehind.AddSaleRefund(saleRefundView);
		codeBehind.myResult.Dump();
		// worked! but no way to grab sale refund view because I didn't make the method so check manually
		
		// TODO: refresh database/check that PART QUANTITY is changed and that everything is connected as it should be.

	}
	#endregion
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
	private readonly Library library = new Library(context);
	#endregion

	#region Fields from Blazor Page Code-Behind
	// feedback message to display to the user.
	private string feedbackMessage = string.Empty;
	// collected error details.
	private List<string> errorDetails = new();
	// general error message.
	private string errorMessage = string.Empty;
	#endregion

	#region Fields to hold resulting data (DO NOT MAKE YOUR OWN)
	public List<CustomerSelectView> Customers = new();
	public List<CategorySelectView> Categories = new();
	public List<PartSelectView> Parts = new();
	public CouponView Coupon = default!;
	public SaleView Sale = default!;
	public Result myResult = default!;
	#endregion

	#region GetCustomers
	public void GetCustomers(string name, string phone)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.GetCustomers(name, phone);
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
	#endregion

	#region GetCategories
	public void GetCategories()
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.GetCategories();
			if (result.IsSuccess)
				Categories = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion

	#region GetParts
	public void GetParts(int categoryID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.GetParts(categoryID);
			if (result.IsSuccess)
				Parts = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion

	#region GetCoupon
	public void GetCoupon(int couponID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.GetCoupon(couponID);
			if (result.IsSuccess)
				Coupon = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion

	#region AddSale
	public void AddSale(SaleView saleView)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.AddSale(saleView);
			if (result.IsSuccess)
				Sale = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion

	#region GetSale
	public void GetSale(int saleID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.GetSale(saleID);
			if (result.IsSuccess)
				Sale = result.Value;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion

	#region AddSaleRefund
	public void AddSaleRefund(SaleRefundView saleRefundView)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = library.AddSaleRefund(saleRefundView);
			if (result.IsSuccess)
				myResult = result;
			else
				errorDetails = GetErrorMessages(result.Errors.ToList());
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}
	#endregion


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


	public Result<List<CustomerSelectView>> GetCustomers(string name, string phoneNumber)
	{
		// result container
		var result = new Result<List<CustomerSelectView>>();

		#region Business Rules
		// at least one field must be filled out
		if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(phoneNumber))
		{
			result.AddError(new Error("Missing Information", "Phone number or name is required."));
		}

		// if one of the strings is empty, need to replace whitespace with a string that won't match anything
		Guid tempGuid = Guid.NewGuid();
		if (string.IsNullOrWhiteSpace(name))
		{
			name = tempGuid.ToString();
		}
		if (string.IsNullOrWhiteSpace(phoneNumber))
		{
			phoneNumber = tempGuid.ToString();
		}
		#endregion

		var customers = _hogWildContext.Customers.Where(c => !c.RemoveFromViewFlag && c.FirstName.ToUpper().Contains(name.ToUpper()) ||
		c.LastName.ToUpper().Contains(name.ToUpper()) || c.ContactPhone.Contains(phoneNumber))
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

		var categories = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag)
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

	public Result<List<PartSelectView>> GetParts(int categoryID)
	{
		var result = new Result<List<PartSelectView>>();

		#region Business Rules

		// categoryID cannot be empty
		if (categoryID == 0)
		{
			return result.AddError(new Error("Missing information", "Category ID must be provided"));
		}

		#endregion

		var parts = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.CategoryID == categoryID)
								   .Select(p => new PartSelectView
								   {
								   	PartID = p.PartID,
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

	public Result<CouponView> GetCoupon(int couponID)
	{
		var result = new Result<CouponView>();

		#region Business Rules

		// couponID cannot be empty
		if (couponID == 0)
		{
			return result.AddError(new Error("Missing information", "Coupon ID must be provided"));
		}

		#endregion

		var coupon = _hogWildContext.Coupons.Where(c => !c.RemoveFromViewFlag && c.CouponID == couponID)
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
		if (newSale.CustomerID == 0 && newSale.SaleID == 0)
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
		// rule: foreach saleDetailLine, price must be more than 0
		foreach (var saleDetailLine in newSale.SaleDetails)
		{
			if (saleDetailLine.PartID == 0)
			{
				return result.AddError(new Error("Missing Information", "Please provide a valid partID"));
			}
			if (saleDetailLine.SellingPrice < 0)
			{
				var partName = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
									.Select(p => p.Description).FirstOrDefault();

				result.AddError(new Error("Invalid Price", $"Part {partName} has a selling price less than zero"));
			}
			if (saleDetailLine.Quantity < 1)
			{
				var partName = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
									.Select(p => p.Description).FirstOrDefault();

				result.AddError(new Error("Invalid Quantity", $"Part {partName} has a quantity less than one"));
			}

			// rule: no parts can be duplicated on more than one line
			List<string> duplicatedParts = newSale.SaleDetails.GroupBy(sd => new { sd.PartID })
												   .Where(gb => gb.Count() > 1)
												   .OrderBy(gb => gb.Key.PartID)
												   .Select(gb => _hogWildContext.Parts
																	.Where(p => p.PartID == gb.Key.PartID)
																 .Select(p => p.Description)
																 .FirstOrDefault())
																 .ToList();

			if (duplicatedParts.Count > 0)
			{
				foreach (var partName in duplicatedParts)
				{
					result.AddError(new Error("Duplicate Sale Detail Items",
							$"Part {partName} can only be added to the sale detail lines once."));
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
			saleDetailLine.SellingPrice = saleDetailLineView.SellingPrice;
			saleDetailLine.RemoveFromViewFlag = saleDetailLineView.RemoveFromViewFlag;

			//	add new sale detail line to sale
			sale.SaleDetails.Add(saleDetailLine);

			Part part = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleDetailLine.PartID)
											 .Select(p => p).FirstOrDefault();
			part.QuantityOnHand = (int)(part.QuantityOnHand - saleDetailLine.Quantity);

			if (!saleDetailLine.RemoveFromViewFlag)
			{
				// if not set to remove from view, updates the price
				sale.SubTotal += saleDetailLine.SellingPrice * saleDetailLine.Quantity;
				sale.TaxAmount += saleDetailLine.Quantity * saleDetailLine.SellingPrice * 0.05m;
			}
		}

		_hogWildContext.Sales.Add(sale);

		try
		{
			_hogWildContext.SaveChanges();
		}
		catch (Exception ex)
		{
			//	clear change to maintain data integrity
			_hogWildContext.ChangeTracker.Clear();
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

		var sale = _hogWildContext.Sales.Where(s => !s.RemoveFromViewFlag && s.SaleID == saleID)
										.Select(s => new SaleView
										{
											SaleID = s.SaleID,
											SaleDate = s.SaleDate,
											CustomerID = s.CustomerID,
											EmployeeID = s.EmployeeID,
											TaxAmount = s.TaxAmount,
											SubTotal = s.SubTotal,
											CouponID = s.CouponID,
											PaymentType = s.PaymentType,
											RemoveFromViewFlag = s.RemoveFromViewFlag,
											SaleDetails = s.SaleDetails.Select(sd => new SaleDetailView
											{
												SaleDetailID = sd.SaleDetailID,
												SaleID = sd.SaleID,
												PartID = sd.PartID,
												Quantity = sd.Quantity,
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

	// IN BLAZOR: must ensure sale refund detail lines are only logged if quantity > 0, or account for that in the method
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

		foreach (var saleRefundDetailLine in saleRefundView.SaleRefundDetails)
		{
			var partName = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetailLine.PartID)
								.Select(p => p.Description).FirstOrDefault();

			// check if part is refundable
			string isRefundable = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetailLine.PartID)
											  .Select(p => p.Refundable)
											  .FirstOrDefault();
			if (isRefundable == "N")
			{
				return result.AddError(new Error("Invalid Refund", $"Part {partName} is not refundable"));
			}
			// can only refund the amount originally sold or less
			// get the quantity sold (saledetail)
			// then compare it to the amount that has been refunded + will be refunded
			// if quantity refunded > original sale, deny transaction/throw error 
			var purchaseQuantity = _hogWildContext.SaleDetails.Where(sd => !sd.RemoveFromViewFlag &&
															  sd.SaleID == saleRefundView.SaleID && sd.PartID == saleRefundDetailLine.PartID)
															  .Select(sd => sd.Quantity).FirstOrDefault();
			var refundQuantity = _hogWildContext.SaleRefundDetails.Where(sd => !sd.RemoveFromViewFlag &&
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
			SaleRefundDetail saleRefundDetail = new SaleRefundDetail();
			saleRefundDetail.PartID = saleRefundDetailLine.PartID;
			saleRefundDetail.Quantity = saleRefundDetailLine.Quantity;
			// grab the selling price from the original sale
			var sellingPrice = _hogWildContext.SaleDetails.Where(sd => !sd.RemoveFromViewFlag && sd.SaleID == saleRefund.SaleID)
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

			Part part = _hogWildContext.Parts.Where(p => !p.RemoveFromViewFlag && p.PartID == saleRefundDetail.PartID)
											 .Select(p => p).FirstOrDefault();
			part.QuantityOnHand = (int)(part.QuantityOnHand + saleRefundDetail.Quantity);
		}

		_hogWildContext.Add(saleRefund);

		try
		{
			_hogWildContext.SaveChanges();
		}
		catch (Exception ex)
		{
			// clear change to maintain data integrity
			_hogWildContext.ChangeTracker.Clear();
			return result.AddError(new Error("Error Saving Changes", ex.InnerException.Message));
		}

		return result;

	}
}
#endregion


// ———— PART 4: View Models → Service Library View Model ————
//	This region includes the view models used to 
//	represent and structure data for the UI.
#region View Models

public class CustomerSelectView
{
	public int CustomerID { get; set; }
	public string Name { get; set; }
	public string Address { get; set; }
	public string ContactPhone { get; set; }
}

public class CategorySelectView
{
	public int CategoryID { get; set; }
	public string Description { get; set; }
	public bool RemoveFromViewFlag { get; set; }
	public int PartCount { get; set; }
}

public class PartSelectView
{
	public int PartID { get; set; }
	public string Description { get; set; }
	public decimal SellingPrice { get; set; }
	public int QuantityOnHand { get; set; }
	public int Quantity { get; set; }
	public int Returned { get; set; }
	public decimal ExtPrice => SellingPrice * Quantity;
	public string Refundable { get; set; }
}

public class CategoryView
{
	public int CategoryID { get; set; }
	public string Description { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}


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

public class SaleView
{
	public int SaleID { get; set; }
	public DateTime SaleDate { get; set; }
	public int CustomerID { get; set; }
	public string EmployeeID { get; set; }
	public decimal TaxAmount { get; set; }
	public decimal SubTotal { get; set; }
	public int? CouponID { get; set; }
	public string PaymentType { get; set; }
	public bool RemoveFromViewFlag { get; set; }
	public List<SaleDetailView> SaleDetails { get; set; } = new();
}

public class SaleDetailView
{
	public int SaleDetailID { get; set; }
	public int SaleID { get; set; }
	public int PartID { get; set; }
	public int Quantity { get; set; }
	public decimal SellingPrice { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class SaleRefundView
{
	public int SaleRefundID { get; set; }
	public DateTime SaleRefundDate { get; set; }
	public int SaleID { get; set; }
	public string EmployeeID { get; set; }
	public decimal TaxAmount { get; set; }
	public decimal SubTotal { get; set; }
	public bool RemoveFromViewFlag { get; set; }
	public List<SaleRefundDetailView> SaleRefundDetails { get; set; } = new();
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


public class SaleRefundDetailView
{
	public int SaleRefundDetailID { get; set; }
	public int SaleRefundID { get; set; }
	public int PartID { get; set; }
	public int Quantity { get; set; }
	public decimal SellingPrice { get; set; }
	public string Reason { get; set; }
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