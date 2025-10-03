using DatabaseHelper.SqlServer;
using System.Data;


namespace DatabaseHelper.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = args.Length > 0
               ? args[0]
               : "Data Source=WINDOWS-E8E5HO4\\SQLSERVER;Initial Catalog=Northwind ;Integrated Security=True;TrustServerCertificate=True";

            using var data = new Database(connectionString);

            using var reader = data.ExecuteReader("SELECT * FROM Products", CommandType.Text);
            while (reader.Read())
            {
                Console.WriteLine(reader["ProductName"]);
            }
        }
    }
}
