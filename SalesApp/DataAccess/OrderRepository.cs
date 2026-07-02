using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SalesApp.DataAccess
{
    public class OrderRepository
    {
        /// <summary>
        /// Tạo đơn hàng và trừ tồn kho. Sử dụng Transaction để đảm bảo tính toàn vẹn:
        /// Nếu trừ tồn kho thành công nhưng lỗi khi tạo đơn thì sẽ Rollback lại toàn bộ.
        /// </summary>
        public async Task<bool> CreateOrderAsync(int userId, int productId, int quantity, decimal totalAmount)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                await connection.OpenAsync();

                // Bắt đầu một giao dịch (Transaction)
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Trừ số lượng tồn kho (Gọi hàm đã có sẵn ở ProductRepository)
                        var productRepo = new ProductRepository();
                        await productRepo.UpdateStockAsync(productId, quantity, connection, transaction);

                        // 2. Lưu lịch sử đơn hàng
                        string query = "INSERT INTO Orders (UserID, TotalAmount) VALUES (@UserID, @TotalAmount)";
                        using (var command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userId);
                            command.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            await command.ExecuteNonQueryAsync();
                        }

                        // Hoàn tất giao dịch
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Hủy bỏ toàn bộ thao tác nếu có lỗi
                        transaction.Rollback();
                        throw new Exception("Lỗi khi thanh toán đơn hàng: " + ex.Message);
                    }
                }
            }
        }
    }
}