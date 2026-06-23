namespace QuanLyMayTinh
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            menuStrip1 = new MenuStrip();
            quảnLýDanhMụcToolStripMenuItem = new ToolStripMenuItem();
            quảnLýSinhViệnToolStripMenuItem = new ToolStripMenuItem();
            quảnLýMáyTínhToolStripMenuItem = new ToolStripMenuItem();
            mnuQuanLyMuonTra = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { quảnLýDanhMụcToolStripMenuItem, mnuQuanLyMuonTra });
            menuStrip1.Location = new Point(0, 71);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.RenderMode = ToolStripRenderMode.System;
            menuStrip1.Size = new Size(1214, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // quảnLýDanhMụcToolStripMenuItem
            // 
            quảnLýDanhMụcToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { quảnLýSinhViệnToolStripMenuItem, quảnLýMáyTínhToolStripMenuItem });
            quảnLýDanhMụcToolStripMenuItem.Name = "quảnLýDanhMụcToolStripMenuItem";
            quảnLýDanhMụcToolStripMenuItem.Size = new Size(146, 24);
            quảnLýDanhMụcToolStripMenuItem.Text = "Quản Lý &Danh Mục";
            // 
            // quảnLýSinhViệnToolStripMenuItem
            // 
            quảnLýSinhViệnToolStripMenuItem.Name = "quảnLýSinhViệnToolStripMenuItem";
            quảnLýSinhViệnToolStripMenuItem.Size = new Size(209, 26);
            quảnLýSinhViệnToolStripMenuItem.Text = "Quản Lý &Sinh Viện";
            quảnLýSinhViệnToolStripMenuItem.Click += quảnLýSinhViệnToolStripMenuItem_Click;
            // 
            // quảnLýMáyTínhToolStripMenuItem
            // 
            quảnLýMáyTínhToolStripMenuItem.Name = "quảnLýMáyTínhToolStripMenuItem";
            quảnLýMáyTínhToolStripMenuItem.Size = new Size(209, 26);
            quảnLýMáyTínhToolStripMenuItem.Text = "Quản Lý &Máy Tính";
            quảnLýMáyTínhToolStripMenuItem.Click += quảnLýMáyTínhToolStripMenuItem_Click;
            // 
            // mnuQuanLyMuonTra
            // 
            mnuQuanLyMuonTra.Name = "mnuQuanLyMuonTra";
            mnuQuanLyMuonTra.Size = new Size(182, 24);
            mnuQuanLyMuonTra.Text = "Quản Lý &Mượn Máy Tính";
            mnuQuanLyMuonTra.Click += mnuQuanLyMuonTra_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(0, 0, 192);
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1214, 71);
            label1.TabIndex = 0;
            label1.Text = "Quản Lý Mượn Máy Tính";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1214, 603);
            Controls.Add(menuStrip1);
            Controls.Add(label1);
            Name = "frmMain";
            Text = "Hệ Thống Quản Lý Mượn Trả Máy Tính ";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem quảnLýDanhMụcToolStripMenuItem;
        private ToolStripMenuItem quảnLýSinhViệnToolStripMenuItem;
        private ToolStripMenuItem quảnLýMáyTínhToolStripMenuItem;
        private ToolStripMenuItem mnuQuanLyMuonTra;
        private Label label1;
    }
}