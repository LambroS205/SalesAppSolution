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
            _productRepo = new ProductRepository();
            _orderRepo = new OrderRepository();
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

                decimal total = qty * selectedProduct.Price;

                decimal totalDiscountAmount = 0;
                string appliedPluginsMsg = "";

                // Duyệt qua TẤT CẢ các Plugin đang được kích hoạt trong hệ thống
                foreach (var plugin in PluginManager.ActiveDiscountPlugins)
                {
                    decimal discount = plugin.CalculateDiscount(total);
                    if (discount > 0)
                    {
                        totalDiscountAmount += discount;
                        appliedPluginsMsg += $"- {plugin.PluginName}: {discount:N0} VNĐ\n";
                    }
                }

                // Nếu có áp dụng ít nhất 1 khuyến mãi
                if (totalDiscountAmount > 0)
                {
                    total -= totalDiscountAmount;

                    // Tránh trường hợp khuyến mãi cộng dồn giảm giá quá 100% làm tổng tiền bị âm
                    if (total < 0) total = 0;

                    MessageBox.Show($"Áp dụng khuyến mãi thành công:\n{appliedPluginsMsg}\n=> Tổng tiền được giảm: {totalDiscountAmount:N0} VNĐ", "Khuyến mãi từ Plugin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Đổi trạng thái UI
                btnSell.Enabled = false;
                btnSell.Text = "ĐANG XỬ LÝ...";

                try
                {
                    // Thực hiện lưu DB
                    bool success = await _orderRepo.CreateOrderAsync(_currentUser.UserID, selectedProduct.ProductID, qty, total);
                    if (success)
                    {
                        MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reset form
                        nudQuantity.Value = 1;
                        await LoadProductsAsync(); // Tải lại để cập nhật tồn kho mới nhất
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