namespace QuanLyMayTinh
{
    partial class frmStudent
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStudent));
            gbTimKiem = new GroupBox();
            txtTimKiemSV_QLSV = new TextBox();
            label1 = new Label();
            gbThongTinSV = new GroupBox();
            dtpkNgaySInh_QLSV = new DateTimePicker();
            label7 = new Label();
            txtMaSV_QLSV = new TextBox();
            txtTenSV_QLSV = new TextBox();
            txtDienThoaiSV_QLSV = new TextBox();
            cbNganh_QLSV = new ComboBox();
            cbGioiTinh_QLSV = new ComboBox();
            label4 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            dgvStudent_QLSV = new DataGridView();
            MaSV = new DataGridViewTextBoxColumn();
            TenSV = new DataGridViewTextBoxColumn();
            cGioiTinh = new DataGridViewComboBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            Nganh = new DataGridViewComboBoxColumn();
            btnLuu_QLSV = new Button();
            btnThem_QLSV = new Button();
            btnSua_QLSV = new Button();
            btnXoa_QLSV = new Button();
            btnDanhSachSV = new Button();
            btnLoadDS_QLSV = new Button();
            groupBox1 = new GroupBox();
            gbTimKiem.SuspendLayout();
            gbThongTinSV.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudent_QLSV).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbTimKiem
            // 
            gbTimKiem.Anchor = AnchorStyles.Top;
            gbTimKiem.Controls.Add(txtTimKiemSV_QLSV);
            gbTimKiem.Controls.Add(label1);
            gbTimKiem.Location = new Point(29, 29);
            gbTimKiem.Name = "gbTimKiem";
            gbTimKiem.Size = new Size(390, 217);
            gbTimKiem.TabIndex = 0;
            gbTimKiem.TabStop = false;
            gbTimKiem.Text = "Tìm Kiếm";
            // 
            // txtTimKiemSV_QLSV
            // 
            txtTimKiemSV_QLSV.Location = new Point(147, 89);
            txtTimKiemSV_QLSV.Name = "txtTimKiemSV_QLSV";
            txtTimKiemSV_QLSV.Size = new Size(218, 27);
            txtTimKiemSV_QLSV.TabIndex = 2;
            txtTimKiemSV_QLSV.TextChanged += txtTimKiemSV_QLSV_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 96);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm Kiếm";
            // 
            // gbThongTinSV
            // 
            gbThongTinSV.Anchor = AnchorStyles.Top;
            gbThongTinSV.Controls.Add(dtpkNgaySInh_QLSV);
            gbThongTinSV.Controls.Add(label7);
            gbThongTinSV.Controls.Add(txtMaSV_QLSV);
            gbThongTinSV.Controls.Add(txtTenSV_QLSV);
            gbThongTinSV.Controls.Add(txtDienThoaiSV_QLSV);
            gbThongTinSV.Controls.Add(cbNganh_QLSV);
            gbThongTinSV.Controls.Add(cbGioiTinh_QLSV);
            gbThongTinSV.Controls.Add(label4);
            gbThongTinSV.Controls.Add(label6);
            gbThongTinSV.Controls.Add(label5);
            gbThongTinSV.Controls.Add(label3);
            gbThongTinSV.Controls.Add(label2);
            gbThongTinSV.Location = new Point(447, 29);
            gbThongTinSV.Name = "gbThongTinSV";
            gbThongTinSV.Size = new Size(737, 217);
            gbThongTinSV.TabIndex = 0;
            gbThongTinSV.TabStop = false;
            gbThongTinSV.Text = "Thông Tin Sinh Viên";
            // 
            // dtpkNgaySInh_QLSV
            // 
            dtpkNgaySInh_QLSV.CustomFormat = "dd/MM/yyyy";
            dtpkNgaySInh_QLSV.Format = DateTimePickerFormat.Custom;
            dtpkNgaySInh_QLSV.Location = new Point(517, 104);
            dtpkNgaySInh_QLSV.Name = "dtpkNgaySInh_QLSV";
            dtpkNgaySInh_QLSV.Size = new Size(165, 27);
            dtpkNgaySInh_QLSV.TabIndex = 4;
            dtpkNgaySInh_QLSV.Value = new DateTime(2023, 10, 21, 0, 0, 0, 0);
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(373, 171);
            label7.Name = "label7";
            label7.Size = new Size(53, 20);
            label7.TabIndex = 3;
            label7.Text = "Ngành";
            // 
            // txtMaSV_QLSV
            // 
            txtMaSV_QLSV.Location = new Point(121, 42);
            txtMaSV_QLSV.Name = "txtMaSV_QLSV";
            txtMaSV_QLSV.Size = new Size(165, 27);
            txtMaSV_QLSV.TabIndex = 2;
            // 
            // txtTenSV_QLSV
            // 
            txtTenSV_QLSV.Location = new Point(517, 49);
            txtTenSV_QLSV.Name = "txtTenSV_QLSV";
            txtTenSV_QLSV.Size = new Size(165, 27);
            txtTenSV_QLSV.TabIndex = 2;
            // 
            // txtDienThoaiSV_QLSV
            // 
            txtDienThoaiSV_QLSV.Location = new Point(121, 89);
            txtDienThoaiSV_QLSV.Name = "txtDienThoaiSV_QLSV";
            txtDienThoaiSV_QLSV.Size = new Size(165, 27);
            txtDienThoaiSV_QLSV.TabIndex = 2;
            // 
            // cbNganh_QLSV
            // 
            cbNganh_QLSV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNganh_QLSV.FormattingEnabled = true;
            cbNganh_QLSV.Items.AddRange(new object[] { "Công nghệ thông tin", "Công nghệ ô tô", "Công nghệ thực phẩm", "Ngôn ngữ Anh", "Kỹ thuật điện tử", "Tài chính ngân hàng", "Quản trị kinh doanh" });
            cbNganh_QLSV.Location = new Point(442, 163);
            cbNganh_QLSV.Name = "cbNganh_QLSV";
            cbNganh_QLSV.Size = new Size(240, 28);
            cbNganh_QLSV.TabIndex = 1;
            // 
            // cbGioiTinh_QLSV
            // 
            cbGioiTinh_QLSV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinh_QLSV.FormattingEnabled = true;
            cbGioiTinh_QLSV.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cbGioiTinh_QLSV.Location = new Point(121, 149);
            cbGioiTinh_QLSV.Name = "cbGioiTinh_QLSV";
            cbGioiTinh_QLSV.Size = new Size(129, 28);
            cbGioiTinh_QLSV.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 157);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 0;
            label4.Text = "Giới Tính";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(424, 111);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 0;
            label6.Text = "Ngày Sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 96);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 0;
            label5.Text = "Điện Thoại";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(424, 53);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 0;
            label3.Text = "Tên SV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 49);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 0;
            label2.Text = "Mã SV";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(dgvStudent_QLSV);
            groupBox3.Location = new Point(29, 460);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1152, 534);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh Sách Sinh Viên";
            // 
            // dgvStudent_QLSV
            // 
            dgvStudent_QLSV.AllowUserToAddRows = false;
            dgvStudent_QLSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudent_QLSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent_QLSV.Columns.AddRange(new DataGridViewColumn[] { MaSV, TenSV, cGioiTinh, NgaySinh, DienThoai, Nganh });
            dgvStudent_QLSV.Dock = DockStyle.Fill;
            dgvStudent_QLSV.Location = new Point(3, 23);
            dgvStudent_QLSV.Name = "dgvStudent_QLSV";
            dgvStudent_QLSV.ReadOnly = true;
            dgvStudent_QLSV.RowHeadersWidth = 51;
            dgvStudent_QLSV.RowTemplate.Height = 29;
            dgvStudent_QLSV.Size = new Size(1146, 508);
            dgvStudent_QLSV.TabIndex = 1;
            dgvStudent_QLSV.CellValueChanged += dgvStudent_QLSV_CellValueChanged;
            // 
            // MaSV
            // 
            MaSV.DataPropertyName = "MaSV";
            MaSV.HeaderText = "Mã Sinh Viên";
            MaSV.MinimumWidth = 6;
            MaSV.Name = "MaSV";
            MaSV.ReadOnly = true;
            // 
            // TenSV
            // 
            TenSV.DataPropertyName = "TenSV";
            TenSV.HeaderText = "Tên Sinh Viên";
            TenSV.MinimumWidth = 6;
            TenSV.Name = "TenSV";
            TenSV.ReadOnly = true;
            // 
            // cGioiTinh
            // 
            cGioiTinh.DataPropertyName = "GioiTinh";
            cGioiTinh.HeaderText = "Giới Tính";
            cGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cGioiTinh.MinimumWidth = 6;
            cGioiTinh.Name = "cGioiTinh";
            cGioiTinh.ReadOnly = true;
            cGioiTinh.Resizable = DataGridViewTriState.True;
            cGioiTinh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày Sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            NgaySinh.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Điện Thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // Nganh
            // 
            Nganh.DataPropertyName = "Nganh";
            Nganh.HeaderText = "Ngành";
            Nganh.Items.AddRange(new object[] { "Công nghệ thông tin", "Công nghệ ô tô", "Công nghệ thực phẩm", "Ngôn ngữ Anh", "Kỹ thuật điện tử", "Tài chính ngân hàng", "Quản trị kinh doanh" });
            Nganh.MinimumWidth = 6;
            Nganh.Name = "Nganh";
            Nganh.ReadOnly = true;
            Nganh.Resizable = DataGridViewTriState.True;
            Nganh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnLuu_QLSV
            // 
            btnLuu_QLSV.Image = Properties.Resources.Save_icon_icons_com_73702;
            btnLuu_QLSV.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu_QLSV.Location = new Point(978, 56);
            btnLuu_QLSV.Name = "btnLuu_QLSV";
            btnLuu_QLSV.Size = new Size(135, 40);
            btnLuu_QLSV.TabIndex = 2;
            btnLuu_QLSV.Text = "Lưu Vào File";
            btnLuu_QLSV.TextAlign = ContentAlignment.MiddleRight;
            btnLuu_QLSV.UseVisualStyleBackColor = true;
            btnLuu_QLSV.Click += btnLuu_QLSV_Click;
            // 
            // btnThem_QLSV
            // 
            btnThem_QLSV.AutoEllipsis = true;
            btnThem_QLSV.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            btnThem_QLSV.Image = (Image)resources.GetObject("btnThem_QLSV.Image");
            btnThem_QLSV.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem_QLSV.Location = new Point(187, 57);
            btnThem_QLSV.Name = "btnThem_QLSV";
            btnThem_QLSV.Size = new Size(136, 40);
            btnThem_QLSV.TabIndex = 2;
            btnThem_QLSV.Text = "Thêm";
            btnThem_QLSV.TextAlign = ContentAlignment.MiddleRight;
            btnThem_QLSV.UseVisualStyleBackColor = true;
            btnThem_QLSV.Click += btnThem_Click;
            // 
            // btnSua_QLSV
            // 
            btnSua_QLSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            btnSua_QLSV.Image = Properties.Resources.edit_modify_icon_icons_com_72390;
            btnSua_QLSV.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua_QLSV.Location = new Point(361, 56);
            btnSua_QLSV.Name = "btnSua_QLSV";
            btnSua_QLSV.Size = new Size(136, 40);
            btnSua_QLSV.TabIndex = 2;
            btnSua_QLSV.Text = "Sửa";
            btnSua_QLSV.TextAlign = ContentAlignment.MiddleRight;
            btnSua_QLSV.UseVisualStyleBackColor = true;
            btnSua_QLSV.Click += btnSua_QLSV_Click;
            // 
            // btnXoa_QLSV
            // 
            btnXoa_QLSV.Image = Properties.Resources.trash_full_recycle_delete_delete_9751;
            btnXoa_QLSV.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa_QLSV.Location = new Point(548, 56);
            btnXoa_QLSV.Name = "btnXoa_QLSV";
            btnXoa_QLSV.Size = new Size(136, 40);
            btnXoa_QLSV.TabIndex = 2;
            btnXoa_QLSV.Text = "Xoá";
            btnXoa_QLSV.TextAlign = ContentAlignment.MiddleRight;
            btnXoa_QLSV.UseVisualStyleBackColor = true;
            btnXoa_QLSV.Click += btnXoa_QLSV_Click;
            // 
            // btnDanhSachSV
            // 
            btnDanhSachSV.Location = new Point(8, 57);
            btnDanhSachSV.Name = "btnDanhSachSV";
            btnDanhSachSV.Size = new Size(136, 40);
            btnDanhSachSV.TabIndex = 3;
            btnDanhSachSV.Text = "Danh Sách SV";
            btnDanhSachSV.UseVisualStyleBackColor = true;
            btnDanhSachSV.Click += btnDanhSachSV_Click;
            // 
            // btnLoadDS_QLSV
            // 
            btnLoadDS_QLSV.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnLoadDS_QLSV.Image = Properties.Resources.sync_synchronization_loading_update_reload_icon_190615;
            btnLoadDS_QLSV.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoadDS_QLSV.Location = new Point(771, 56);
            btnLoadDS_QLSV.Name = "btnLoadDS_QLSV";
            btnLoadDS_QLSV.Size = new Size(158, 40);
            btnLoadDS_QLSV.TabIndex = 9;
            btnLoadDS_QLSV.Text = "Load Danh Sách";
            btnLoadDS_QLSV.TextAlign = ContentAlignment.MiddleRight;
            btnLoadDS_QLSV.UseVisualStyleBackColor = true;
            btnLoadDS_QLSV.Click += btnLoadDS_QLSV_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.Controls.Add(btnDanhSachSV);
            groupBox1.Controls.Add(btnThem_QLSV);
            groupBox1.Controls.Add(btnSua_QLSV);
            groupBox1.Controls.Add(btnXoa_QLSV);
            groupBox1.Controls.Add(btnLoadDS_QLSV);
            groupBox1.Controls.Add(btnLuu_QLSV);
            groupBox1.Location = new Point(29, 287);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1152, 125);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chức Năng";
            // 
            // frmStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1034);
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            Controls.Add(gbThongTinSV);
            Controls.Add(gbTimKiem);
            Name = "frmStudent";
            Text = "Quản Lý Sinh Viên";
            gbTimKiem.ResumeLayout(false);
            gbTimKiem.PerformLayout();
            gbThongTinSV.ResumeLayout(false);
            gbThongTinSV.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudent_QLSV).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbTimKiem;
        private GroupBox gbThongTinSV;
        private GroupBox groupBox3;
        private Button btnLuu_QLSV;
        private Button btnThem_QLSV;
        private Button btnSua_QLSV;
        private Button btnXoa_QLSV;
        private Label label1;
        private TextBox txtTimKiemSV_QLSV;
        private Label label2;
        private Label label3;
        private Label label6;
        private Label label5;
        private ComboBox cbGioiTinh_QLSV;
        private Label label4;
        private Label label7;
        private TextBox txtMaSV_QLSV;
        private TextBox txtTenSV_QLSV;
        private TextBox txtDienThoaiSV_QLSV;
        private ComboBox cbNganh_QLSV;
        private DateTimePicker dtpkNgaySInh_QLSV;
        private Button btnDanhSachSV;
        private Button btnLoadDS_QLSV;
        private DataGridView dgvStudent_QLSV;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn MaSV;
        private DataGridViewTextBoxColumn TenSV;
        private DataGridViewComboBoxColumn cGioiTinh;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewComboBoxColumn Nganh;
    }
}