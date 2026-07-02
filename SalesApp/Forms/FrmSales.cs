using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesApp.DataAccess;
using SalesApp.Models;
using SalesApp.Plugins; // Thêm thư viện quản lý Plugin

namespace SalesApp.Forms
{
    public partial class FrmSales : Form
    {
        private readonly User _currentUser;
        private readonly ProductRepository _productRepo;
        private readonly OrderRepository _orderRepo;
        private List<Product> _currentProducts = new List<Product>();

        public FrmSales(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _productRepo = new ProductRepository(); // Khởi tạo trực tiếp
            _orderRepo = new OrderRepository();     // Khởi tạo trực tiếp
        }

        private async void FrmSales_Load(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _currentProducts = await _productRepo.GetAllProductsAsync();

                // Cấu hình ComboBox
                cmbProducts.DataSource = _currentProducts;
                cmbProducts.DisplayMember = "ProductName"; // Cột hiển thị
                cmbProducts.ValueMember = "ProductID";     // Giá trị ngầm định (ID)

                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (cmbProducts.SelectedItem is Product selectedProduct)
            {
                lblPrice.Text = selectedProduct.Price.ToString("N0") + " VNĐ";

                // Tính tổng tiền = Số lượng * Đơn giá
                decimal total = (decimal)nudQuantity.Value * selectedProduct.Price;

                lblTotal.Text = total.ToString("N0") + " VNĐ";
            }
        }

        private async void btnSell_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is Product selectedProduct)
            {
                int qty = (int)nudQuantity.Value;

                // Kiểm tra tồn kho
                if (qty > selectedProduct.StockQuantity)
                {
                    MessageBox.Show($"Trong kho chỉ còn {selectedProduct.StockQuantity} sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal originalTotal = qty * selectedProduct.Price;
                decimal tempTotal = originalTotal;

                // 1. ÁP DỤNG PLUGIN GIẢM GIÁ
                decimal totalDiscountAmount = 0;
                string appliedDiscountMsg = "";
                foreach (var plugin in PluginManager.ActiveDiscountPlugins)
                {
                    decimal discount = plugin.CalculateDiscount(tempTotal);
                    if (discount > 0)
                    {
                        totalDiscountAmount += discount;
                        appliedDiscountMsg += $"- {plugin.PluginName}: {discount:N0} VNĐ\n";
                    }
                }

                if (totalDiscountAmount > 0)
                {
                    tempTotal -= totalDiscountAmount;
                    if (tempTotal < 0) tempTotal = 0;
                }

                // 2. ÁP DỤNG PLUGIN THUẾ (Dựa trên số tiền sau giảm)
                decimal totalTaxAmount = 0;
                string appliedTaxMsg = "";
                foreach (var plugin in PluginManager.ActiveTaxPlugins)
                {
                    decimal tax = plugin.CalculateTax(tempTotal);
                    if (tax > 0)
                    {
                        totalTaxAmount += tax;
                        appliedTaxMsg += $"- {plugin.TaxName}: {tax:N0} VNĐ\n";
                    }
                }

                decimal finalTotal = tempTotal + totalTaxAmount; // Tổng tiền cuối cùng = Sau giảm + Thuế

                // Hiển thị thông báo nếu có bất kỳ Plugin nào được kích hoạt
                string finalMessage = "";
                if (totalDiscountAmount > 0) finalMessage += $"[GIẢM GIÁ]\n{appliedDiscountMsg}=> Tổng giảm: -{totalDiscountAmount:N0} VNĐ\n\n";
                if (totalTaxAmount > 0) finalMessage += $"[THUẾ PHÍ]\n{appliedTaxMsg}=> Phụ thu: +{totalTaxAmount:N0} VNĐ\n\n";

                if (finalMessage != "")
                {
                    MessageBox.Show($"Chi tiết Hóa đơn từ Plugin:\n\n{finalMessage}TỔNG THANH TOÁN: {finalTotal:N0} VNĐ",
                                    "Hệ thống Plugin Tự động", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                btnSell.Enabled = false;
                btnSell.Text = "ĐANG XỬ LÝ...";

                try
                {
                    bool success = await _orderRepo.CreateOrderAsync(_currentUser.UserID, selectedProduct.ProductID, qty, finalTotal);
                    if (success)
                    {
                        var printResult = MessageBox.Show("Thanh toán thành công!\nBạn có muốn in hóa đơn (PDF) cho khách hàng không?", "In Hóa Đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (printResult == DialogResult.Yes)
                        {
                            using (SaveFileDialog sfd = new SaveFileDialog())
                            {
                                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                                sfd.FileName = $"HoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                                if (sfd.ShowDialog() == DialogResult.OK)
                                {
                                    SalesApp.Helpers.InvoiceGenerator.GeneratePdf(
                                        sfd.FileName,
                                        _currentUser.FullName,
                                        selectedProduct.ProductName,
                                        qty,
                                        selectedProduct.Price,
                                        originalTotal,
                                        totalDiscountAmount,
                                        totalTaxAmount, // Truyền thêm Thuế vào PDF
                                        finalTotal
                                    );
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                                }
                            }
                        }
                        nudQuantity.Value = 1;
                        await LoadProductsAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnSell.Enabled = true;
                    btnSell.Text = "THANH TOÁN";
                }
            }
        }
    }
}