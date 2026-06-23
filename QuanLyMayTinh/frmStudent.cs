using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace QuanLyMayTinh
{
    public partial class frmStudent : Form
    {
        private bool DangSua = false;
        public frmStudent()
        {
            InitializeComponent();

        }



        private void DataShow(List<Student> data)
        {
            dgvStudent_QLSV.AutoGenerateColumns = false;
            dgvStudent_QLSV.DataSource = data;
            dgvStudent_QLSV.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvStudent_QLSV.Columns[0].ReadOnly = true;
            dgvStudent_QLSV.AutoGenerateColumns = true;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Student student = new Student(txtMaSV_QLSV.Text,
                txtTenSV_QLSV.Text,
                cbGioiTinh_QLSV.Text,
                dtpkNgaySInh_QLSV.Value,
                txtDienThoaiSV_QLSV.Text,
                cbNganh_QLSV.Text);
            // Tìm xem trong danh sách có mã sinh viên đã nhập chưa
            // if: chưa tồn tại
            // else: đã tồn tại
            if (DanhSachSV.FindStudent(txtMaSV_QLSV.Text, 1).Count == 0)
            {
                DanhSachSV.DanhSach.Add(student);
                DataShow(DanhSachSV.DanhSach);
            }
            else
            {
                MessageBox.Show("Mã Sinh Viên Đã Tồn Tại", "Thông Báo");
            }
            // Xoá thông tin nhập
            txtMaSV_QLSV.Text = txtTenSV_QLSV.Text = txtDienThoaiSV_QLSV.Text = "";
            cbGioiTinh_QLSV.Text = cbNganh_QLSV.Text = dtpkNgaySInh_QLSV.Text = "";

        }







        private void btnDanhSachSV_Click(object sender, EventArgs e)
        {
            DataShow(DanhSachSV.DanhSach);
        }

        private void btnXoa_QLSV_Click(object sender, EventArgs e)
        {

            // Đếm số dòng đang chọn
            int selectedRowCount =
                dgvStudent_QLSV.Rows.GetRowCount(DataGridViewElementStates.Selected);
            // Nếu số dòng > 0
            if (selectedRowCount > 0)
            {
                // Đi đến từng dòng đã chọn
                // Khởi tạo máy tính từ dòng đã chọn
                // Xoá máy tính khỏi danh sách
                for (int i = 0; i < selectedRowCount; i++)
                {
                    Student sv = (Student)dgvStudent_QLSV.SelectedRows[i].DataBoundItem;
                    DanhSachSV.DanhSach.Remove(sv);
                }
                // Hiện lại danh sách (sau khi đã xoá)
                DataShow(DanhSachSV.DanhSach);
            }
        }

        private void btnSua_QLSV_Click(object sender, EventArgs e)
        {
            // Nếu đang sửa, mở các nút khác, thoát sửa
            // Nếu không phải đang sửa, đóng các nút khác, cho phép chỉnh sửa bảng, trừ cột mã SV
            if (DangSua)
            {
                dgvStudent_QLSV.ReadOnly = true;
                btnSua_QLSV.Text = "Sửa";
                DangSua = false;
                btnLoadDS_QLSV.Enabled = true;
                btnDanhSachSV.Enabled = true;
                btnLuu_QLSV.Enabled = true;
                btnThem_QLSV.Enabled = true;
                btnXoa_QLSV.Enabled = true;


            }
            else
            {
                dgvStudent_QLSV.ReadOnly = false;
                dgvStudent_QLSV.Columns[0].ReadOnly = true;
                btnSua_QLSV.Text = "Thoát Sửa";
                DangSua = true;
                btnLoadDS_QLSV.Enabled = false;
                btnDanhSachSV.Enabled = false;
                btnLuu_QLSV.Enabled = false;
                btnThem_QLSV.Enabled = false;
                btnXoa_QLSV.Enabled = false;


            }
        }

        private void dgvStudent_QLSV_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Đang thực hiện sửa
            int selectedRow = e.RowIndex;
            // Dòng đang chọn >= 0
            if (selectedRow >= 0)
            {
                // Đi đến từng sinh viên
                for (int i = 0; i < DanhSachSV.DanhSach.Count; i++)
                {
                    // Tìm sinh viên có mã trùng với dòng đang chọn
                    if (DanhSachSV.DanhSach[i].MaSV.Equals(dgvStudent_QLSV.Rows[selectedRow].Cells[0].ToString()))
                    {
                        // đọc giá trị của ô đã chọn
                        string value = dgvStudent_QLSV.Rows[selectedRow].Cells[e.ColumnIndex].ToString();
                        // Gán giá trị vào thông tin sinh viên phụ thuộc cột đang chọn
                        switch (e.ColumnIndex)
                        {
                            case 1:
                                DanhSachSV.DanhSach[i].TenSV = value;
                                break;
                            case 2:
                                DanhSachSV.DanhSach[i].GioiTinh = value;
                                break;
                            case 3:
                                DanhSachSV.DanhSach[i].NgaySinh = DateTime.ParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                break;
                            case 4:
                                DanhSachSV.DanhSach[i].DienThoai = value;
                                break;
                            case 5:
                                DanhSachSV.DanhSach[i].Nganh = value;
                                break;

                        }
                        break;
                    }
                }
            }
        }

        private void btnLuu_QLSV_Click(object sender, EventArgs e)
        {
            string _Path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = _Path + @"\FileStudent.csv";
            // Lưu tiếp vào file đã có giữ liệu append=true;
            Student.SaveToFile(DanhSachSV.DanhSach, fileName);
            MessageBox.Show("Đã Lưu Thành Công", "Thông Báo");
        }

        private void btnLoadDS_QLSV_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = path + @"\FileStudent.csv";
            DanhSachSV.DanhSach = Student.ReadFromFile(fileName);
            DataShow(DanhSachSV.DanhSach);
        }

        private void txtTimKiemSV_QLSV_TextChanged(object sender, EventArgs e)
        {
            // Tạo danh sách sinh viên
            List<Student> students = DanhSachSV.FindStudentContain(txtTimKiemSV_QLSV.Text, 1);

            List<Student> students2 = DanhSachSV.FindStudentContain(txtTimKiemSV_QLSV.Text, 2);

            List<Student> students3 = DanhSachSV.FindStudentContain(txtTimKiemSV_QLSV.Text, 3);

            if (students.Count != 0)
            {
                students = students.Union(students2).Union(students3).ToList();
                // Hiện ds tìm dc
                DataShow(students);
            }
            else if (students2.Count != 0)
            {
                students2 = students2.Union(students3).ToList();
                DataShow(students2);
            }
            else 
            {
                DataShow(students3);
            }




        }
    }
}
