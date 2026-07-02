using System;

namespace SalesApp.Models
{
    /// <summary>
    /// Model map với bảng Roles trong CSDL.
    /// Đại diện cho phân quyền (Admin, Staff,...)
    /// </summary>
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}