# EDNA Data Connector

A C# .NET 6.0 application for securely connecting to the EDNA data warehouse and querying the `VW_PAPM_FEED` view using Windows Authentication.

## Features

- ✅ **Windows Authentication** - No passwords stored in code
- ✅ **Multiple Query Methods** - DataTable, Dictionary, Scalar, NonQuery
- ✅ **Connection Pooling** - Automatic connection management
- ✅ **Error Handling** - Comprehensive exception handling
- ✅ **5-Minute Timeout** - Handles long-running queries
- ✅ **Connection Encryption** - Secure data transmission

## Prerequisites

- .NET 6.0 SDK or later
- Windows Authentication credentials for EDNA server
- Network access to `edna-data-pr-cah`
- SQL Server client libraries

## Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/maxarnold23/edna-data-connector.git
   cd edna-data-connector
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the example:**
   ```bash
   dotnet run
   ```

## Usage Examples

### Basic Connection Test

```csharp
var connector = new SqlServerConnector(
    serverName: "edna-data-pr-cah",
    databaseName: "VW_PHM_PD_TMS"
);

connector.TestConnection();
```

### Query Data as DataTable

```csharp
var result = connector.ExecuteQuery("SELECT TOP 100 * FROM VW_PAPM_FEED");
SqlServerConnector.DisplayDataTable(result);
```

### Query Data as Dictionary

```csharp
var results = connector.ExecuteQueryAsDictionary(
    "SELECT * FROM VW_PAPM_FEED WHERE Region = 'US'"
);

foreach (var row in results)
{
    Console.WriteLine($"ID: {row["ID"]}, Name: {row["Name"]}");
}
```

### Execute Scalar Query

```csharp
var count = connector.ExecuteScalar("SELECT COUNT(*) FROM VW_PAPM_FEED");
Console.WriteLine($"Total records: {count}");
```

### Execute Non-Query (INSERT/UPDATE/DELETE)

```csharp
int rowsAffected = connector.ExecuteNonQuery(
    "UPDATE VW_PAPM_FEED SET Status = 'Active' WHERE ID = 123"
);
Console.WriteLine($"Rows affected: {rowsAffected}");
```

## API Reference

### SqlServerConnector Class

#### Constructor
```csharp
public SqlServerConnector(string serverName, string databaseName)
```
- `serverName`: SQL Server instance name (e.g., "edna-data-pr-cah")
- `databaseName`: Database name (e.g., "VW_PHM_PD_TMS")

#### Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `TestConnection()` | `bool` | Tests if connection is successful |
| `ExecuteQuery(string query)` | `DataTable` | Executes SELECT query, returns DataTable |
| `ExecuteQueryAsDictionary(string query)` | `List<Dictionary<string, object>>` | Executes query, returns List of Dictionaries |
| `ExecuteScalar(string query)` | `object?` | Executes query returning single value |
| `ExecuteNonQuery(string query)` | `int` | Executes INSERT/UPDATE/DELETE, returns rows affected |
| `DisplayDataTable(DataTable table)` | `void` | Displays DataTable in formatted console output |

## Connection Details

- **Server:** edna-data-pr-cah
- **Database:** VW_PHM_PD_TMS
- **Authentication:** Windows Authentication (Integrated Security)
- **Encryption:** Enabled
- **Connection Timeout:** 30 seconds
- **Command Timeout:** 5 minutes (300 seconds)

## Troubleshooting

### Connection Failed Error

**Problem:** "Connection failed: A network-related or instance-specific error occurred"

**Solutions:**
1. Verify server name: `edna-data-pr-cah`
2. Check database name: `VW_PHM_PD_TMS`
3. Ensure Windows Authentication is enabled
4. Verify network access to the server
5. Check firewall rules
6. Run from a machine on the corporate network

### Authentication Error

**Problem:** "Login failed for user"

**Solutions:**
1. Verify you have valid Windows domain credentials
2. Check your domain login
3. Ensure you have database permissions
4. Contact your database administrator

### Timeout Error

**Problem:** "The wait-for-response has timed out"

**Solutions:**
1. Increase CommandTimeout in SqlServerConnector.cs
2. Optimize your SQL query
3. Check database performance
4. Run query during off-peak hours

### View Not Found

**Problem:** "Invalid object name 'VW_PAPM_FEED'"

**Solutions:**
1. Verify the view name is correct
2. Ensure you're querying the correct database
3. Check your database permissions
4. Contact your DBA to verify view exists

## Security Best Practices

1. **Never commit credentials** to the repository
2. **Use Windows Authentication** instead of SQL authentication
3. **Encrypt connections** (enabled by default)
4. **Store sensitive data** in environment variables or secure vaults
5. **Use least privilege** database accounts
6. **Audit database access** regularly
7. **Keep dependencies updated** with `dotnet update`

## Project Structure

```
edna-data-connector/
├── SqlServerConnector.cs      # Main connector class
├── Program.cs                  # Example usage
├── EdnaDataConnector.csproj    # Project configuration
├── README.md                   # This file
└── .gitignore                  # Git ignore rules
```

## Dependencies

- `System.Data.SqlClient` (v4.8.6)
- `.NET 6.0` or later

## Contributing

To contribute improvements:

1. Create a new branch
2. Make your changes
3. Test thoroughly
4. Submit a pull request

## Support

For issues or questions:
1. Check the **Troubleshooting** section above
2. Review the example in **Program.cs**
3. Contact your database administrator
4. Open an issue on GitHub

## License

This project is proprietary software for Cardinal Health internal use only.

## Version History

- **v1.0.0** (2026-05-19) - Initial release with basic query functionality

---

**Last Updated:** 2026-05-19  
**Maintained by:** maxarnold23
