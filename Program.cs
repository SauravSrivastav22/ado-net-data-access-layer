using AdoNetDal;

// Uses the SalesDemo database from the sqlserver-tsql-scripts repo.
const string connStr =
    "Server=(localdb)\\MSSQLLocalDB;Database=SalesDemo;Trusted_Connection=True;TrustServerCertificate=True";

var repo = new CustomerRepository(connStr);

var newId = await repo.InsertAsync(new Customer(0, "Test User", $"test{Guid.NewGuid():N}@example.com", "Pune"));
Console.WriteLine($"Inserted customer #{newId}");

Console.WriteLine("\nAll customers:");
foreach (var c in await repo.GetAllAsync())
    Console.WriteLine($"  {c.CustomerId,3}  {c.FullName,-20} {c.Email} ({c.City})");

await repo.DeleteAsync(newId);
Console.WriteLine($"\nDeleted customer #{newId}");
