using System;
using System.Windows.Forms;
using SalesApp.Forms;

namespace SalesApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Thiết lập các cấu hình WinForms cơ bản (dành cho .NET Core/5+ trở lên)
            ApplicationConfiguration.Initialize();

            FrmLogin frmLogin = new FrmLogin();

            // Hiển thị FrmLogin dưới dạng Dialog (Chặn tiến trình chờ người dùng thao tác)
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                // Nếu người dùng đăng nhập thành công, Lấy thông tin User đã được lưu trong FrmLogin
                var authenticatedUser = frmLogin.AuthenticatedUser;

                // Đảm bảo user không bị null trước khi truyền vào FrmMain
                if (authenticatedUser != null)
                {
                    Application.Run(new FrmMain(authenticatedUser));
                }
                else
                {
                    MessageBox.Show("Lỗi xác thực dữ liệu người dùng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
            }
            else
            {
                // Nếu đóng form Login hoặc ấn nút Thoát, kết thúc toàn bộ chương trình
                Application.Exit();
            }
        }
    }
}