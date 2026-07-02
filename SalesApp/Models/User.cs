using System;

namespace SalesApp.Models
{
    /// <summary>
    /// Model map với bảng Users trong CSDL.
    /// Đại diện cho thông tin tài khoản người dùng và quyền hạn.
    /// </summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public bool IsActive { get; set; }

        // Navigation property tiện lợi
        public bool IsAdmin => RoleID == 1;
    }
}