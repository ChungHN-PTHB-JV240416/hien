using System.Data.SqlClient;
using System.Configuration; // Make sure to add reference to System.Configuration

namespace QuanLyBanDienThoai.Data
{
    /// <summary>
    /// Static class to manage database connection string and provide SqlConnection objects.
    /// </summary>
    public static class DBConnection
    {
        private static string connectionString;

        /// <summary>
        /// Static constructor, called once when the class is first accessed.
        /// Used to initialize the connection string from App.config.
        /// </summary>
        static DBConnection()
        {
            // Get the connection string named "QuanLyBanDienThoaiDB" from the <connectionStrings> section in App.config.
            connectionString = ConfigurationManager.ConnectionStrings["QuanLyBanDienThoaiDB"].ConnectionString;
        }

        /// <summary>
        /// Method to get a new SqlConnection object.
        /// </summary>
        /// <returns>A new SqlConnection object initialized with the connection string.</returns>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
