using Microsoft.Data.Sqlite;

namespace LetsReg.Server.Tools
{
    /// <summary>
    /// Simple database viewer tool for SQLite
    /// Run this to view database contents
    /// </summary>
    public class DatabaseViewer
    {
        private const string ConnectionString = "Data Source=weather.db";

        public static void Main(string[] args)
        {
            Console.WriteLine("=== Weather Database Viewer ===\n");

            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                Console.WriteLine("? Connected to database successfully!\n");

                // Show menu
                while (true)
                {
                    Console.WriteLine("\nSelect an option:");
                    Console.WriteLine("1. List all tables");
                    Console.WriteLine("2. Count records in each table");
                    Console.WriteLine("3. View recent weather data (10 records)");
                    Console.WriteLine("4. View cities (20 records)");
                    Console.WriteLine("5. View users");
                    Console.WriteLine("6. Run custom SQL query");
                    Console.WriteLine("0. Exit");
                    Console.Write("\nChoice: ");

                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            ListTables(connection);
                            break;
                        case "2":
                            CountRecords(connection);
                            break;
                        case "3":
                            ViewWeatherData(connection);
                            break;
                        case "4":
                            ViewCities(connection);
                            break;
                        case "5":
                            ViewUsers(connection);
                            break;
                        case "6":
                            RunCustomQuery(connection);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Error: {ex.Message}");
            }
        }

        private static void ListTables(SqliteConnection connection)
        {
            Console.WriteLine("\n?? Tables in database:");
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT name FROM sqlite_master 
                WHERE type='table' 
                ORDER BY name";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"  - {reader.GetString(0)}");
            }
        }

        private static void CountRecords(SqliteConnection connection)
        {
            Console.WriteLine("\n?? Record counts:");

            var tables = new[] { "WeatherData", "Cities", "AspNetUsers", "AspNetRoles" };

            foreach (var table in tables)
            {
                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = $"SELECT COUNT(*) FROM {table}";
                    var count = command.ExecuteScalar();
                    Console.WriteLine($"  {table}: {count}");
                }
                catch
                {
                    Console.WriteLine($"  {table}: (table not found)");
                }
            }
        }

        private static void ViewWeatherData(SqliteConnection connection)
        {
            Console.WriteLine("\n??? Recent weather data:");
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT CityName, Temperature, WeatherDescription, LastUpdated 
                FROM WeatherData 
                ORDER BY LastUpdated DESC 
                LIMIT 10";

            using var reader = command.ExecuteReader();
            Console.WriteLine($"{"City",-20} {"Temp",-10} {"Weather",-20} {"Updated",-20}");
            Console.WriteLine(new string('-', 70));

            while (reader.Read())
            {
                Console.WriteLine($"{reader.GetString(0),-20} " +
                                  $"{reader.GetDouble(1),-10:F1}°C " +
                                  $"{reader.GetString(2),-20} " +
                                  $"{reader.GetDateTime(3),-20:g}");
            }
        }

        private static void ViewCities(SqliteConnection connection)
        {
            Console.WriteLine("\n?? Cities in database:");
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Name, Country, Latitude, Longitude 
                FROM Cities 
                WHERE IsActive = 1 
                ORDER BY Name 
                LIMIT 20";

            using var reader = command.ExecuteReader();
            Console.WriteLine($"{"City",-20} {"Country",-10} {"Latitude",-12} {"Longitude",-12}");
            Console.WriteLine(new string('-', 54));

            while (reader.Read())
            {
                Console.WriteLine($"{reader.GetString(0),-20} " +
                                  $"{reader.GetString(1),-10} " +
                                  $"{reader.GetDouble(2),-12:F4} " +
                                  $"{reader.GetDouble(3),-12:F4}");
            }
        }

        private static void ViewUsers(SqliteConnection connection)
        {
            Console.WriteLine("\n?? Users:");
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT u.Email, r.Name as Role
                FROM AspNetUsers u
                LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
                LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id";

            using var reader = command.ExecuteReader();
            Console.WriteLine($"{"Email",-30} {"Role",-15}");
            Console.WriteLine(new string('-', 45));

            while (reader.Read())
            {
                Console.WriteLine($"{reader.GetString(0),-30} " +
                                  $"{(reader.IsDBNull(1) ? "No role" : reader.GetString(1)),-15}");
            }
        }

        private static void RunCustomQuery(SqliteConnection connection)
        {
            Console.WriteLine("\n?? Enter SQL query (or 'back' to return):");
            var query = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(query) || query.ToLower() == "back")
                return;

            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = query;

                if (query.Trim().ToUpper().StartsWith("SELECT"))
                {
                    using var reader = command.ExecuteReader();

                    // Print column headers
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        Console.Write($"{reader.GetName(i),-20} ");
                    }
                    Console.WriteLine();
                    Console.WriteLine(new string('-', reader.FieldCount * 20));

                    // Print rows
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write($"{reader.GetValue(i),-20} ");
                        }
                        Console.WriteLine();
                    }
                }
                else
                {
                    var rowsAffected = command.ExecuteNonQuery();
                    Console.WriteLine($"? Query executed. {rowsAffected} row(s) affected.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Error: {ex.Message}");
            }
        }
    }
}
