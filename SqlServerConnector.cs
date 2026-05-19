using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EdnaDataConnector
{
    /// <summary>
    /// SQL Server connector for querying EDNA data warehouse
    /// Uses Windows Authentication for secure connections
    /// </summary>
    public class SqlServerConnector
    {
        private readonly string _connectionString;
        private const int DefaultCommandTimeout = 300; // 5 minutes

        /// <summary>
        /// Initialize connector with server and database names
        /// </summary>
        /// <param name="serverName">SQL Server instance name</param>
        /// <param name="databaseName">Database name</param>
        public SqlServerConnector(string serverName, string databaseName)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = serverName,
                InitialCatalog = databaseName,
                IntegratedSecurity = true, // Windows Authentication
                ConnectTimeout = 30,
                Encrypt = true,
                TrustServerCertificate = true
            };
            _connectionString = builder.ConnectionString;
        }

        /// <summary>
        /// Test the database connection
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    Console.WriteLine("✓ Connection successful!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Connection failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Execute a query and return results as DataTable
        /// </summary>
        public DataTable ExecuteQuery(string query)
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = DefaultCommandTimeout;
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                throw;
            }
            return dataTable;
        }

        /// <summary>
        /// Execute a query and return results as List of Dictionaries
        /// </summary>
        public List<Dictionary<string, object>> ExecuteQueryAsDictionary(string query)
        {
            var results = new List<Dictionary<string, object>>();
            var dataTable = ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                results.Add(dict);
            }
            return results;
        }

        /// <summary>
        /// Execute a scalar query (returns single value)
        /// </summary>
        public object? ExecuteScalar(string query)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = DefaultCommandTimeout;
                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing scalar query: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Execute a non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        public int ExecuteNonQuery(string query)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = DefaultCommandTimeout;
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing non-query: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Display DataTable in console format
        /// </summary>
        public static void DisplayDataTable(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
            {
                Console.WriteLine("No data returned.");
                return;
            }

            // Print headers
            foreach (DataColumn col in dataTable.Columns)
            {
                Console.Write($"{col.ColumnName,-20} ");
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', dataTable.Columns.Count * 21));

            // Print rows
            foreach (DataRow row in dataTable.Rows)
            {
                foreach (DataColumn col in dataTable.Columns)
                {
                    Console.Write($"{(row[col]?.ToString() ?? "NULL"),-20} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"\nTotal rows: {dataTable.Rows.Count}");
        }
    }
}
