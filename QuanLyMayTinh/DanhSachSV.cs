using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class DanhSachSV
    {
        //Tạo danh sách sv
        public static List<Student> DanhSach = new List<Student>();


        public static List<Student> FindStudent(string content, int thamso)
        {

            List<Student> timduoc = new List<Student>();
            for (int i = 0; i < DanhSach.Count; i++)
            {
                switch (thamso)
                {
                    case 1:

                        if (DanhSach[i].MaSV.Equals(content))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;
                    case 2:
                        if (DanhSach[i].TenSV.ToUpper().Equals(content.ToUpper()))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;

                    default:
                        break;

                }
            }
            return timduoc;
        }

        public static List<Student> FindStudentContain(string content, int thamso)
        {

            List<Student> timduoc = new List<Student>();
            for (int i = 0; i < DanhSach.Count; i++)
            {
                switch (thamso)
                {
                    case 1:

                        if (DanhSach[i].MaSV.Contains(content))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;
                    case 2:
                        if (DanhSach[i].TenSV.ToUpper().Contains(content.ToUpper()))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;
                    case 3:
                        if (DanhSach[i].DienThoai.ToUpper().Contains(content.ToUpper()))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;

                    default:
                        break;

                }
            }
            return timduoc;
        }
    }
}
