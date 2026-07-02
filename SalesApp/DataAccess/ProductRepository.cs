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

        // ==========================================
        // CÁC HÀM CRUD (THÊM, SỬA, XÓA) BỔ SUNG
        // ==========================================

        public async Task<bool> InsertProductAsync(Product product)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Products (ProductName, Price, StockQuantity) VALUES (@Name, @Price, @Stock)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.ProductName);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Stock", product.StockQuantity);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                string query = "UPDATE Products SET ProductName = @Name, Price = @Price, StockQuantity = @Stock WHERE ProductID = @ID";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.ProductName);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Stock", product.StockQuantity);
                    command.Parameters.AddWithValue("@ID", product.ProductID);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Products WHERE ProductID = @ID";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", productId);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }
}