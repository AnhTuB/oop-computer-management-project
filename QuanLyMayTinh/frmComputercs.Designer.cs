namespace QuanLyMayTinh
{
    partial class frmComputercs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmComputercs));
            gbDanhSachMT = new GroupBox();
            dgvComputer_QLMT = new DataGridView();
            MaMT = new DataGridViewTextBoxColumn();
            TenMT = new DataGridViewTextBoxColumn();
            LoaiMT = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewComboBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            btnXoaMT_QLMT = new Button();
            btnSuaMT_QLMT = new Button();
            btnThemMT_QLMT = new Button();
            btnLuuMT_QLMT = new Button();
            btnDanhSachMT = new Button();
            btnLoadDS_QLM = new Button();
            groupBox2 = new GroupBox();
            groupBox1 = new GroupBox();
            label9 = new Label();
            label21 = new Label();
            label8 = new Label();
            txtSLCoSan = new TextBox();
            txtSLBaoDuong = new TextBox();
            txtSLTrongKho = new TextBox();
            gbThongTInMT = new GroupBox();
            txtSoLuong_QLMT = new TextBox();
            label6 = new Label();
            cbTInhTrang_QLMT = new ComboBox();
            txtLoaiMT_QLMT = new TextBox();
            txtTenMT_QLMT = new TextBox();
            txtMaMT_QLMT = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            gbTimKiemMT = new GroupBox();
            txtTimKiemMT_QLMT = new TextBox();
            label5 = new Label();
            gbDanhSachMT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComputer_QLMT).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            gbThongTInMT.SuspendLayout();
            gbTimKiemMT.SuspendLayout();
            SuspendLayout();
            // 
            // gbDanhSachMT
            // 
            gbDanhSachMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbDanhSachMT.Controls.Add(dgvComputer_QLMT);
            gbDanhSachMT.Location = new Point(21, 482);
            gbDanhSachMT.Name = "gbDanhSachMT";
            gbDanhSachMT.Size = new Size(1117, 388);
            gbDanhSachMT.TabIndex = 0;
            gbDanhSachMT.TabStop = false;
            gbDanhSachMT.Text = "Danh Sách Máy Tính";
            // 
            // dgvComputer_QLMT
            // 
            dgvComputer_QLMT.AllowUserToAddRows = false;
            dgvComputer_QLMT.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvComputer_QLMT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComputer_QLMT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComputer_QLMT.Columns.AddRange(new DataGridViewColumn[] { MaMT, TenMT, LoaiMT, TrangThai, SoLuong });
            dgvComputer_QLMT.Location = new Point(3, 23);
            dgvComputer_QLMT.Name = "dgvComputer_QLMT";
            dgvComputer_QLMT.ReadOnly = true;
            dgvComputer_QLMT.RowHeadersWidth = 51;
            dgvComputer_QLMT.RowTemplate.Height = 29;
            dgvComputer_QLMT.Size = new Size(1111, 362);
            dgvComputer_QLMT.TabIndex = 0;
            dgvComputer_QLMT.CellValueChanged += dgvComputer_QLMT_CellValueChanged;
            // 
            // MaMT
            // 
            MaMT.DataPropertyName = "MaMT";
            MaMT.HeaderText = "Mã Máy Tính";
            MaMT.MinimumWidth = 6;
            MaMT.Name = "MaMT";
            MaMT.ReadOnly = true;
            // 
            // TenMT
            // 
            TenMT.DataPropertyName = "TenMT";
            TenMT.HeaderText = "Tên Máy Tính";
            TenMT.MinimumWidth = 6;
            TenMT.Name = "TenMT";
            TenMT.ReadOnly = true;
            // 
            // LoaiMT
            // 
            LoaiMT.DataPropertyName = "LoaiMT";
            LoaiMT.HeaderText = "Loại Máy Tính";
            LoaiMT.MinimumWidth = 6;
            LoaiMT.Name = "LoaiMT";
            LoaiMT.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng Thái";
            TrangThai.Items.AddRange(new object[] { "Có Sẵn", "Bảo Dưỡng" });
            TrangThai.MaxDropDownItems = 2;
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            TrangThai.Resizable = DataGridViewTriState.True;
            TrangThai.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số Lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // btnXoaMT_QLMT
            // 
            btnXoaMT_QLMT.Anchor = AnchorStyles.Top;
            btnXoaMT_QLMT.Image = Properties.Resources.trash_full_recycle_delete_delete_9751;
            btnXoaMT_QLMT.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoaMT_QLMT.Location = new Point(658, 44);
            btnXoaMT_QLMT.Name = "btnXoaMT_QLMT";
            btnXoaMT_QLMT.Size = new Size(192, 43);
            btnXoaMT_QLMT.TabIndex = 4;
            btnXoaMT_QLMT.Text = "Xoá";
            btnXoaMT_QLMT.TextAlign = ContentAlignment.MiddleRight;
            btnXoaMT_QLMT.UseVisualStyleBackColor = true;
            btnXoaMT_QLMT.Click += btnXoaMT_QLMT_Click;
            // 
            // btnSuaMT_QLMT
            // 
            btnSuaMT_QLMT.Anchor = AnchorStyles.Top;
            btnSuaMT_QLMT.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            btnSuaMT_QLMT.Image = Properties.Resources.edit_modify_icon_icons_com_72390;
            btnSuaMT_QLMT.ImageAlign = ContentAlignment.MiddleLeft;
            btnSuaMT_QLMT.Location = new Point(443, 44);
            btnSuaMT_QLMT.Name = "btnSuaMT_QLMT";
            btnSuaMT_QLMT.Size = new Size(192, 43);
            btnSuaMT_QLMT.TabIndex = 3;
            btnSuaMT_QLMT.Text = "Sửa";
            btnSuaMT_QLMT.UseVisualStyleBackColor = true;
            btnSuaMT_QLMT.Click += btnSuaMT_QLMT_Click;
            // 
            // btnThemMT_QLMT
            // 
            btnThemMT_QLMT.Anchor = AnchorStyles.Top;
            btnThemMT_QLMT.AutoEllipsis = true;
            btnThemMT_QLMT.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            btnThemMT_QLMT.Image = (Image)resources.GetObject("btnThemMT_QLMT.Image");
            btnThemMT_QLMT.ImageAlign = ContentAlignment.MiddleLeft;
            btnThemMT_QLMT.Location = new Point(226, 44);
            btnThemMT_QLMT.Name = "btnThemMT_QLMT";
            btnThemMT_QLMT.Size = new Size(192, 43);
            btnThemMT_QLMT.TabIndex = 2;
            btnThemMT_QLMT.Text = "Thêm";
            btnThemMT_QLMT.TextAlign = ContentAlignment.MiddleRight;
            btnThemMT_QLMT.UseVisualStyleBackColor = true;
            btnThemMT_QLMT.Click += btnThemMT_QLMT_Click;
            // 
            // btnLuuMT_QLMT
            // 
            btnLuuMT_QLMT.Anchor = AnchorStyles.Bottom;
            btnLuuMT_QLMT.Image = Properties.Resources.Save_icon_icons_com_73702;
            btnLuuMT_QLMT.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuuMT_QLMT.Location = new Point(877, 75);
            btnLuuMT_QLMT.Name = "btnLuuMT_QLMT";
            btnLuuMT_QLMT.Size = new Size(192, 43);
            btnLuuMT_QLMT.TabIndex = 0;
            btnLuuMT_QLMT.Text = "Lưu Vào File";
            btnLuuMT_QLMT.TextAlign = ContentAlignment.MiddleRight;
            btnLuuMT_QLMT.UseVisualStyleBackColor = true;
            btnLuuMT_QLMT.Click += btnLuuMT_QLMT_Click;
            // 
            // btnDanhSachMT
            // 
            btnDanhSachMT.Anchor = AnchorStyles.Top;
            btnDanhSachMT.Location = new Point(14, 44);
            btnDanhSachMT.Name = "btnDanhSachMT";
            btnDanhSachMT.Size = new Size(192, 43);
            btnDanhSachMT.TabIndex = 1;
            btnDanhSachMT.Text = "Danh Sách MT";
            btnDanhSachMT.UseVisualStyleBackColor = true;
            btnDanhSachMT.Click += btnDanhSachSV_Click;
            // 
            // btnLoadDS_QLM
            // 
            btnLoadDS_QLM.Anchor = AnchorStyles.Top;
            btnLoadDS_QLM.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnLoadDS_QLM.Image = Properties.Resources.sync_synchronization_loading_update_reload_icon_190615;
            btnLoadDS_QLM.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoadDS_QLM.Location = new Point(877, 26);
            btnLoadDS_QLM.Name = "btnLoadDS_QLM";
            btnLoadDS_QLM.Size = new Size(192, 43);
            btnLoadDS_QLM.TabIndex = 5;
            btnLoadDS_QLM.Text = "Load Danh Sách";
            btnLoadDS_QLM.TextAlign = ContentAlignment.MiddleRight;
            btnLoadDS_QLM.UseVisualStyleBackColor = true;
            btnLoadDS_QLM.Click += btnLoadDS_QLM_Click;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top;
            groupBox2.Controls.Add(btnLuuMT_QLMT);
            groupBox2.Controls.Add(btnLoadDS_QLM);
            groupBox2.Controls.Add(btnDanhSachMT);
            groupBox2.Controls.Add(btnXoaMT_QLMT);
            groupBox2.Controls.Add(btnThemMT_QLMT);
            groupBox2.Controls.Add(btnSuaMT_QLMT);
            groupBox2.Location = new Point(21, 320);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1103, 156);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label21);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtSLCoSan);
            groupBox1.Controls.Add(txtSLBaoDuong);
            groupBox1.Controls.Add(txtSLTrongKho);
            groupBox1.Location = new Point(785, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(353, 266);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thống Kê";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(25, 125);
            label9.Name = "label9";
            label9.Size = new Size(142, 20);
            label9.TabIndex = 0;
            label9.Text = "Tổng SL Bảo Dưỡng";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(25, 73);
            label21.Name = "label21";
            label21.Size = new Size(112, 20);
            label21.TabIndex = 0;
            label21.Text = "Tổng SL Có Sẵn";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(25, 28);
            label8.Name = "label8";
            label8.Size = new Size(110, 20);
            label8.TabIndex = 0;
            label8.Text = "Tổng Số Lượng";
            // 
            // txtSLCoSan
            // 
            txtSLCoSan.Location = new Point(178, 67);
            txtSLCoSan.Name = "txtSLCoSan";
            txtSLCoSan.Size = new Size(102, 27);
            txtSLCoSan.TabIndex = 0;
            // 
            // txtSLBaoDuong
            // 
            txtSLBaoDuong.Location = new Point(178, 118);
            txtSLBaoDuong.Name = "txtSLBaoDuong";
            txtSLBaoDuong.Size = new Size(102, 27);
            txtSLBaoDuong.TabIndex = 0;
            // 
            // txtSLTrongKho
            // 
            txtSLTrongKho.Location = new Point(178, 21);
            txtSLTrongKho.Name = "txtSLTrongKho";
            txtSLTrongKho.Size = new Size(102, 27);
            txtSLTrongKho.TabIndex = 0;
            // 
            // gbThongTInMT
            // 
            gbThongTInMT.Anchor = AnchorStyles.Top;
            gbThongTInMT.BackgroundImageLayout = ImageLayout.Zoom;
            gbThongTInMT.Controls.Add(txtSoLuong_QLMT);
            gbThongTInMT.Controls.Add(label6);
            gbThongTInMT.Controls.Add(cbTInhTrang_QLMT);
            gbThongTInMT.Controls.Add(txtLoaiMT_QLMT);
            gbThongTInMT.Controls.Add(txtTenMT_QLMT);
            gbThongTInMT.Controls.Add(txtMaMT_QLMT);
            gbThongTInMT.Controls.Add(label4);
            gbThongTInMT.Controls.Add(label3);
            gbThongTInMT.Controls.Add(label2);
            gbThongTInMT.Controls.Add(label1);
            gbThongTInMT.Location = new Point(353, 25);
            gbThongTInMT.Name = "gbThongTInMT";
            gbThongTInMT.Size = new Size(412, 266);
            gbThongTInMT.TabIndex = 2;
            gbThongTInMT.TabStop = false;
            gbThongTInMT.Text = "Thông Tin Máy Tính";
            // 
            // txtSoLuong_QLMT
            // 
            txtSoLuong_QLMT.Location = new Point(147, 145);
            txtSoLuong_QLMT.Name = "txtSoLuong_QLMT";
            txtSoLuong_QLMT.Size = new Size(243, 27);
            txtSoLuong_QLMT.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 152);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 0;
            label6.Text = "Số Lượng MT";
            // 
            // cbTInhTrang_QLMT
            // 
            cbTInhTrang_QLMT.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTInhTrang_QLMT.FormattingEnabled = true;
            cbTInhTrang_QLMT.Items.AddRange(new object[] { "Có Sẵn", "Bảo Dưỡng" });
            cbTInhTrang_QLMT.Location = new Point(147, 195);
            cbTInhTrang_QLMT.Name = "cbTInhTrang_QLMT";
            cbTInhTrang_QLMT.Size = new Size(151, 28);
            cbTInhTrang_QLMT.TabIndex = 5;
            // 
            // txtLoaiMT_QLMT
            // 
            txtLoaiMT_QLMT.Location = new Point(147, 104);
            txtLoaiMT_QLMT.Name = "txtLoaiMT_QLMT";
            txtLoaiMT_QLMT.Size = new Size(243, 27);
            txtLoaiMT_QLMT.TabIndex = 3;
            // 
            // txtTenMT_QLMT
            // 
            txtTenMT_QLMT.Location = new Point(147, 64);
            txtTenMT_QLMT.Name = "txtTenMT_QLMT";
            txtTenMT_QLMT.Size = new Size(243, 27);
            txtTenMT_QLMT.TabIndex = 2;
            // 
            // txtMaMT_QLMT
            // 
            txtMaMT_QLMT.Location = new Point(147, 27);
            txtMaMT_QLMT.Name = "txtMaMT_QLMT";
            txtMaMT_QLMT.Size = new Size(243, 27);
            txtMaMT_QLMT.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 111);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 0;
            label4.Text = "Loại Máy Tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 203);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 0;
            label3.Text = "Trạng Thái";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 71);
            label2.Name = "label2";
            label2.Size = new Size(96, 20);
            label2.TabIndex = 0;
            label2.Text = "Tên Máy Tính";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 34);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã Máy Tính";
            // 
            // gbTimKiemMT
            // 
            gbTimKiemMT.Anchor = AnchorStyles.Top;
            gbTimKiemMT.Controls.Add(txtTimKiemMT_QLMT);
            gbTimKiemMT.Controls.Add(label5);
            gbTimKiemMT.Location = new Point(18, 25);
            gbTimKiemMT.Name = "gbTimKiemMT";
            gbTimKiemMT.Size = new Size(315, 266);
            gbTimKiemMT.TabIndex = 1;
            gbTimKiemMT.TabStop = false;
            gbTimKiemMT.Text = "Tìm Kiếm";
            // 
            // txtTimKiemMT_QLMT
            // 
            txtTimKiemMT_QLMT.Location = new Point(139, 108);
            txtTimKiemMT_QLMT.Name = "txtTimKiemMT_QLMT";
            txtTimKiemMT_QLMT.Size = new Size(149, 27);
            txtTimKiemMT_QLMT.TabIndex = 1;
            txtTimKiemMT_QLMT.TextChanged += txtTimKiemMT_QLMT_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 111);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 0;
            label5.Text = "Tìm Kiếm";
            // 
            // frmComputercs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1168, 895);
            Controls.Add(groupBox1);
            Controls.Add(gbThongTInMT);
            Controls.Add(groupBox2);
            Controls.Add(gbTimKiemMT);
            Controls.Add(gbDanhSachMT);
            Name = "frmComputercs";
            Text = "Danh Sách Quản Lý Máy Tính";
            WindowState = FormWindowState.Maximized;
            gbDanhSachMT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvComputer_QLMT).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbThongTInMT.ResumeLayout(false);
            gbThongTInMT.PerformLayout();
            gbTimKiemMT.ResumeLayout(false);
            gbTimKiemMT.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox gbDanhSachMT;
        private DataGridView dgvComputer_QLMT;
        private Button btnXoaMT_QLMT;
        private Button btnSuaMT_QLMT;
        private Button btnThemMT_QLMT;
        private Button btnLuuMT_QLMT;
        private Button btnDanhSachMT;
        private DataGridViewTextBoxColumn MaMT;
        private DataGridViewTextBoxColumn TenMT;
        private DataGridViewTextBoxColumn LoaiMT;
        private DataGridViewComboBoxColumn TrangThai;
        private DataGridViewTextBoxColumn SoLuong;
        private Button btnLoadDS_QLM;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
        private Label label9;
        private Label label21;
        private Label label8;
        private TextBox txtSLCoSan;
        private TextBox txtSLBaoDuong;
        private TextBox txtSLTrongKho;
        private GroupBox gbThongTInMT;
        private TextBox txtSoLuong_QLMT;
        private Label label6;
        private ComboBox cbTInhTrang_QLMT;
        private TextBox txtLoaiMT_QLMT;
        private TextBox txtTenMT_QLMT;
        private TextBox txtMaMT_QLMT;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox gbTimKiemMT;
        private TextBox txtTimKiemMT_QLMT;
        private Label label5;
    }
}