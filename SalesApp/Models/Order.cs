using System;

namespace SalesApp.Models
{
    /// <summary>
    /// Model map với bảng Orders trong CSDL.
    /// Lưu trữ thông tin đơn hàng đã thanh toán.
    /// </summary>
    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserID { get; set; }
        public decimal TotalAmount { get; set; }
    }
}