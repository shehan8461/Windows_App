using System.Data.SqlClient;

namespace WinFormsApp1
{
    /// <summary>
    /// Centralised database connection helper.
    /// Update the connection string below to match your SQL Server instance.
    /// Common values for server name: ".\SQLEXPRESS", "(localdb)\MSSQLLocalDB", "localhost"
    /// </summary>
    public static class DBHelper
    {
        // ─── Change the Server value to match YOUR SQL Server instance name ────
        public static readonly string ConnectionString =
            @"Server=DESKTOP-OJAU9JV;Database=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
