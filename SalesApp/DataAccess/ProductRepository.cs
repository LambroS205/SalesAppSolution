using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SalesApp.Models;

namespace SalesApp.DataAccess
{
    /// <summary>
    /// Chứa các tác vụ nghiệp vụ liên quan đến Products.
    /// Tối ưu hiệu năng bằng async/await.
    /// </summary>
    public class ProductRepository
    {
        /// <summary>
        /// Lấy toàn bộ danh sách sản phẩm hiện có trong kho.
        /// </summary>
        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    await connection.OpenAsync();
                    string query = "SELECT ProductID, ProductName, Price, StockQuantity FROM Products";

                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                products.Add(new Product
                                {
                                    ProductID = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Price = reader.GetDecimal(2),
                                    StockQuantity = reader.GetInt32(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
            }

            return products;
        }

        /// <summary>
        /// Cập nhật lại số lượng tồn kho sau khi bán.
        /// </summary>
        public async Task UpdateStockAsync(int productId, int quantitySold, SqlConnection connection, SqlTransaction transaction)
        {
            string query = "UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductID = @ProductID";
            using (var command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@Quantity", quantitySold);
                command.Parameters.AddWithValue("@ProductID", productId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}