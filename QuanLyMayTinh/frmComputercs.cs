using Microsoft.VisualBasic.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMayTinh
{
    public partial class frmComputercs : Form
    {
        private bool DangSua = false;

        public frmComputercs()
        {
            InitializeComponent();

        }




        private void DataShow(List<Computer> data)
        {
            dgvComputer_QLMT.AutoGenerateColumns = false;
            dgvComputer_QLMT.DataSource = data;
            dgvComputer_QLMT.Columns[0].ReadOnly = true;
            dgvComputer_QLMT.AutoGenerateColumns = true;

            int tongSL = 0; int tongCoSan = 0;
            int tongBaoDuong = 0;
            for (int i = 0; i < DanhSachMT.DanhSach.Count; i++)
            {
                tongSL += DanhSachMT.DanhSach[i].SoLuong;
                if (DanhSachMT.DanhSach[i].TrangThai.Equals("Có Sẵn"))
                {
                    tongCoSan += DanhSachMT.DanhSach[i].SoLuong;
                }
                if (DanhSachMT.DanhSach[i].TrangThai.Equals("Bảo Dưỡng"))
                {
                    tongBaoDuong += DanhSachMT.DanhSach[i].SoLuong;
                }
            }
            txtSLTrongKho.Text = tongSL.ToString();
            txtSLCoSan.Text = tongCoSan.ToString();
            txtSLBaoDuong.Text = tongBaoDuong.ToString();
        }
        private void btnThemMT_QLMT_Click(object sender, EventArgs e)
        {
            Computer computer = new Computer(txtMaMT_QLMT.Text,
                txtTenMT_QLMT.Text,
                txtLoaiMT_QLMT.Text,
                cbTInhTrang_QLMT.Text,
                Int32.Parse(txtSoLuong_QLMT.Text));
            // Tìm xem trong danh sách có mã máy tính đã nhập chưa
            // if: chưa tồn tại
            // else: đã tồn tại
            if (DanhSachMT.FindComputer(txtMaMT_QLMT.Text, 1).Count == 0)
            {
                DanhSachMT.DanhSach.Add(computer);
                DataShow(DanhSachMT.DanhSach);
            }
            else
            {
                MessageBox.Show("Mã Máy Tính Đã Tồn Tại", "Thông Báo");
            }
            // Xoá thông tin nhập
            txtMaMT_QLMT.Text = txtTenMT_QLMT.Text = txtLoaiMT_QLMT.Text = cbTInhTrang_QLMT.Text = "";
            txtSoLuong_QLMT.Text = "";

        }





        private void btnXoaMT_QLMT_Click(object sender, EventArgs e)
        {
            // Đếm số dòng đang chọn
            int selectedRowCount =
                dgvComputer_QLMT.Rows.GetRowCount(DataGridViewElementStates.Selected);
            // Nếu số dòng > 0
            if (selectedRowCount > 0)
            {
                // Đi đến từng dòng đã chọn
                // Khởi tạo máy tính từ dòng đã chọn
                // Xoá máy tính khỏi danh sách
                for (int i = 0; i < selectedRowCount; i++)
                {

                    Computer cpt = (Computer)dgvComputer_QLMT.SelectedRows[i].DataBoundItem;
                    DanhSachMT.DanhSach.Remove(cpt);

                }
                // Hiện lại danh sách (sau khi đã xoá)
                DataShow(DanhSachMT.DanhSach);
            }

        }

        private void btnDanhSachSV_Click(object sender, EventArgs e)
        {
            DataShow(DanhSachMT.DanhSach);
        }

        private void btnSuaMT_QLMT_Click(object sender, EventArgs e)
        {
            // Nếu đang sửa, mở các nút khác, thoát sửa
            // Nếu không phải đang sửa, đóng các nút khác, cho phép chỉnh sửa bảng, trừ cột mã MT
            if (DangSua)
            {
                dgvComputer_QLMT.ReadOnly = true;
                btnSuaMT_QLMT.Text = "Sửa";
                DangSua = false;

                btnLoadDS_QLM.Enabled = true;
                btnDanhSachMT.Enabled = true;
                btnLuuMT_QLMT.Enabled = true;

                btnXoaMT_QLMT.Enabled = true;
                btnThemMT_QLMT.Enabled = true;
            }
            else
            {
                dgvComputer_QLMT.ReadOnly = false;
                dgvComputer_QLMT.Columns[0].ReadOnly = true;
                btnSuaMT_QLMT.Text = "Thoát Sửa";

                btnLoadDS_QLM.Enabled = false;
                btnDanhSachMT.Enabled = false;
                btnLuuMT_QLMT.Enabled = false;

                btnXoaMT_QLMT.Enabled = false;
                btnThemMT_QLMT.Enabled = false;
                DangSua = true;
            }
        }

        private void dgvComputer_QLMT_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Đang thực hiện sửa
            int selectedRow = e.RowIndex;

            // Dòng đang chọn >= 0
            if (selectedRow >= 0)
            {
                // Đi đến từng máy tính
                for (int i = 0; i < DanhSachMT.DanhSach.Count; i++)
                {
                    // Tìm máy tính có mã trùng với dòng đang chọn

                    if (DanhSachMT.DanhSach[i].MaMT.Equals(dgvComputer_QLMT.Rows[e.RowIndex].Cells[0].ToString()))
                    {
                        // đọc giá trị của ô đã chọn
                        string value = dgvComputer_QLMT.Rows[e.RowIndex].Cells[e.ColumnIndex].ToString();
                        // Gán giá trị vào thông tin máy tính phụ thuộc cột đang chọn
                        switch (e.ColumnIndex)
                        {
                            case 1:
                                DanhSachMT.DanhSach[i].TenMT = value;
                                break;
                            case 2:

                                DanhSachMT.DanhSach[i].LoaiMT = value;
                                break;
                            case 3:

                                DanhSachMT.DanhSach[i].TrangThai = value;
                                break;
                            case 4:

                                DanhSachMT.DanhSach[i].SoLuong = Int32.Parse(value);
                                break;

                        }
                        break;
                    }

                }

            }
        }

        private void btnLuuMT_QLMT_Click(object sender, EventArgs e)
        {
            string _Path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = _Path + @"\FileComputer.csv";
            // Lưu tiếp vào file đã có giữ liệu append=true;
            Computer.SaveToFile(DanhSachMT.DanhSach, fileName);
            MessageBox.Show("Đã Lưu Thành Công", "Thông Báo");
        }

        private void btnLoadDS_QLM_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = path + @"\FileComputer.csv";
            DanhSachMT.DanhSach = Computer.ReadFromFile(fileName);
            DataShow(DanhSachMT.DanhSach);
        }

        private void txtTimKiemMT_QLMT_TextChanged(object sender, EventArgs e)
        {
            // Tạo danh sách sinh viên
            List<Computer> computers = DanhSachMT.FindComputerContain(txtTimKiemMT_QLMT.Text, 1);

            List<Computer> computers2 = DanhSachMT.FindComputerContain(txtTimKiemMT_QLMT.Text, 2);

            if (computers.Count != 0)
            {
                computers.Union(computers2);
                // Hiện ds tìm dc
                DataShow(computers);
            }
            else
            {
                DataShow(computers2);
            }
        }
    }
}
