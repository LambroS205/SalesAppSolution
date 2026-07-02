using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesApp.DataAccess;

namespace SalesApp.Forms
{
    public partial class FrmProducts : Form
    {
        private readonly ProductRepository _productRepo;

        public FrmProducts()
        {
            InitializeComponent();
            _productRepo = new ProductRepository();
        }

        private async void FrmProducts_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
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
                dgvProducts.Columns["ProductName"].HeaderText = "Tên Sản phẩm";
                dgvProducts.Columns["Price"].HeaderText = "Đơn giá";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0"; // Định dạng tiền tệ
                dgvProducts.Columns["StockQuantity"].HeaderText = "Tồn kho";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}