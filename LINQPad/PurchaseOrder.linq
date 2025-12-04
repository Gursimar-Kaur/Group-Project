<Query Kind="Program">
  <Connection>
    <ID>ec095e8a-3f1e-47a2-becb-3d57c1e5d012</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Driver Assembly="(internal)" PublicKeyToken="no-strong-name">LINQPad.Drivers.EFCore.DynamicDriver</Driver>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <Server>.</Server>
    <Database>eBike_2025-Clean</Database>
    <DisplayName>eBike_2025-Clean-Entity</DisplayName>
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

void Main()
{
	// —————— PART 1: Main → UI ——————
	//	Driver is responsible for orchestrating the flow by calling 
	//	various methods and classes that contain the actual business logic 
	//	or data processing operations.
	
	
	// ———— PART 2: Code Behind → Code Behind Method ————
	// This region contains methods used to test the functionality
	// of the application's business logic and ensure correctness.
	// NOTE: This class functions as the code-behind for your Blazor pages

	CodeBehind codeBehind = new CodeBehind(this); // “this” is LINQPad’s auto Context
	#region Tests
	#region GetVendors
	//	//	Fail
	//	//	Rule: No vendors found
	//	codeBehind.GetVendors();
	//	codeBehind.ErrorDetails.Dump("No vendors were found.");
	//	
	//	//	Pass
	//	codeBehind.GetVendors();
	//	codeBehind.Vendors.Dump("Pass");
	//	#endregion
	//	
	//	#region GetVendorDetails
	//	//	Fail
	//	//	Rule: Vendor Id must be valid
	//	codeBehind.GetVendorDetails(0);
	//	codeBehind.ErrorDetails.Dump("Invalid vendor id");
	//	
	//	//	Pass: existing active order
	//	codeBehind.GetVendorDetails(2);
	//	codeBehind.Detail.Dump("Pass - Existing order");
	//
	//	//	Pass: new order (leave PO# blank)
	//	codeBehind.GetVendorDetails(1);
	//	codeBehind.Detail.Dump("Pass - New order");
	//	#endregion
	//	
	//	#region GetPartsInOrder
	//	//	Fail
	//	//	Rule: VendoID must be valid
	//	codeBehind.GetPartsInOrder(0);
	//	codeBehind.ErrorDetails.Dump("Invalid  vendor id");
	//
	//	//	Pass: active order exists
	//	codeBehind.GetPartsInOrder(2);
	//	codeBehind.PartsInOrder.Dump("Pass - Existing order");
	//
	//	//	Pass: new order, suggested list created
	//	codeBehind.GetPartsInOrder(1);
	//	codeBehind.PartsInOrder.Dump("Pass - New Order, suggested list created");
	//	#endregion
	//
	//	#region GetAvailableParts
	//	//	Fail
	//	//	Rule: VendoID must be valid
	//	codeBehind.GetAvailableParts(0, new List<POLinesAndPartsView>());
	//	codeBehind.ErrorDetails.Dump("Invalid  vendor id");
	//
	//	//	Pass: active order exists
	//	codeBehind.GetPartsInOrder(2);
	//	codeBehind.GetAvailableParts(2, codeBehind.PartsInOrder);
	//	codeBehind.AvailableParts.Dump("Pass2 - Existing order");
	//
	//	//	Pass: new order, suggested list created
	//	codeBehind.GetPartsInOrder(1);
	//	codeBehind.GetAvailableParts(1, codeBehind.PartsInOrder);
	//	codeBehind.AvailableParts.Dump("Pass2 - New Order, suggested list created");
	//	#endregion
	//	
	//	#region GetPart
	//	//	Fail
	//	//	Rule: part Id must be valid
	//	codeBehind.GetPart(0);
	//	codeBehind.ErrorDetails.Dump("Invalid part id");
	//
	//	//	Pass: part exists
	//	codeBehind.GetPart(1);
	//	codeBehind.Part.Dump("Pass - Existing part");
	#endregion

	#region GetPO
	// Fail
	// rule: poID must be provided
	codeBehind.GetPO(0);
	codeBehind.ErrorDetails.Dump("Fail - PO must be valid");

	// purchase order cannot be null
	codeBehind.GetPO(10);
	codeBehind.ErrorDetails.Dump("Pass - PO saved/unplaced");

	// purchase order cannot be null
	codeBehind.GetPO(2);
	codeBehind.ErrorDetails.Dump("Pass - PO placed");
	#endregion
	
	#region Add New Invoice
	// 	Fail
	// 	po cannot be null
	codeBehind.AddEditPO(null, false);
	codeBehind.ErrorDetails.Dump("Invoice cannot is null");

	//	setup Add po
		PurchaseOrderView poView = new PurchaseOrderView();
		poView.EmployeeID = "a5b7e34b-83dd-4a57-98aa-a02dc958debb";
		
	//	rule:	poView cannot be null
	//	rule:	vendorID must be valid
	//	rule: 	there must be at least 1 part in purchase order object
	codeBehind.AddEditPO(poView, false);
	codeBehind.ErrorDetails.Dump("Fail - All rules except rules involving parts in order");

	//	  update missing fields
	poView.VendorID = 2;
	poView.PartsInOrder = new List<POLinesAndPartsView>();

	//	 rule: missing part
	POLinesAndPartsView partsInOrder = new();
	poView.PartsInOrder.Add(partsInOrder);
	codeBehind.AddEditPO(poView, false);
	codeBehind.ErrorDetails.Dump("Fail - Missing part");

	//	 rule: price is less than zero
	//	 rule: quantity is less than one
	poView.PartsInOrder[0].PartID = 1;
	poView.PartsInOrder[0].PurchasePrice = -1;
	poView.PartsInOrder[0].QuantityToOrder = 0;

	codeBehind.AddEditPO(poView, false);
	codeBehind.ErrorDetails.Dump("Fail - Part price and quantity");

	//	 reset invoice line to correct value
	poView.PartsInOrder[0].PurchasePrice = 15;
	poView.PartsInOrder[0].QuantityToOrder = 10;

	//	 rule: duplicated parts	
	partsInOrder = new();
	partsInOrder.PartID = 1;
	partsInOrder.PurchasePrice = 10;
	partsInOrder.QuantityToOrder = 4;
	//poView.PartsInOrder.Add(partsInOrder);
	//codeBehind.AddEditPO(poView, false);
	//codeBehind.ErrorDetails.Dump("Fail - Duplicated parts");
//
	//	 Pass:  valid new invoice
	//	 update duplicate part to unique part id
//	invoiceView.InvoiceLines[1].PartID = 2;
//	codeBehind.AddEditPO(poView, false);
//	codeBehind.Invoice.Dump("Pass - New invoice");
//
//	 Pass:  edit invoice
//	 get last invoice ID
	int poID = 19;
//	  get the last invoice
	codeBehind.GetPO(poID);
	poView = codeBehind.PurchaseOrder;

	poView.PartsInOrder[0].QuantityToOrder = 32;
	//	add a new part to partsInOrder
	partsInOrder = new();
	partsInOrder.PartID = 1;
	partsInOrder.PurchasePrice = 10;
	partsInOrder.QuantityToOrder = 4;
	poView.PartsInOrder.Add(partsInOrder);
	codeBehind.AddEditPO(poView, true);
	codeBehind.PurchaseOrder.Dump("Pass - Updated invoice");

	#endregion
	#endregion


}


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

	public List<VendorDetailsView> Vendors = default!;
	
	public VendorDetailsView Detail = default!;

	public List<POLinesAndPartsView> PartsInOrder = default!;
	
	public List<POLinesAndPartsView> AvailableParts = default!;

	public POLinesAndPartsView Part = default!;
	
	public PurchaseOrderView PurchaseOrder = default!;


	public void GetVendors()
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetVendors();
			if (result.IsSuccess)
			{
				Vendors = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetVendorDetails(int vendorID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetVendorDetails(vendorID);
			if (result.IsSuccess)
			{
				Detail = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetPartsInOrder(int vendorID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetPartsInOrder(vendorID);
			if (result.IsSuccess)
			{
				PartsInOrder = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetAvailableParts(int vendorID, List<POLinesAndPartsView> partsInOrder)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetAvailableParts(vendorID, partsInOrder);
			if (result.IsSuccess)
			{
				AvailableParts = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetPart(int partID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetPart(partID);
			if (result.IsSuccess)
			{
				Part = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void GetPO(int poID)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = string.Empty;

		try
		{
			var result = YourService.GetPO(poID);
			if (result.IsSuccess)
			{
				PurchaseOrder = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
		}
	}

	public void AddEditPO(PurchaseOrderView poView, bool placeOrder)
	{
		errorDetails.Clear();
		errorMessage = string.Empty;
		feedbackMessage = String.Empty;

		try
		{
			var result = YourService.AddEditPO(poView, placeOrder);
			if (result.IsSuccess)
			{
				PurchaseOrder = result.Value;
			}
			else
			{
				errorDetails = GetErrorMessages(result.Errors.ToList());
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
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
	private readonly TypedDataContext _purchasingContext;
	// The TypedDataContext provided by LINQPad for database access.
	// Store the injected context for use in library methods
	// NOTE:  This constructor is simular to the constuctor in your service
	public Library(TypedDataContext context)
	{
		_purchasingContext = context
					?? throw new ArgumentNullException(nameof(context));
	}
	#endregion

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
			List<string> duplicatedParts = poView.PartsInOrder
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


}
#endregion

// ———— PART 4: View Models → Service Library View Model ————
//	This region includes the view models used to 
//	represent and structure data for the UI.
#region View Models
public class VendorDetailsView
{
	public int VendorID { get; set; }
	public string VendorName { get; set; }
	public string Phone { get; set; }
	public string Address { get; set; }
	public string City { get; set; }
	public string ProvinceID { get; set; }
	public string PostalCode { get; set; }
	public int? PurchaseOrderNumber { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class POLinesAndPartsView
{
	public int PurchaseOrderDetailID { get; set; }
	public int PartID { get; set; }
	public string Description { get; set; }
	public int QuantityOnHand { get; set; }
	public int ReorderLevel { get; set; }
	public int QuantityOnOrder { get; set; }
	public int QuantityToOrder { get; set; }
	public decimal PurchasePrice { get; set; }
	public bool RemoveFromViewFlag { get; set; }
}

public class PurchaseOrderView
{
	public int PurchaseOrderID { get; set; }
	public int PurchaseOrderNumber { get; set; }
	public DateTime? OrderDate { get; set; }
	public decimal TaxAmount { get; set; }
	public decimal SubTotal { get; set; }
	public bool Closed { get; set; }
	public string Notes { get; set; }
	public string EmployeeID { get; set; }
	public int VendorID { get; set; }
	public string VendorName { get; set; }
	public List<POLinesAndPartsView> PartsInOrder { get; set; } = new List<POLinesAndPartsView>();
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
