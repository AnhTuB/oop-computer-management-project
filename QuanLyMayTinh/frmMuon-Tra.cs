using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMayTinh
{
    public partial class frmMuon_Tra : Form
    {
        private bool DangKy = false;
        public frmMuon_Tra()
        {
            InitializeComponent();
            dgvDanhSachMuon_QLM.ReadOnly = true;
            txtMaPhieu_QLM.Enabled = false;
            txtMaMT_ChoMuon.Enabled = false;
            txtStudentID_QLM.Enabled = false;
            dtpkNgayMuon_QLM.Enabled = false;
            dtpkNgayTra_QLM.Enabled = false;
            txtStudentName_QLM.Enabled = false;
        }
        private void DataShow(List<PhieuMuon> data)
        {
            dgvDanhSachMuon_QLM.AutoGenerateColumns = false;
            dgvDanhSachMuon_QLM.DataSource = data;
            dgvDanhSachMuon_QLM.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvDanhSachMuon_QLM.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvDanhSachMuon_QLM.Columns[0].ReadOnly = true;
            dgvDanhSachMuon_QLM.AutoGenerateColumns = true;

        }

        private void DataShowLS(List<PhieuTra> datals)
        {
            dgvLichSuMuon.AutoGenerateColumns = false;
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = datals;
            dgvLichSuMuon.DataSource = bindingSource;
            dgvLichSuMuon.Columns["cNM"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichSuMuon.Columns["cNgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            //dgvLichSuMuon.Columns["cNgayThucTra"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichSuMuon.Columns[0].ReadOnly = true;
            // dgvLichSuMuon.AutoGenerateColumns = true;
            dgvLichSuMuon.Refresh();
        }

        // Event vẽ từng cell của datagridview 
        private void dgvLichSuMuon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Nếu ô đang vẽ thuộc cột Ngày Thực Trả
            if (dgvLichSuMuon.Columns[e.ColumnIndex].DataPropertyName.Equals("NgayThucTra"))
            {
                // Format ô Ngày Thực Trả mặc định là ngày/tháng/năm
                e.CellStyle.Format = "dd/MM/yyyy HH:mm";

                // Nếu côt Đã Trả trên cùng hàng = false (chưa trả)
                if (!(bool)dgvLichSuMuon.Rows[e.RowIndex].Cells["cDaTra"].Value)
                {
                    // Format ô Ngày Thực Trả là string
                    e.CellStyle.Format = "";
                }
            }

        }

        private void btnMuon_QLM_Click(object sender, EventArgs e)
        {
            if (DangKy)
            {
                PhieuMuon Muon = new PhieuMuon(txtMaPhieu_QLM.Text,
                txtMaMT_ChoMuon.Text,
                txtStudentID_QLM.Text,
                txtStudentName_QLM.Text, 1,
                dtpkNgayMuon_QLM.Value, dtpkNgayTra_QLM.Value);


                if (DanhSachMT.FindComputer(txtMaMT_ChoMuon.Text, 1).Count != 0 &&
                    DanhSachSV.FindStudent(txtStudentID_QLM.Text, 1).Count != 0)
                {
                    if (DSTra.FindMaPhieu(txtStudentID_QLM.Text) != null)
                    {
                        MessageBox.Show("Sinh Viên đã mượn rồi", "Thông Báo");
                    }

                    else if (DanhSachMT.MuonMT(txtMaMT_ChoMuon.Text, true))
                    {
                        DSTra.DanhSachMuon.Add(Muon);
                        DSTra.LichSuMuonTra.Add(new PhieuTra(DateTime.MinValue, false, Muon));
                        txtSoLuongMT_TTQLM.Text = DanhSachMT.FindComputer(txtMaMT_ChoMuon.Text, 1)[0].SoLuong.ToString();
                        DataShow(DSTra.DanhSachMuon);
                    }
                    else
                    {
                        MessageBox.Show("Đã Hết Máy Tính Có Thể Mượn", "Thông Báo");
                    }

                }
                else
                {
                    MessageBox.Show("Mã Máy Tính Hoặc Mã Sinh Viên Không Tồn Tại", "Thông Báo");
                }





                txtMaPhieu_QLM.Text = txtMaMT_ChoMuon.Text = txtStudentID_QLM.Text = txtStudentName_QLM.Text = "";

                txtMaPhieu_QLM.Enabled = false;
                txtMaMT_ChoMuon.Enabled = false;
                txtStudentID_QLM.Enabled = false;
                dtpkNgayMuon_QLM.Enabled = false;
                dtpkNgayTra_QLM.Enabled = false;
                txtStudentName_QLM.Enabled = false;

                DangKy = false;
            }
            else
            {
                txtMaPhieu_QLM.Enabled = true;
                txtMaMT_ChoMuon.Enabled = true;
                txtStudentID_QLM.Enabled = true;
                dtpkNgayMuon_QLM.Enabled = true;
                dtpkNgayTra_QLM.Enabled = true;
                txtStudentName_QLM.Enabled = true;
                DangKy = true;
            }
        }

        private void txtStudentID_QLM_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < DanhSachSV.DanhSach.Count; i++)
            {
                if (DanhSachSV.DanhSach[i].MaSV.Equals(txtStudentID_QLM.Text))
                {
                    txtStudentName_QLM.Text = (DanhSachSV.DanhSach[i]).TenSV;
                    txtMaSV_TTQLM.Text = (DanhSachSV.DanhSach[i]).MaSV;
                    txtTenSV_TTQLM.Text = (DanhSachSV.DanhSach[i]).TenSV;
                    txtDienThoaiSV_TTQLM.Text = (DanhSachSV.DanhSach[i]).DienThoai;
                    dtpkNgaySInh_TTQLM.Value = (DanhSachSV.DanhSach[i]).NgaySinh;
                    cbGioiTinh_TTQLM.Text = (DanhSachSV.DanhSach[i]).GioiTinh;
                    cbNganh_TTQLM.Text = (DanhSachSV.DanhSach[i]).Nganh;
                    return;
                }

            }
        }

        private void btnXacNhanTra_Click(object sender, EventArgs e)
        {
            int selectedRowCount =
                dgvDanhSachMuon_QLM.Rows.GetRowCount(DataGridViewElementStates.Selected);
            if (selectedRowCount > 0)
            {
                for (int i = 0; i < selectedRowCount; i++)
                {

                    PhieuMuon muon = (PhieuMuon)dgvDanhSachMuon_QLM.SelectedRows[i].DataBoundItem;
                    DanhSachMT.MuonMT(muon.MaMT, false);
                    DSTra.GhiLichSuTra(muon.MaPhieu, dtpkXacNhanTra.Value);
                    DSTra.DanhSachMuon.Remove(muon);
                    Computer mtTra = DanhSachMT.FindComputer(muon.MaMT, 1)[0];
                    txtTenMT_TTQLM.Text = mtTra.TenMT;
                    txtSoLuongMT_TTQLM.Text = mtTra.SoLuong.ToString();
                    txtLoaiMT_TTQLM.Text = mtTra.LoaiMT;
                    txtMaMT_TTQLM.Text = mtTra.MaMT;

                }
                MessageBox.Show("Bạn Đã Trả Máy Tính Thành Công", "Thông Báo");
                DataShow(DSTra.DanhSachMuon);
            }
        }

        private void txtMaMT_TTQLM_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < DanhSachMT.DanhSach.Count; i++)
            {
                if (DanhSachMT.DanhSach[i].MaMT.Equals(txtMaMT_TTQLM.Text))
                {

                    txtTenMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).TenMT;
                    txtSoLuongMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).SoLuong.ToString();
                    txtLoaiMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).LoaiMT;
                    return;
                }

            }

        }

        private void txtMaSV_TTQLM_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < DanhSachSV.DanhSach.Count; i++)
            {
                if (DanhSachSV.DanhSach[i].MaSV.Equals(txtMaSV_TTQLM.Text))
                {

                    txtTenSV_TTQLM.Text = (DanhSachSV.DanhSach[i]).TenSV;
                    txtDienThoaiSV_TTQLM.Text = (DanhSachSV.DanhSach[i]).DienThoai;
                    dtpkNgaySInh_TTQLM.Value = (DanhSachSV.DanhSach[i]).NgaySinh;
                    cbGioiTinh_TTQLM.Text = (DanhSachSV.DanhSach[i]).GioiTinh;
                    cbNganh_TTQLM.Text = (DanhSachSV.DanhSach[i]).Nganh;
                    return;
                }

            }
        }

        private void btnLamMoi_LST_Click(object sender, EventArgs e)
        {
            DataShowLS(DSTra.LichSuMuonTra);

        }

        private void btnLoadDS_QLM_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = path + @"\FilePhieuMuon.csv";
            List < PhieuMuon > file = PhieuMuon.ReadFromFile(fileName);
            // Kết hợp danh sách hiện có với danh sách đọc từ file
            DSTra.DanhSachMuon = DSTra.DanhSachMuon.Union(file).ToList();

            // Đến từng lịch sử
            for (int i = 0; i < DSTra.LichSuMuonTra.Count; i++)
            {
                // Nếu chưa trả (tức là còn tồn tại trong ds mượn)
                // để tránh trùng lặp khi ghi thêm dữ liệu mượn mới
                if (!DSTra.LichSuMuonTra[i].DaTra)
                {
                    // Xoá khỏi danh sách lịch sử
                    DSTra.LichSuMuonTra.Remove(DSTra.LichSuMuonTra[i]);
                    i--;
                }
                // Chỉ giữ lại thông tin của phiếu đã trả rồi
            }

            // Ghi toàn bộ phiếu mượn mới vào lịch sử
            // Do đã xoá ở trên => Không trùng lặp
            foreach (PhieuMuon i in DSTra.DanhSachMuon)
            {
                DSTra.LichSuMuonTra.Add(new PhieuTra(DateTime.MinValue, false, i));
            }
            DataShow(DSTra.DanhSachMuon);
        }

        private void btnLuuMT_QLMT_Click(object sender, EventArgs e)
        {
            string _Path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = _Path + @"\FilePhieuMuon.csv";
            // Lưu tiếp vào file đã có giữ liệu;
            PhieuMuon.SaveToFile(DSTra.DanhSachMuon, fileName);
            MessageBox.Show("Đã Lưu Thành Công", "Thông Báo");
        }

        private void txtMaMT_ChoMuon_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < DanhSachMT.DanhSach.Count; i++)
            {
                if (DanhSachMT.DanhSach[i].MaMT.Equals(txtMaMT_ChoMuon.Text))
                {
                    txtMaMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).MaMT;
                    txtTenMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).TenMT;
                    txtSoLuongMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).SoLuong.ToString();
                    txtLoaiMT_TTQLM.Text = (DanhSachMT.DanhSach[i]).LoaiMT;
                    return;
                }

            }
        }

        private void btnLuu_LST_Click(object sender, EventArgs e)
        {
            string _Path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = _Path + @"\FileLichSuMuonTra.csv";
            // Lưu tiếp vào file đã có giữ liệu;
            PhieuTra.SaveToFile(DSTra.LichSuMuonTra, fileName);
            MessageBox.Show("Đã Lưu Thành Công", "Thông Báo");
        }

        private void txtTimKiemLST_TextChanged(object sender, EventArgs e)
        {
            List<PhieuTra> timduoc = new List<PhieuTra>();
            List<PhieuTra> timduocTen = new List<PhieuTra>();
            for (int i = 0; i < DSTra.LichSuMuonTra.Count; i++)
            {


                if (DSTra.LichSuMuonTra[i].MaSV.Contains(txtTimKiemLST.Text))
                {
                    timduoc.Add(DSTra.LichSuMuonTra[i]);
                }


                if (DSTra.LichSuMuonTra[i].TenSV.ToUpper().Contains(txtTimKiemLST.Text.ToUpper()))
                {
                    timduocTen.Add(DSTra.LichSuMuonTra[i]);
                }

            }

            if (timduoc.Count != 0)
            {
                timduoc.Union(timduocTen);
                // Hiện ds tìm dc
                DataShowLS(timduoc);
            }
            else
            {
                DataShowLS(timduocTen);
            }
        }

        private void btnLoadDS_LST_Click(object sender, EventArgs e)
        {
            string _Path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = _Path + @"\FileLichSuMuonTra.csv";
            DSTra.LichSuMuonTra = DSTra.LichSuMuonTra.Union(PhieuTra.ReadFromFile(fileName)).ToList();
            DataShowLS(DSTra.LichSuMuonTra);
        }
    }
}
