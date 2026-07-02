using System;
using SalesApp.Interfaces;

namespace SalesApp.DiscountPlugin
{
    /// <summary>
    /// Class này nằm ở một Project hoàn toàn độc lập.
    /// Nó triển khai (implement) IDiscountPlugin từ Project gốc.
    /// Giả lập nghiệp vụ: Đơn hàng trên 10 triệu sẽ được giảm 10%.
    /// </summary>
    public class DiscountCalculator : IDiscountPlugin
    {
        public string PluginName => "Plugin Khuyến Mãi VIP (Giảm 10%)";

        public decimal CalculateDiscount(decimal originalTotal)
        {
            // Nếu tổng tiền lớn hơn hoặc bằng 10,000,000 VNĐ -> Giảm 10%
            if (originalTotal >= 10000000)
            {
                return originalTotal * 0.10m; // 10%
            }

            // Nếu không đủ điều kiện, không giảm
            return 0;
        }
    }
}