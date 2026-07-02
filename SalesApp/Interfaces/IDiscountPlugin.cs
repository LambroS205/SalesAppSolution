using System;

namespace SalesApp.Interfaces
{
    /// <summary>
    /// Giao diện (Interface) chung dùng để tích hợp Plugin.
    /// Bất kỳ Plugin giảm giá (Discount) nào cũng phải triển khai Interface này.
    /// Đây chính là ứng dụng thực tế của phần "Tích hợp bằng Plug-in" trong bài giảng.
    /// </summary>
    public interface IDiscountPlugin
    {
        /// <summary>
        /// Tên của Plugin để hiển thị lên giao diện
        /// </summary>
        string PluginName { get; }

        /// <summary>
        /// Hàm tính toán số tiền được giảm giá dựa trên tổng tiền hóa đơn
        /// </summary>
        /// <param name="originalTotal">Tổng tiền hóa đơn ban đầu</param>
        /// <returns>Số tiền giảm giá</returns>
        decimal CalculateDiscount(decimal originalTotal);
    }
}