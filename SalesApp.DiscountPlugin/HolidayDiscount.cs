using System;
using SalesApp.Interfaces;

namespace SalesApp.DiscountPlugin
{
    /// <summary>
    /// Plugin Giảm giá thứ 2: Giảm ngay 500,000 VNĐ cho đơn hàng từ 2 triệu trở lên.
    /// Nó sẽ chạy độc lập và cộng dồn với Plugin VIP 10%.
    /// </summary>
    public class HolidayDiscount : IDiscountPlugin
    {
        public string PluginName => "Plugin Lễ Hội (Giảm trực tiếp 500k)";

        public decimal CalculateDiscount(decimal originalTotal)
        {
            if (originalTotal >= 2000000)
            {
                return 500000; // Giảm 500k
            }

            return 0;
        }
    }
}