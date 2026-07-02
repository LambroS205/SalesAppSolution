using System;
using System.IO;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SalesApp.DataAccess
{
    /// <summary>
    /// Lớp tiện ích cung cấp Connection cho ADO.NET.
    /// Chuỗi kết nối được nạp động từ file appsettings.json
    /// </summary>
    public static class DatabaseConnection
    {
        private static readonly string _connectionString;

        // Constructor tĩnh (Static constructor) chỉ chạy đúng 1 lần khi class được gọi lần đầu
        static DatabaseConnection()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            // Lấy chuỗi kết nối dựa vào key "DefaultConnection" trong JSON
            string? connString = config.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connString))
            {
                throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DefaultConnection' trong file appsettings.json!");
            }

            _connectionString = connString;
        }

        /// <summary>
        /// Trả về một đối tượng SqlConnection đã cấu hình sãn.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}