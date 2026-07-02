using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SalesApp.Models;

namespace SalesApp.DataAccess
{
    public class ReportRepository
    {
        public async Task<decimal> GetTotalRevenueAsync()
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                string query = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders";
                using (var command = new SqlCommand(query, connection))
                {
                    var result = await command.ExecuteScalarAsync();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        public async Task<int> GetTotalOrdersAsync()
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                string query = "SELECT COUNT(*) FROM Orders";
                using (var command = new SqlCommand(query, connection))
                {
                    var result = await command.ExecuteScalarAsync();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public async Task<List<StaffSalesDTO>> GetTopStaffSalesAsync()
        {
            var list = new List<StaffSalesDTO>();
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                // Báo cáo: Nhóm theo tên nhân viên, đếm số đơn, tính tổng tiền, sắp xếp giảm dần
                string query = @"
                    SELECT u.FullName, COUNT(o.OrderID) AS TotalOrders, ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue
                    FROM Users u
                    LEFT JOIN Orders o ON u.UserID = o.UserID
                    WHERE u.IsActive = 1
                    GROUP BY u.FullName
                    ORDER BY TotalRevenue DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new StaffSalesDTO
                            {
                                StaffName = reader.GetString(0),
                                TotalOrders = reader.GetInt32(1),
                                TotalRevenue = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}