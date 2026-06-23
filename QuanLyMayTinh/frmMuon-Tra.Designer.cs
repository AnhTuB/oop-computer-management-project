namespace QuanLyMayTinh
{
    partial class frmMuon_Tra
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMuon_Tra));
            cQLMMT = new TabPage();
            groupBox1 = new GroupBox();
            dtpkXacNhanTra = new DateTimePicker();
            label18 = new Label();
            btnXacNhanTra = new Button();
            btnLuuMT_QLMT = new Button();
            gbDanhSachMuon = new GroupBox();
            dgvDanhSachMuon_QLM = new DataGridView();
            MaPhieu = new DataGridViewTextBoxColumn();
            MaSV = new DataGridViewTextBoxColumn();
            MaMT = new DataGridViewTextBoxColumn();
            TenSV = new DataGridViewTextBoxColumn();
            NgayMuon = new DataGridViewTextBoxColumn();
            NgayTra = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            gbThucHienChoMuon = new GroupBox();
            dtpkNgayTra_QLM = new DateTimePicker();
            dtpkNgayMuon_QLM = new DateTimePicker();
            txtMaMT_ChoMuon = new TextBox();
            txtStudentID_QLM = new TextBox();
            btnMuon_QLM = new Button();
            txtMaPhieu_QLM = new TextBox();
            label9 = new Label();
            txtStudentName_QLM = new TextBox();
            label8 = new Label();
            label12 = new Label();
            label11 = new Label();
            label7 = new Label();
            label10 = new Label();
            gbThongTinSV = new GroupBox();
            dtpkNgaySInh_TTQLM = new DateTimePicker();
            label1 = new Label();
            txtMaSV_TTQLM = new TextBox();
            txtTenSV_TTQLM = new TextBox();
            txtDienThoaiSV_TTQLM = new TextBox();
            cbNganh_TTQLM = new ComboBox();
            cbGioiTinh_TTQLM = new ComboBox();
            label2 = new Label();
            label16 = new Label();
            label17 = new Label();
            label19 = new Label();
            label20 = new Label();
            gbThongTinMT = new GroupBox();
            txtLoaiMT_TTQLM = new TextBox();
            txtSoLuongMT_TTQLM = new TextBox();
            txtTenMT_TTQLM = new TextBox();
            txtMaMT_TTQLM = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnLoadDS_QLM = new Button();
            tbcQuanLyTraMT = new TabControl();
            cQLTMT = new TabPage();
            btnLuu_LST = new Button();
            txtTimKiemLST = new TextBox();
            btnLamMoi_LST = new Button();
            label14 = new Label();
            label13 = new Label();
            dgvLichSuMuon = new DataGridView();
            cMP = new DataGridViewTextBoxColumn();
            cMSV = new DataGridViewTextBoxColumn();
            cMMT = new DataGridViewTextBoxColumn();
            cTSV = new DataGridViewTextBoxColumn();
            cSL = new DataGridViewTextBoxColumn();
            cNM = new DataGridViewTextBoxColumn();
            cNgayTra = new DataGridViewTextBoxColumn();
            cNgayThucTra = new DataGridViewTextBoxColumn();
            cDaTra = new DataGridViewCheckBoxColumn();
            btnLoadDS_LST = new Button();
            cQLMMT.SuspendLayout();
            groupBox1.SuspendLayout();
            gbDanhSachMuon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMuon_QLM).BeginInit();
            gbThucHienChoMuon.SuspendLayout();
            gbThongTinSV.SuspendLayout();
            gbThongTinMT.SuspendLayout();
            tbcQuanLyTraMT.SuspendLayout();
            cQLTMT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuMuon).BeginInit();
            SuspendLayout();
            // 
            // cQLMMT
            // 
            cQLMMT.Controls.Add(groupBox1);
            cQLMMT.Controls.Add(btnLuuMT_QLMT);
            cQLMMT.Controls.Add(gbDanhSachMuon);
            cQLMMT.Controls.Add(gbThucHienChoMuon);
            cQLMMT.Controls.Add(gbThongTinSV);
            cQLMMT.Controls.Add(gbThongTinMT);
            cQLMMT.Controls.Add(btnLoadDS_QLM);
            cQLMMT.Location = new Point(4, 29);
            cQLMMT.Name = "cQLMMT";
            cQLMMT.Padding = new Padding(3);
            cQLMMT.Size = new Size(1478, 953);
            cQLMMT.TabIndex = 0;
            cQLMMT.Text = "Quản Lý Mượn Máy Tính";
            cQLMMT.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.Controls.Add(dtpkXacNhanTra);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(btnXacNhanTra);
            groupBox1.Location = new Point(966, 269);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 241);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thực Hiện Trả Máy Tính";
            // 
            // dtpkXacNhanTra
            // 
            dtpkXacNhanTra.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpkXacNhanTra.Format = DateTimePickerFormat.Custom;
            dtpkXacNhanTra.Location = new Point(135, 42);
            dtpkXacNhanTra.Name = "dtpkXacNhanTra";
            dtpkXacNhanTra.Size = new Size(166, 27);
            dtpkXacNhanTra.TabIndex = 4;
            dtpkXacNhanTra.Value = new DateTime(2023, 10, 21, 0, 0, 0, 0);
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(37, 49);
            label18.Name = "label18";
            label18.Size = new Size(68, 20);
            label18.TabIndex = 10;
            label18.Text = "Ngày Trả";
            // 
            // btnXacNhanTra
            // 
            btnXacNhanTra.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnXacNhanTra.ImageAlign = ContentAlignment.MiddleLeft;
            btnXacNhanTra.Location = new Point(88, 121);
            btnXacNhanTra.Name = "btnXacNhanTra";
            btnXacNhanTra.Size = new Size(196, 40);
            btnXacNhanTra.TabIndex = 9;
            btnXacNhanTra.Text = "Xác Nhận Đã Trả";
            btnXacNhanTra.UseVisualStyleBackColor = true;
            btnXacNhanTra.Click += btnXacNhanTra_Click;
            // 
            // btnLuuMT_QLMT
            // 
            btnLuuMT_QLMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuuMT_QLMT.Image = Properties.Resources.Save_icon_icons_com_73702;
            btnLuuMT_QLMT.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuuMT_QLMT.Location = new Point(93, 522);
            btnLuuMT_QLMT.Name = "btnLuuMT_QLMT";
            btnLuuMT_QLMT.Size = new Size(135, 40);
            btnLuuMT_QLMT.TabIndex = 8;
            btnLuuMT_QLMT.Text = "Lưu Vào File";
            btnLuuMT_QLMT.TextAlign = ContentAlignment.MiddleRight;
            btnLuuMT_QLMT.UseVisualStyleBackColor = true;
            btnLuuMT_QLMT.Click += btnLuuMT_QLMT_Click;
            // 
            // gbDanhSachMuon
            // 
            gbDanhSachMuon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbDanhSachMuon.Controls.Add(dgvDanhSachMuon_QLM);
            gbDanhSachMuon.Location = new Point(98, 572);
            gbDanhSachMuon.Name = "gbDanhSachMuon";
            gbDanhSachMuon.Size = new Size(1235, 366);
            gbDanhSachMuon.TabIndex = 3;
            gbDanhSachMuon.TabStop = false;
            gbDanhSachMuon.Text = "Danh Sách Mượn";
            // 
            // dgvDanhSachMuon_QLM
            // 
            dgvDanhSachMuon_QLM.AllowUserToAddRows = false;
            dgvDanhSachMuon_QLM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachMuon_QLM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachMuon_QLM.Columns.AddRange(new DataGridViewColumn[] { MaPhieu, MaSV, MaMT, TenSV, NgayMuon, NgayTra, SoLuong });
            dgvDanhSachMuon_QLM.Dock = DockStyle.Fill;
            dgvDanhSachMuon_QLM.Location = new Point(3, 23);
            dgvDanhSachMuon_QLM.Name = "dgvDanhSachMuon_QLM";
            dgvDanhSachMuon_QLM.RowHeadersWidth = 51;
            dgvDanhSachMuon_QLM.RowTemplate.Height = 29;
            dgvDanhSachMuon_QLM.Size = new Size(1229, 340);
            dgvDanhSachMuon_QLM.TabIndex = 0;
            // 
            // MaPhieu
            // 
            MaPhieu.DataPropertyName = "MaPhieu";
            MaPhieu.HeaderText = "Mã Phiếu";
            MaPhieu.MinimumWidth = 6;
            MaPhieu.Name = "MaPhieu";
            // 
            // MaSV
            // 
            MaSV.DataPropertyName = "MaSV";
            MaSV.HeaderText = "Mã Sinh Viên";
            MaSV.MinimumWidth = 6;
            MaSV.Name = "MaSV";
            // 
            // MaMT
            // 
            MaMT.DataPropertyName = "MaMT";
            MaMT.HeaderText = "Mã Máy Tính";
            MaMT.MinimumWidth = 6;
            MaMT.Name = "MaMT";
            // 
            // TenSV
            // 
            TenSV.DataPropertyName = "TenSV";
            TenSV.HeaderText = "Tên Sinh Viên";
            TenSV.MinimumWidth = 6;
            TenSV.Name = "TenSV";
            // 
            // NgayMuon
            // 
            NgayMuon.DataPropertyName = "NgayMuon";
            NgayMuon.HeaderText = "Ngày Mượn";
            NgayMuon.MinimumWidth = 6;
            NgayMuon.Name = "NgayMuon";
            // 
            // NgayTra
            // 
            NgayTra.DataPropertyName = "NgayTra";
            NgayTra.HeaderText = "Ngày Trả";
            NgayTra.MinimumWidth = 6;
            NgayTra.Name = "NgayTra";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số Lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // gbThucHienChoMuon
            // 
            gbThucHienChoMuon.Anchor = AnchorStyles.Top;
            gbThucHienChoMuon.Controls.Add(dtpkNgayTra_QLM);
            gbThucHienChoMuon.Controls.Add(dtpkNgayMuon_QLM);
            gbThucHienChoMuon.Controls.Add(txtMaMT_ChoMuon);
            gbThucHienChoMuon.Controls.Add(txtStudentID_QLM);
            gbThucHienChoMuon.Controls.Add(btnMuon_QLM);
            gbThucHienChoMuon.Controls.Add(txtMaPhieu_QLM);
            gbThucHienChoMuon.Controls.Add(label9);
            gbThucHienChoMuon.Controls.Add(txtStudentName_QLM);
            gbThucHienChoMuon.Controls.Add(label8);
            gbThucHienChoMuon.Controls.Add(label12);
            gbThucHienChoMuon.Controls.Add(label11);
            gbThucHienChoMuon.Controls.Add(label7);
            gbThucHienChoMuon.Controls.Add(label10);
            gbThucHienChoMuon.Location = new Point(93, 269);
            gbThucHienChoMuon.Name = "gbThucHienChoMuon";
            gbThucHienChoMuon.Size = new Size(842, 241);
            gbThucHienChoMuon.TabIndex = 2;
            gbThucHienChoMuon.TabStop = false;
            gbThucHienChoMuon.Text = "Thực Hiện Cho Mượn Máy Tính";
            // 
            // dtpkNgayTra_QLM
            // 
            dtpkNgayTra_QLM.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpkNgayTra_QLM.Format = DateTimePickerFormat.Custom;
            dtpkNgayTra_QLM.Location = new Point(566, 79);
            dtpkNgayTra_QLM.Name = "dtpkNgayTra_QLM";
            dtpkNgayTra_QLM.Size = new Size(171, 27);
            dtpkNgayTra_QLM.TabIndex = 2;
            dtpkNgayTra_QLM.Value = new DateTime(2023, 10, 21, 0, 0, 0, 0);
            // 
            // dtpkNgayMuon_QLM
            // 
            dtpkNgayMuon_QLM.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpkNgayMuon_QLM.Format = DateTimePickerFormat.Custom;
            dtpkNgayMuon_QLM.Location = new Point(566, 30);
            dtpkNgayMuon_QLM.Name = "dtpkNgayMuon_QLM";
            dtpkNgayMuon_QLM.Size = new Size(171, 27);
            dtpkNgayMuon_QLM.TabIndex = 2;
            dtpkNgayMuon_QLM.Value = new DateTime(2023, 10, 21, 0, 0, 0, 0);
            // 
            // txtMaMT_ChoMuon
            // 
            txtMaMT_ChoMuon.Location = new Point(159, 80);
            txtMaMT_ChoMuon.Name = "txtMaMT_ChoMuon";
            txtMaMT_ChoMuon.Size = new Size(157, 27);
            txtMaMT_ChoMuon.TabIndex = 1;
            txtMaMT_ChoMuon.TextChanged += txtMaMT_ChoMuon_TextChanged;
            // 
            // txtStudentID_QLM
            // 
            txtStudentID_QLM.Location = new Point(159, 131);
            txtStudentID_QLM.Name = "txtStudentID_QLM";
            txtStudentID_QLM.Size = new Size(157, 27);
            txtStudentID_QLM.TabIndex = 1;
            txtStudentID_QLM.TextChanged += txtStudentID_QLM_TextChanged;
            // 
            // btnMuon_QLM
            // 
            btnMuon_QLM.AutoEllipsis = true;
            btnMuon_QLM.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnMuon_QLM.Image = (Image)resources.GetObject("btnMuon_QLM.Image");
            btnMuon_QLM.ImageAlign = ContentAlignment.MiddleLeft;
            btnMuon_QLM.Location = new Point(144, 185);
            btnMuon_QLM.Name = "btnMuon_QLM";
            btnMuon_QLM.Size = new Size(208, 40);
            btnMuon_QLM.TabIndex = 7;
            btnMuon_QLM.Text = "Đăng Ký Mượn";
            btnMuon_QLM.TextAlign = ContentAlignment.MiddleRight;
            btnMuon_QLM.UseVisualStyleBackColor = true;
            btnMuon_QLM.Click += btnMuon_QLM_Click;
            // 
            // txtMaPhieu_QLM
            // 
            txtMaPhieu_QLM.Location = new Point(159, 29);
            txtMaPhieu_QLM.Name = "txtMaPhieu_QLM";
            txtMaPhieu_QLM.Size = new Size(157, 27);
            txtMaPhieu_QLM.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(29, 83);
            label9.Name = "label9";
            label9.Size = new Size(94, 20);
            label9.TabIndex = 0;
            label9.Text = "Mã Máy Tính";
            // 
            // txtStudentName_QLM
            // 
            txtStudentName_QLM.Location = new Point(566, 135);
            txtStudentName_QLM.Name = "txtStudentName_QLM";
            txtStudentName_QLM.Size = new Size(182, 27);
            txtStudentName_QLM.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(29, 141);
            label8.Name = "label8";
            label8.Size = new Size(95, 20);
            label8.TabIndex = 0;
            label8.Text = "Mã Sinh Viên";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(462, 83);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 0;
            label12.Text = "Ngày Hẹn Trả";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(462, 37);
            label11.Name = "label11";
            label11.Size = new Size(87, 20);
            label11.TabIndex = 0;
            label11.Text = "Ngày Mượn";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 34);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 0;
            label7.Text = "Mã Phiếu";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(461, 142);
            label10.Name = "label10";
            label10.Size = new Size(97, 20);
            label10.TabIndex = 0;
            label10.Text = "Tên Sinh Viên";
            // 
            // gbThongTinSV
            // 
            gbThongTinSV.Anchor = AnchorStyles.Top;
            gbThongTinSV.Controls.Add(dtpkNgaySInh_TTQLM);
            gbThongTinSV.Controls.Add(label1);
            gbThongTinSV.Controls.Add(txtMaSV_TTQLM);
            gbThongTinSV.Controls.Add(txtTenSV_TTQLM);
            gbThongTinSV.Controls.Add(txtDienThoaiSV_TTQLM);
            gbThongTinSV.Controls.Add(cbNganh_TTQLM);
            gbThongTinSV.Controls.Add(cbGioiTinh_TTQLM);
            gbThongTinSV.Controls.Add(label2);
            gbThongTinSV.Controls.Add(label16);
            gbThongTinSV.Controls.Add(label17);
            gbThongTinSV.Controls.Add(label19);
            gbThongTinSV.Controls.Add(label20);
            gbThongTinSV.Location = new Point(448, 16);
            gbThongTinSV.Name = "gbThongTinSV";
            gbThongTinSV.Size = new Size(777, 238);
            gbThongTinSV.TabIndex = 2;
            gbThongTinSV.TabStop = false;
            gbThongTinSV.Text = "Thông Tin Sinh Viên";
            // 
            // dtpkNgaySInh_TTQLM
            // 
            dtpkNgaySInh_TTQLM.CustomFormat = "dd/MM/yyyy";
            dtpkNgaySInh_TTQLM.Format = DateTimePickerFormat.Custom;
            dtpkNgaySInh_TTQLM.Location = new Point(518, 105);
            dtpkNgaySInh_TTQLM.Name = "dtpkNgaySInh_TTQLM";
            dtpkNgaySInh_TTQLM.Size = new Size(165, 27);
            dtpkNgaySInh_TTQLM.TabIndex = 16;
            dtpkNgaySInh_TTQLM.Value = new DateTime(2023, 10, 21, 0, 0, 0, 0);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(423, 181);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 15;
            label1.Text = "Ngành";
            // 
            // txtMaSV_TTQLM
            // 
            txtMaSV_TTQLM.Location = new Point(122, 36);
            txtMaSV_TTQLM.Name = "txtMaSV_TTQLM";
            txtMaSV_TTQLM.Size = new Size(165, 27);
            txtMaSV_TTQLM.TabIndex = 12;
            txtMaSV_TTQLM.TextChanged += txtMaSV_TTQLM_TextChanged;
            // 
            // txtTenSV_TTQLM
            // 
            txtTenSV_TTQLM.Location = new Point(518, 36);
            txtTenSV_TTQLM.Name = "txtTenSV_TTQLM";
            txtTenSV_TTQLM.Size = new Size(165, 27);
            txtTenSV_TTQLM.TabIndex = 13;
            // 
            // txtDienThoaiSV_TTQLM
            // 
            txtDienThoaiSV_TTQLM.Location = new Point(122, 97);
            txtDienThoaiSV_TTQLM.Name = "txtDienThoaiSV_TTQLM";
            txtDienThoaiSV_TTQLM.Size = new Size(165, 27);
            txtDienThoaiSV_TTQLM.TabIndex = 14;
            // 
            // cbNganh_TTQLM
            // 
            cbNganh_TTQLM.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNganh_TTQLM.FormattingEnabled = true;
            cbNganh_TTQLM.Items.AddRange(new object[] { "Công nghệ thông tin", "Công nghệ ô tô", "Công nghệ thực phẩm", "Ngôn ngữ Anh", "Kỹ thuật điện tử", "Tài chính ngân hàng", "Quản trị kinh doanh" });
            cbNganh_TTQLM.Location = new Point(506, 173);
            cbNganh_TTQLM.Name = "cbNganh_TTQLM";
            cbNganh_TTQLM.Size = new Size(226, 28);
            cbNganh_TTQLM.TabIndex = 10;
            // 
            // cbGioiTinh_TTQLM
            // 
            cbGioiTinh_TTQLM.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinh_TTQLM.FormattingEnabled = true;
            cbGioiTinh_TTQLM.Items.AddRange(new object[] { "Nam", "Nữ ", "Khác" });
            cbGioiTinh_TTQLM.Location = new Point(122, 173);
            cbGioiTinh_TTQLM.Name = "cbGioiTinh_TTQLM";
            cbGioiTinh_TTQLM.Size = new Size(129, 28);
            cbGioiTinh_TTQLM.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 181);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 5;
            label2.Text = "Giới Tính";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(425, 112);
            label16.Name = "label16";
            label16.Size = new Size(76, 20);
            label16.TabIndex = 6;
            label16.Text = "Ngày Sinh";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(35, 104);
            label17.Name = "label17";
            label17.Size = new Size(81, 20);
            label17.TabIndex = 7;
            label17.Text = "Điện Thoại";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(425, 40);
            label19.Name = "label19";
            label19.Size = new Size(53, 20);
            label19.TabIndex = 8;
            label19.Text = "Tên SV";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(40, 43);
            label20.Name = "label20";
            label20.Size = new Size(51, 20);
            label20.TabIndex = 9;
            label20.Text = "Mã SV";
            // 
            // gbThongTinMT
            // 
            gbThongTinMT.Anchor = AnchorStyles.Top;
            gbThongTinMT.Controls.Add(txtLoaiMT_TTQLM);
            gbThongTinMT.Controls.Add(txtSoLuongMT_TTQLM);
            gbThongTinMT.Controls.Add(txtTenMT_TTQLM);
            gbThongTinMT.Controls.Add(txtMaMT_TTQLM);
            gbThongTinMT.Controls.Add(label6);
            gbThongTinMT.Controls.Add(label5);
            gbThongTinMT.Controls.Add(label4);
            gbThongTinMT.Controls.Add(label3);
            gbThongTinMT.Location = new Point(93, 16);
            gbThongTinMT.Name = "gbThongTinMT";
            gbThongTinMT.Size = new Size(329, 238);
            gbThongTinMT.TabIndex = 2;
            gbThongTinMT.TabStop = false;
            gbThongTinMT.Text = "Thông Tin Máy Tính";
            // 
            // txtLoaiMT_TTQLM
            // 
            txtLoaiMT_TTQLM.Location = new Point(144, 190);
            txtLoaiMT_TTQLM.Name = "txtLoaiMT_TTQLM";
            txtLoaiMT_TTQLM.Size = new Size(157, 27);
            txtLoaiMT_TTQLM.TabIndex = 1;
            // 
            // txtSoLuongMT_TTQLM
            // 
            txtSoLuongMT_TTQLM.Location = new Point(144, 134);
            txtSoLuongMT_TTQLM.Name = "txtSoLuongMT_TTQLM";
            txtSoLuongMT_TTQLM.Size = new Size(157, 27);
            txtSoLuongMT_TTQLM.TabIndex = 1;
            // 
            // txtTenMT_TTQLM
            // 
            txtTenMT_TTQLM.Location = new Point(144, 80);
            txtTenMT_TTQLM.Name = "txtTenMT_TTQLM";
            txtTenMT_TTQLM.Size = new Size(157, 27);
            txtTenMT_TTQLM.TabIndex = 1;
            // 
            // txtMaMT_TTQLM
            // 
            txtMaMT_TTQLM.Location = new Point(144, 26);
            txtMaMT_TTQLM.Name = "txtMaMT_TTQLM";
            txtMaMT_TTQLM.Size = new Size(157, 27);
            txtMaMT_TTQLM.TabIndex = 1;
            txtMaMT_TTQLM.TextChanged += txtMaMT_TTQLM_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 197);
            label6.Name = "label6";
            label6.Size = new Size(101, 20);
            label6.TabIndex = 0;
            label6.Text = "Loại Máy Tính";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 141);
            label5.Name = "label5";
            label5.Size = new Size(106, 20);
            label5.TabIndex = 0;
            label5.Text = "Số Lượng Còn ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 87);
            label4.Name = "label4";
            label4.Size = new Size(96, 20);
            label4.TabIndex = 0;
            label4.Text = "Tên Máy Tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 34);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Máy Tính";
            // 
            // btnLoadDS_QLM
            // 
            btnLoadDS_QLM.Anchor = AnchorStyles.Top;
            btnLoadDS_QLM.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnLoadDS_QLM.Image = Properties.Resources.sync_synchronization_loading_update_reload_icon_190615;
            btnLoadDS_QLM.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoadDS_QLM.Location = new Point(1252, 23);
            btnLoadDS_QLM.Name = "btnLoadDS_QLM";
            btnLoadDS_QLM.Size = new Size(198, 58);
            btnLoadDS_QLM.TabIndex = 1;
            btnLoadDS_QLM.Text = "Load Danh Sách";
            btnLoadDS_QLM.TextAlign = ContentAlignment.MiddleRight;
            btnLoadDS_QLM.UseVisualStyleBackColor = true;
            btnLoadDS_QLM.Click += btnLoadDS_QLM_Click;
            // 
            // tbcQuanLyTraMT
            // 
            tbcQuanLyTraMT.Controls.Add(cQLMMT);
            tbcQuanLyTraMT.Controls.Add(cQLTMT);
            tbcQuanLyTraMT.Dock = DockStyle.Fill;
            tbcQuanLyTraMT.Location = new Point(0, 0);
            tbcQuanLyTraMT.Name = "tbcQuanLyTraMT";
            tbcQuanLyTraMT.SelectedIndex = 0;
            tbcQuanLyTraMT.Size = new Size(1486, 986);
            tbcQuanLyTraMT.TabIndex = 0;
            // 
            // cQLTMT
            // 
            cQLTMT.Controls.Add(btnLoadDS_LST);
            cQLTMT.Controls.Add(btnLuu_LST);
            cQLTMT.Controls.Add(txtTimKiemLST);
            cQLTMT.Controls.Add(btnLamMoi_LST);
            cQLTMT.Controls.Add(label14);
            cQLTMT.Controls.Add(label13);
            cQLTMT.Controls.Add(dgvLichSuMuon);
            cQLTMT.Location = new Point(4, 29);
            cQLTMT.Name = "cQLTMT";
            cQLTMT.Padding = new Padding(3);
            cQLTMT.Size = new Size(1478, 953);
            cQLTMT.TabIndex = 1;
            cQLTMT.Text = "Lịch Sử Mượn Máy Tính";
            cQLTMT.UseVisualStyleBackColor = true;
            // 
            // btnLuu_LST
            // 
            btnLuu_LST.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuu_LST.Image = Properties.Resources.Save_icon_icons_com_73702;
            btnLuu_LST.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu_LST.Location = new Point(1294, 210);
            btnLuu_LST.Name = "btnLuu_LST";
            btnLuu_LST.Size = new Size(135, 40);
            btnLuu_LST.TabIndex = 18;
            btnLuu_LST.Text = "Lưu Vào File";
            btnLuu_LST.TextAlign = ContentAlignment.MiddleRight;
            btnLuu_LST.UseVisualStyleBackColor = true;
            btnLuu_LST.Click += btnLuu_LST_Click;
            // 
            // txtTimKiemLST
            // 
            txtTimKiemLST.Anchor = AnchorStyles.Top;
            txtTimKiemLST.Location = new Point(627, 90);
            txtTimKiemLST.Name = "txtTimKiemLST";
            txtTimKiemLST.Size = new Size(218, 27);
            txtTimKiemLST.TabIndex = 15;
            txtTimKiemLST.TextChanged += txtTimKiemLST_TextChanged;
            // 
            // btnLamMoi_LST
            // 
            btnLamMoi_LST.Anchor = AnchorStyles.Top;
            btnLamMoi_LST.Location = new Point(61, 85);
            btnLamMoi_LST.Name = "btnLamMoi_LST";
            btnLamMoi_LST.Size = new Size(155, 45);
            btnLamMoi_LST.TabIndex = 13;
            btnLamMoi_LST.Text = "Làm Mới";
            btnLamMoi_LST.UseVisualStyleBackColor = true;
            btnLamMoi_LST.Click += btnLamMoi_LST_Click;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top;
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label14.ForeColor = Color.Red;
            label14.Location = new Point(547, 210);
            label14.Name = "label14";
            label14.Size = new Size(374, 31);
            label14.TabIndex = 12;
            label14.Text = "Danh Sách Lịch Sử Mượn Máy Tính";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top;
            label13.AutoSize = true;
            label13.Location = new Point(467, 97);
            label13.Name = "label13";
            label13.Size = new Size(72, 20);
            label13.TabIndex = 7;
            label13.Text = "Tìm Kiếm";
            // 
            // dgvLichSuMuon
            // 
            dgvLichSuMuon.AllowUserToAddRows = false;
            dgvLichSuMuon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLichSuMuon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuMuon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuMuon.Columns.AddRange(new DataGridViewColumn[] { cMP, cMSV, cMMT, cTSV, cSL, cNM, cNgayTra, cNgayThucTra, cDaTra });
            dgvLichSuMuon.Location = new Point(34, 267);
            dgvLichSuMuon.Name = "dgvLichSuMuon";
            dgvLichSuMuon.RowHeadersWidth = 51;
            dgvLichSuMuon.RowTemplate.Height = 29;
            dgvLichSuMuon.Size = new Size(1405, 627);
            dgvLichSuMuon.TabIndex = 5;
            dgvLichSuMuon.CellFormatting += dgvLichSuMuon_CellFormatting;
            // 
            // cMP
            // 
            cMP.DataPropertyName = "MaPhieu";
            cMP.HeaderText = "Mã Phiếu";
            cMP.MinimumWidth = 6;
            cMP.Name = "cMP";
            // 
            // cMSV
            // 
            cMSV.DataPropertyName = "MaSV";
            cMSV.HeaderText = "Mã Sinh Viên";
            cMSV.MinimumWidth = 6;
            cMSV.Name = "cMSV";
            // 
            // cMMT
            // 
            cMMT.DataPropertyName = "MaMT";
            cMMT.HeaderText = "Mã Máy Tính";
            cMMT.MinimumWidth = 6;
            cMMT.Name = "cMMT";
            // 
            // cTSV
            // 
            cTSV.DataPropertyName = "TenSV";
            cTSV.HeaderText = "Tên Sinh Viên";
            cTSV.MinimumWidth = 6;
            cTSV.Name = "cTSV";
            // 
            // cSL
            // 
            cSL.DataPropertyName = "SoLuong";
            cSL.HeaderText = "Số Lượng";
            cSL.MinimumWidth = 6;
            cSL.Name = "cSL";
            cSL.Visible = false;
            // 
            // cNM
            // 
            cNM.DataPropertyName = "NgayMuon";
            cNM.HeaderText = "Ngày Mượn";
            cNM.MinimumWidth = 6;
            cNM.Name = "cNM";
            // 
            // cNgayTra
            // 
            cNgayTra.DataPropertyName = "NgayTra";
            cNgayTra.HeaderText = "Ngày Hẹn Trả";
            cNgayTra.MinimumWidth = 6;
            cNgayTra.Name = "cNgayTra";
            // 
            // cNgayThucTra
            // 
            cNgayThucTra.DataPropertyName = "NgayThucTra";
            cNgayThucTra.HeaderText = "Ngày Thực Trả";
            cNgayThucTra.MinimumWidth = 6;
            cNgayThucTra.Name = "cNgayThucTra";
            // 
            // cDaTra
            // 
            cDaTra.DataPropertyName = "DaTra";
            cDaTra.HeaderText = "Đã Trả";
            cDaTra.MinimumWidth = 6;
            cDaTra.Name = "cDaTra";
            cDaTra.Resizable = DataGridViewTriState.True;
            cDaTra.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnLoadDS_LST
            // 
            btnLoadDS_LST.Anchor = AnchorStyles.Top;
            btnLoadDS_LST.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnLoadDS_LST.Image = Properties.Resources.sync_synchronization_loading_update_reload_icon_190615;
            btnLoadDS_LST.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoadDS_LST.Location = new Point(1241, 30);
            btnLoadDS_LST.Name = "btnLoadDS_LST";
            btnLoadDS_LST.Size = new Size(198, 58);
            btnLoadDS_LST.TabIndex = 19;
            btnLoadDS_LST.Text = "Load Danh Sách";
            btnLoadDS_LST.TextAlign = ContentAlignment.MiddleRight;
            btnLoadDS_LST.UseVisualStyleBackColor = true;
            btnLoadDS_LST.Click += btnLoadDS_LST_Click;
            // 
            // frmMuon_Tra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1486, 986);
            Controls.Add(tbcQuanLyTraMT);
            Name = "frmMuon_Tra";
            Text = "Quản Lý Mượn Máy Tính";
            cQLMMT.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbDanhSachMuon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMuon_QLM).EndInit();
            gbThucHienChoMuon.ResumeLayout(false);
            gbThucHienChoMuon.PerformLayout();
            gbThongTinSV.ResumeLayout(false);
            gbThongTinSV.PerformLayout();
            gbThongTinMT.ResumeLayout(false);
            gbThongTinMT.PerformLayout();
            tbcQuanLyTraMT.ResumeLayout(false);
            cQLTMT.ResumeLayout(false);
            cQLTMT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuMuon).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TabPage cQLMMT;
        private Button btnMuon_QLM;
        private GroupBox gbDanhSachMuon;
        private DataGridView dgvDanhSachMuon_QLM;
        private GroupBox gbThucHienChoMuon;
        private DateTimePicker dtpkNgayTra_QLM;
        private DateTimePicker dtpkNgayMuon_QLM;
        private TextBox txtStudentID_QLM;
        private TextBox txtMaPhieu_QLM;
        private Label label9;
        private TextBox txtStudentName_QLM;
        private Label label8;
        private Label label12;
        private Label label11;
        private Label label7;
        private Label label10;
        private GroupBox gbThongTinMT;
        private TextBox txtLoaiMT_TTQLM;
        private TextBox txtSoLuongMT_TTQLM;
        private TextBox txtTenMT_TTQLM;
        private TextBox txtMaMT_TTQLM;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnLoadDS_QLM;
        private TabControl tbcQuanLyTraMT;
        private Button btnLuuMT_QLMT;
        private Button btnXacNhanTra;
        private DateTimePicker dtpkXacNhanTra;
        private TextBox txtMaMT_ChoMuon;
        private GroupBox gbThongTinSV;
        private Label label18;
        private DateTimePicker dtpkNgaySInh_TTQLM;
        private Label label1;
        private TextBox txtMaSV_TTQLM;
        private TextBox txtTenSV_TTQLM;
        private TextBox txtDienThoaiSV_TTQLM;
        private ComboBox cbNganh_TTQLM;
        private ComboBox cbGioiTinh_TTQLM;
        private Label label2;
        private Label label16;
        private Label label17;
        private Label label19;
        private Label label20;
        private TabPage cQLTMT;
        private TextBox txtTimKiemLST;
        private Button btnLamMoi_LST;
        private Label label14;
        private Label label13;
        private DataGridView dgvLichSuMuon;
        private GroupBox groupBox1;
        private Button btnLuu_LST;
        private DataGridViewTextBoxColumn cMP;
        private DataGridViewTextBoxColumn cMSV;
        private DataGridViewTextBoxColumn cMMT;
        private DataGridViewTextBoxColumn cTSV;
        private DataGridViewTextBoxColumn cSL;
        private DataGridViewTextBoxColumn cNM;
        private DataGridViewTextBoxColumn cNgayTra;
        private DataGridViewTextBoxColumn cNgayThucTra;
        private DataGridViewCheckBoxColumn cDaTra;
        private DataGridViewTextBoxColumn MaPhieu;
        private DataGridViewTextBoxColumn MaSV;
        private DataGridViewTextBoxColumn MaMT;
        private DataGridViewTextBoxColumn TenSV;
        private DataGridViewTextBoxColumn NgayMuon;
        private DataGridViewTextBoxColumn NgayTra;
        private DataGridViewTextBoxColumn SoLuong;
        private Button btnLoadDS_LST;
    }
}