using System;

namespace SalesApp.Interfaces
{
    public interface ITaxPlugin
    {
        string TaxName { get; }

        // Tính thuế dựa trên số tiền sau khi đã trừ đi các khuyến mãi
        decimal CalculateTax(decimal amountAfterDiscount);
    }
}