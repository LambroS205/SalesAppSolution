using System;
using System.Drawing;
using System.Windows.Forms;
using SalesApp.Models;

namespace SalesApp.Forms
{
    public partial class FrmMain : Form
    {
        // Chứa thông tin user đang đăng nhập
        private readonly User _currentUser;

        // Form con đang được hiển thị trong pnlContent
        private Form? _activeForm = null;

        public FrmMain(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // 1. Hiển thị thông tin người dùng lên Sidebar
            string roleName = _currentUser.IsAdmin ? "Quản trị viên" : "Nhân viên";
            lblUserInfo.Text = $"Xin chào, {_currentUser.FullName}\n[{roleName}]";

            // 2. Thực thi logic phân quyền UI
            ApplyAuthorization();
        }

        private void ApplyAuthorization()
        {
            // Theo yêu cầu bài: Quyền User/Staff chỉ được thực hiện tác vụ bán hàng.
            // Quyền Admin được toàn quyền (quản trị, xem).
            if (!_currentUser.IsAdmin)
            {
                btnDashboard.Visible = false; // Ẩn nút Báo cáo
                btnProducts.Visible = false;  // Ẩn nút Quản lý sản phẩm
                btnPlugins.Visible = false;   // Ẩn nút Quản lý cấu hình Plugin
            }
        }

        /// <summary>
        /// Hàm này dùng để mở một form chức năng (ví dụ Form Bán hàng)
        /// và nhúng nó trực tiếp vào Panel pnlContent của FrmMain.
        /// Đây là kỹ thuật tạo Single Page Application (SPA) trên WinForms.
        /// </summary>
        private void OpenChildForm(Form childForm, string title)
        {
            // Đóng form hiện tại nếu có
            if (_activeForm != null)
            {
                _activeForm.Close();
            }

            // Đổi tiêu đề Header
            lblTitle.Text = title;

            // Cấu hình form con để nhúng được vào Panel
            _activeForm = childForm;
            childForm.TopLevel = false;          // Rất quan trọng: cho phép form biến thành control
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền
            childForm.Dock = DockStyle.Fill;     // Điền kín Panel

            // Thêm vào Panel và hiển thị
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightButton(btnDashboard);
            OpenChildForm(new FrmDashboard(), "Báo cáo Thống kê");
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            HighlightButton(btnSales);
            // Mở FrmSales bằng toán tử new
            OpenChildForm(new FrmSales(_currentUser), "Chức năng Bán hàng");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            HighlightButton(btnProducts);
            // Mở FrmProducts bằng toán tử new
            OpenChildForm(new FrmProducts(), "Quản lý Sản phẩm");
        }

        private void btnPlugins_Click(object sender, EventArgs e)
        {
            HighlightButton(btnPlugins);
            // Mở FrmPluginConfig bằng toán tử new
            OpenChildForm(new FrmPluginConfig(), "Quản lý Cấu hình Plugin");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();

                // Mở lại Form Login
                FrmLogin loginForm = new FrmLogin();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Lấy user mới và reset lại form chính
                    var newUser = loginForm.AuthenticatedUser;
                    if (newUser != null)
                    {
                        FrmMain newMain = new FrmMain(newUser);
                        newMain.Show();
                        this.Dispose(); // Hủy form cũ
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void HighlightButton(Button clickedButton)
        {
            // Trả các nút về màu nền mặc định
            btnDashboard.BackColor = Color.FromArgb(243, 244, 246);
            btnSales.BackColor = Color.FromArgb(243, 244, 246);
            btnProducts.BackColor = Color.FromArgb(243, 244, 246);
            btnPlugins.BackColor = Color.FromArgb(243, 244, 246);

            // Đổi màu nền nút đang được chọn để tạo cảm giác "Active"
            clickedButton.BackColor = Color.FromArgb(226, 232, 240); // Xám đậm hơn chút
        }
    }
}