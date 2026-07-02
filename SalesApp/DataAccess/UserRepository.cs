using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SalesApp.Models;

namespace SalesApp.DataAccess
{
    /// <summary>
    /// Chứa các tác vụ nghiệp vụ liên quan đến User.
    /// Tối ưu hiệu năng bằng async/await.
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Xác thực tài khoản đăng nhập. Trả về User nếu đúng, null nếu sai.
        /// </summary>
        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            User? user = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    await connection.OpenAsync();

                    // Truy vấn sử dụng Parameter để chống SQL Injection
                    string query = @"SELECT UserID, Username, FullName, RoleID, IsActive 
                                     FROM Users 
                                     WHERE Username = @Username AND Password = @Password AND IsActive = 1";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                user = new User
                                {
                                    UserID = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    FullName = reader.GetString(2),
                                    RoleID = reader.GetInt32(3),
                                    IsActive = reader.GetBoolean(4)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Trong thực tế sẽ ghi log, ở đây để throw cho mục đích debug
                throw new Exception("Lỗi kết nối hoặc truy vấn CSDL: " + ex.Message);
            }

            return user;
        }
    }
}