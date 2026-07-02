using System;
using SalesApp.Interfaces;

namespace SalesApp.DiscountPlugin
{
    public class VATPlugin : ITaxPlugin
    {
        public string TaxName => "Thuế Giá trị gia tăng (VAT 10%)";

        public decimal CalculateTax(decimal amountAfterDiscount)
        {
            // Thuế VAT = 10% của giá trị đơn hàng
            return amountAfterDiscount * 0.10m;
        }
    }
}