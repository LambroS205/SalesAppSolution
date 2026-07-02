using System;
using System.Drawing;
using System.Windows.Forms;
using SalesApp.Plugins;

namespace SalesApp.Forms
{
    public partial class FrmPluginConfig : Form
    {
        public FrmPluginConfig()
        {
            InitializeComponent();
        }

        private void FrmPluginConfig_Load(object sender, EventArgs e)
        {
            UpdateStatusUI();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "DLL Files (*.dll)|*.dll|All Files (*.*)|*.*";
                ofd.Title = "Chọn file Plugin Cấu hình";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtPluginPath.Text = ofd.FileName;
                }
            }
        }

        private void btnLoadPlugin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPluginPath.Text))
            {
                MessageBox.Show("Vui lòng chọn file Plugin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Gọi PluginManager để sử dụng Reflection đọc file dll
                PluginManager.LoadPlugin(txtPluginPath.Text);
                UpdateStatusUI();
                MessageBox.Show("Đã nạp Plugin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Nạp Plugin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusUI()
        {
            if (PluginManager.CurrentDiscountPlugin != null)
            {
                lblStatus.Text = $"Đang hoạt động: {PluginManager.CurrentDiscountPlugin.PluginName}";
                lblStatus.ForeColor = Color.FromArgb(40, 167, 69); // Xanh lá
            }
            else
            {
                lblStatus.Text = "Chưa có Plugin nào được nạp";
                lblStatus.ForeColor = Color.FromArgb(220, 53, 69); // Đỏ
            }
        }
    }
}