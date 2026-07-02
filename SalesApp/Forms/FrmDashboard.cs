using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesApp.DataAccess;

namespace SalesApp.Forms
{
    public partial class FrmDashboard : Form
    {
        private readonly ReportRepository _reportRepo;

        public FrmDashboard()
        {
            InitializeComponent();
            _reportRepo = new ReportRepository();
        }

        private async void FrmDashboard_Load(object sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private async Task LoadDashboardDataAsync()
        {
            try
            {
                // 1. Tải các con số tổng quát
                decimal totalRevenue = await _reportRepo.GetTotalRevenueAsync();
                int totalOrders = await _reportRepo.GetTotalOrdersAsync();

                lblRevenueValue.Text = totalRevenue.ToString("N0") + " VNĐ";
                lblOrdersValue.Text = totalOrders.ToString("N0");

                // 2. Tải lưới Bảng xếp hạng nhân viên
                var staffSales = await _reportRepo.GetTopStaffSalesAsync();
                dgvStaffSales.DataSource = staffSales;

                // Định dạng lưới cho đẹp
                dgvStaffSales.Columns["StaffName"].HeaderText = "Tên Nhân viên";
                dgvStaffSales.Columns["TotalOrders"].HeaderText = "Số đơn hàng đã bán";
                dgvStaffSales.Columns["TotalRevenue"].HeaderText = "Tổng Doanh số mang lại";
                dgvStaffSales.Columns["TotalRevenue"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}