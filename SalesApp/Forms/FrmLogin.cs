using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesApp.DataAccess;
using SalesApp.Models;

namespace SalesApp.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UserRepository _userRepository;

        // Chứa thông tin người dùng sau khi đăng nhập thành công
        // Sẽ được Program.cs lấy ra để truyền vào Form chính (FrmMain)
        public User? AuthenticatedUser { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 1. Kiểm tra ràng buộc dữ liệu (Validation)
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // 2. Thay đổi trạng thái UI để báo cho người dùng biết hệ thống đang xử lý
            btnLogin.Enabled = false;
            btnLogin.Text = "ĐANG XỬ LÝ...";

            try
            {
                // 3. Gọi DataAccess để xác thực bất đồng bộ (giúp UI không bị treo/đóng băng)
                var user = await _userRepository.AuthenticateAsync(username, password);

                if (user != null)
                {
                    // Đăng nhập thành công: Gán user và trả về kết quả DialogResult.OK
                    AuthenticatedUser = user;
                    this.DialogResult = DialogResult.OK;
                    this.Close(); // Đóng form Login, chuyển quyền điều khiển về Program.cs
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 4. Khôi phục lại trạng thái UI ban đầu
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi thoát để tăng UX
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}