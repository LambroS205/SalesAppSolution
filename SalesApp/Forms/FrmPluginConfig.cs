using System;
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
                PluginManager.LoadPlugin(txtPluginPath.Text);
                UpdateStatusUI();
                MessageBox.Show("Đã nạp các Plugin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Nạp Plugin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusUI()
        {
            lstPlugins.Items.Clear();
            if (PluginManager.ActiveDiscountPlugins.Count > 0)
            {
                foreach (var plugin in PluginManager.ActiveDiscountPlugins)
                {
                    lstPlugins.Items.Add("✔️ " + plugin.PluginName);
                }
            }
            else
            {
                lstPlugins.Items.Add("Chưa có Plugin nào được nạp.");
            }
        }
    }
}