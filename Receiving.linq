<Query Kind="Statements">
  <Connection>
    <ID>4d7313f3-9013-4aa8-a6b2-cb89216b21a6</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Server>GURSIMAR_KAUR\SQLEXPRESS</Server>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <DeferDatabasePopulation>true</DeferDatabasePopulation>
    <Database>eBike_2025-Clean</Database>
    <DriverData>
      <LegacyMFA>false</LegacyMFA>
    </DriverData>
  </Connection>
</Query>

ReceiveOrders
.Where(x=> x.ReturnedOrderDetails.Count() != 0)
.Select(y=>y)
.Dump();