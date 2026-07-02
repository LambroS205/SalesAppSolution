using System;

namespace SalesApp.Models
{
    /// <summary>
    /// Đối tượng truyền tải dữ liệu (DTO) dùng riêng cho Báo cáo thống kê
    /// </summary>
    public class StaffSalesDTO
    {
        public string StaffName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}