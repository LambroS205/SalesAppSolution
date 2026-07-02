using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesApp.DataAccess;

namespace SalesApp.Forms
{
    public partial class FrmProducts : Form
    {
        private readonly ProductRepository _productRepo;

        // Lưu trữ ID của sản phẩm đang được chọn trên lưới (0 nghĩa là đang thêm mới)
        private int _selectedProductId = 0;

        public FrmProducts()
        {
            InitializeComponent();
            _productRepo = new ProductRepository(); // Khởi tạo trực tiếp
        }

        private async void FrmProducts_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
            ClearInputs();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                // Gọi API lấy dữ liệu dưới DB bằng cơ chế async
                var products = await _productRepo.GetAllProductsAsync();

                // Hiển thị lên lưới
                dgvProducts.DataSource = products;

                // Định dạng tên cột cho đẹp
                dgvProducts.Columns["ProductID"].HeaderText = "Mã SP";
                dgvProducts.Columns["ProductID"].Width = 60;
                dgvProducts.Columns["ProductName"].HeaderText = "Tên Sản phẩm";
                dgvProducts.Columns["Price"].HeaderText = "Đơn giá";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0"; // Định dạng tiền tệ
                dgvProducts.Columns["StockQuantity"].HeaderText = "Tồn kho";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // CÁC SỰ KIỆN CRUD (THÊM, SỬA, XÓA)
        // ==========================================

        private void ClearInputs()
        {
            _selectedProductId = 0;
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            txtProductName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                // Lấy dữ liệu từ dòng được chọn đổ lên form nhập liệu
                _selectedProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                nudPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
                nudStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }
            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var newProduct = new SalesApp.Models.Product
            {
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value
            };

            try
            {
                bool isSuccess = await _productRepo.InsertProductAsync(newProduct);
                if (isSuccess)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;

            var updatedProduct = new SalesApp.Models.Product
            {
                ProductID = _selectedProductId,
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value
            };

            try
            {
                bool isSuccess = await _productRepo.UpdateProductAsync(updatedProduct);
                if (isSuccess)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?\nLưu ý: Không thể xóa nếu sản phẩm đã phát sinh đơn hàng.",
                                                "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    bool isSuccess = await _productRepo.DeleteProductAsync(_selectedProductId);
                    if (isSuccess)
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        ClearInputs();
                    }
                }
                catch (Microsoft.Data.SqlClient.SqlException)
                {
                    // Lỗi phổ biến nhất khi xóa là vướng khóa ngoại (Foreign Key) ở bảng Orders
                    MessageBox.Show("Không thể xóa sản phẩm này vì đã có dữ liệu bán hàng (Đơn hàng) liên quan!", "Lỗi Ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}