using System;
using EdnaDataConnector;

namespace EdnaDataConnector
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EDNA Data Connector ===\n");

            // Initialize connector with Windows Authentication
            var connector = new SqlServerConnector(
                serverName: "edna-data-pr-cah",
                databaseName: "VW_PHM_PD_TMS"
            );

            // Test connection
            Console.WriteLine("Testing database connection...");
            if (!connector.TestConnection())
            {
                Console.WriteLine("Failed to connect. Please check:");
                Console.WriteLine("  1. Server name: edna-data-pr-cah");
                Console.WriteLine("  2. Database name: VW_PHM_PD_TMS");
                Console.WriteLine("  3. Windows Authentication is enabled");
                Console.WriteLine("  4. You have network access to the server");
                return;
            }

            // Query the VW_PAPM_FEED view
            Console.WriteLine("\nQuerying VW_PAPM_FEED view...\n");
            try
            {
                string query = "SELECT TOP 10 * FROM VW_PAPM_FEED";
                var result = connector.ExecuteQuery(query);
                
                SqlServerConnector.DisplayDataTable(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\n=== Query Complete ===");
        }
    }
}
