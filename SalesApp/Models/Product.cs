using System;

namespace SalesApp.Models
{
    /// <summary>
    /// Model map với bảng Products trong CSDL.
    /// Chứa thông tin về sản phẩm, giá bán và tồn kho.
    /// </summary>
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}