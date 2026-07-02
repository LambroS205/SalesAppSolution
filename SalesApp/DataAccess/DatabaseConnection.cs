using Microsoft.Data.SqlClient;

namespace SalesApp.DataAccess
{
    /// <summary>
    /// Lớp tiện ích cung cấp Connection cho ADO.NET.
    /// </summary>
    public static class DatabaseConnection
    {
        // Chuỗi kết nối đến SQL Server local. Windows Authentication mặc định.
        // Cần đảm bảo TrustServerCertificate=True cho Microsoft.Data.SqlClient mới nhất.
        public static string ConnectionString { get; } = "Server=(localdb)\\MSSQLLocalDB;Database=SimpleSalesDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Trả về một đối tượng SqlConnection đã cấu hình.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}