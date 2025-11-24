<Query Kind="Statements">
  <Connection>
    <ID>99959a73-08cb-4cbf-abb9-36422bf9e8b2</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Driver Assembly="(internal)" PublicKeyToken="no-strong-name">LINQPad.Drivers.EFCore.DynamicDriver</Driver>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <Server>GABESLAPTOP\SQLEXPRESS</Server>
    <Database>eBike_2025-Clean</Database>
    <DriverData>
      <EncryptSqlTraffic>True</EncryptSqlTraffic>
      <PreserveNumeric1>True</PreserveNumeric1>
      <EFProvider>Microsoft.EntityFrameworkCore.SqlServer</EFProvider>
    </DriverData>
  </Connection>
</Query>

public class JobPartView 
{
	public int JobPartID { get; set; }
	public int JobID { get; set; }
	public int PartID { get; set; }
	public int Quantity { get; set; }
	public decimal SellingPrice { get; set; }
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
	public string EmployeeID { get; set; }
	public decimal ShopRate { get; set; }
	public string VehicleIdentification { get; set; }
	public int? CouponID { get; set; }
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
