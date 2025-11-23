using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        // ✅ FIXED: correct User ID & correct database
        string connStr = "Server=localhost;Database=nextschema;User ID=root;Password=;SslMode=none;";

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                Console.WriteLine("✅ Connected to MySQL!");

                // ✅ FIXED: table name is now 'users'
                string query = "SELECT * FROM users";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // 🔹 Change column names if needed based on your table (e.g. id, name, email)
                        Console.WriteLine($"ID: {reader["id"]}, Name: {reader["name"]}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ ERROR: " + ex.Message);
        }
    }
}