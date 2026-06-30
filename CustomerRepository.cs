using Microsoft.Data.SqlClient;

namespace AdoNetDal;

/// <summary>
/// Raw ADO.NET repository — parameterized commands (no SQL injection),
/// explicit connection handling, and mapping from SqlDataReader to objects.
/// </summary>
public class CustomerRepository
{
    private readonly string _connectionString;
    public CustomerRepository(string connectionString) => _connectionString = connectionString;

    public async Task<List<Customer>> GetAllAsync()
    {
        var result = new List<Customer>();
        const string sql = "SELECT CustomerId, FullName, Email, City FROM dbo.Customers ORDER BY CustomerId";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new Customer(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3)));
        }
        return result;
    }

    public async Task<int> InsertAsync(Customer c)
    {
        const string sql = @"INSERT INTO dbo.Customers (FullName, Email, City)
                             VALUES (@name, @email, @city);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", c.FullName);
        cmd.Parameters.AddWithValue("@email", c.Email);
        cmd.Parameters.AddWithValue("@city", (object?)c.City ?? DBNull.Value);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Customers WHERE CustomerId = @id";
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
