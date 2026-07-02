using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SalesApp.Helpers
{
    public static class InvoiceGenerator
    {
        public static void GeneratePdf(
            string filePath,
            string staffName,
            string productName,
            int quantity,
            decimal unitPrice,
            decimal originalTotal,
            decimal discountAmount,
            decimal taxAmount, // MỚI THÊM
            decimal finalTotal)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5); // Dùng khổ giấy A5 cho hóa đơn bán lẻ
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.Arial));

                    page.Header()
                        .AlignCenter()
                        .Text("HÓA ĐƠN BÁN HÀNG")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(x =>
                    {
                        x.Spacing(10);

                        // Thông tin chung
                        x.Item().Text($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                        x.Item().Text($"Nhân viên bán hàng: {staffName}");
                        x.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Chi tiết sản phẩm
                        x.Item().Text($"Sản phẩm: {productName}").Bold().FontSize(14);
                        x.Item().Text($"Đơn giá: {unitPrice:N0} VNĐ");
                        x.Item().Text($"Số lượng: {quantity}");

                        // Chi tiết thành tiền
                        x.Item().Text($"Tổng tạm tính: {originalTotal:N0} VNĐ");

                        if (discountAmount > 0)
                        {
                            x.Item().Text($"Giảm giá (Từ Plugin): -{discountAmount:N0} VNĐ")
                                    .Italic()
                                    .FontColor(Colors.Red.Medium);
                        }

                        if (taxAmount > 0)
                        {
                            x.Item().Text($"Phụ thu Thuế (Từ Plugin): +{taxAmount:N0} VNĐ")
                                    .Italic()
                                    .FontColor(Colors.Orange.Darken2);
                        }

                        x.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Tổng thanh toán
                        x.Item().AlignRight().Text($"TỔNG THANH TOÁN: {finalTotal:N0} VNĐ")
                                .Bold().FontSize(16).FontColor(Colors.Green.Darken2);
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Cảm ơn quý khách đã mua sắm! ").Italic();
                    });
                });
            })
            .GeneratePdf(filePath); // Lưu file ra đường dẫn được chỉ định
        }
    }
}