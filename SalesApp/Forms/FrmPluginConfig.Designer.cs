namespace SalesApp.Forms
{
    partial class FrmPluginConfig
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txtPluginPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnLoadPlugin;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPath = new System.Windows.Forms.Label();
            this.txtPluginPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnLoadPlugin = new System.Windows.Forms.Button();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TÍCH HỢP PLUGIN GIẢM GIÁ";

            // lblPath
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(30, 80);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(126, 15);
            this.lblPath.TabIndex = 1;
            this.lblPath.Text = "Đường dẫn file (.dll):";

            // txtPluginPath
            this.txtPluginPath.Location = new System.Drawing.Point(30, 100);
            this.txtPluginPath.Name = "txtPluginPath";
            this.txtPluginPath.ReadOnly = true;
            this.txtPluginPath.Size = new System.Drawing.Size(450, 23);
            this.txtPluginPath.TabIndex = 2;

            // btnBrowse
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.Location = new System.Drawing.Point(490, 100);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(80, 25);
            this.btnBrowse.TabIndex = 3;
            this.btnBrowse.Text = "Chọn file...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // btnLoadPlugin
            this.btnLoadPlugin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnLoadPlugin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadPlugin.FlatAppearance.BorderSize = 0;
            this.btnLoadPlugin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadPlugin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLoadPlugin.ForeColor = System.Drawing.Color.White;
            this.btnLoadPlugin.Location = new System.Drawing.Point(30, 140);
            this.btnLoadPlugin.Name = "btnLoadPlugin";
            this.btnLoadPlugin.Size = new System.Drawing.Size(150, 40);
            this.btnLoadPlugin.TabIndex = 4;
            this.btnLoadPlugin.Text = "NẠP PLUGIN";
            this.btnLoadPlugin.UseVisualStyleBackColor = false;
            this.btnLoadPlugin.Click += new System.EventHandler(this.btnLoadPlugin_Click);

            // lblStatusTitle
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblStatusTitle.Location = new System.Drawing.Point(30, 210);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(125, 19);
            this.lblStatusTitle.TabIndex = 5;
            this.lblStatusTitle.Text = "Trạng thái hệ thống:";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblStatus.Location = new System.Drawing.Point(160, 210);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(161, 19);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Chưa có Plugin nào nạp";

            // FrmPluginConfig
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(740, 500);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStatusTitle);
            this.Controls.Add(this.btnLoadPlugin);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtPluginPath);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "FrmPluginConfig";
            this.Text = "Cấu hình Plugin";
            this.Load += new System.EventHandler(this.FrmPluginConfig_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}