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
            bool needsUpgrade = false; // Di chuyển khai báo biến ra phạm vi ngoài cùng của hàm

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    await connection.OpenAsync();

                    // Lấy thông tin user dựa trên Username (KHÔNG check Password trong câu lệnh SQL nữa)
                    string query = @"SELECT UserID, Username, Password, FullName, RoleID, IsActive 
                                     FROM Users 
                                     WHERE Username = @Username AND IsActive = 1";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                int userId = reader.GetInt32(0);
                                string dbUsername = reader.GetString(1);
                                string dbPassword = reader.GetString(2); // Lấy mật khẩu từ DB (có thể là hash hoặc plain-text)
                                string fullName = reader.GetString(3);
                                int roleId = reader.GetInt32(4);
                                bool isActive = reader.GetBoolean(5);

                                bool isPasswordValid = false;
                                // Đã xóa dòng "bool needsUpgrade = false;" ở đây vì đã mang lên đầu hàm

                                // Kiểm tra xem mật khẩu trong DB đã được băm (hash) chưa
                                // Bằng cách kiểm tra tiền tố "$2a$", "$2b$" hoặc "$2y$" đặc trưng của BCrypt
                                if (dbPassword.StartsWith("$2a$") || dbPassword.StartsWith("$2b$") || dbPassword.StartsWith("$2y$"))
                                {
                                    // Dùng thư viện BCrypt để đối chiếu mật khẩu người dùng nhập vào với mã băm
                                    isPasswordValid = BCrypt.Net.BCrypt.Verify(password, dbPassword);
                                }
                                else
                                {
                                    // BẢO VỆ CHUYỂN TIẾP (Legacy Check):
                                    // Nếu DB đang lưu chữ thường (plain-text) từ phiên bản cũ
                                    if (dbPassword == password)
                                    {
                                        isPasswordValid = true;
                                        needsUpgrade = true; // Bật cờ đánh dấu cần nâng cấp bảo mật cho user này
                                    }
                                }

                                if (isPasswordValid)
                                {
                                    user = new User
                                    {
                                        UserID = userId,
                                        Username = dbUsername,
                                        FullName = fullName,
                                        RoleID = roleId,
                                        IsActive = isActive
                                    };
                                }
                            }
                        }
                    }

                    // Nếu đăng nhập thành công và phát hiện mật khẩu cũ chưa băm -> Băm và cập nhật DB ngay lập tức
                    if (user != null && needsUpgrade)
                    {
                        string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                        await UpdatePasswordHashAsync(user.UserID, newHashedPassword, connection);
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

        private async Task UpdatePasswordHashAsync(int userId, string hashedPassword, SqlConnection connection)
        {
            string updateQuery = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";
            using (var command = new SqlCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@Password", hashedPassword);
                command.Parameters.AddWithValue("@UserID", userId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}