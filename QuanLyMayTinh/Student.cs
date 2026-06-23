using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class Student
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public string GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string DienThoai { get; set; }
        public string Nganh { get; set; }

        public Student()
        {
            MaSV = TenSV = GioiTinh = DienThoai = Nganh = "";
            NgaySinh = DateTime.MinValue;
        }

        public Student(string maSV, string tenSV, string gioiTinh, DateTime ngaySinh, string dienThoai, string nganh)
        {
            MaSV = maSV;
            TenSV = tenSV;
            GioiTinh = gioiTinh;
            NgaySinh = ngaySinh;
            DienThoai = dienThoai;
            Nganh = nganh;
        }

        public Student(string csvLine)
        {
            // đổi chuỗi ra mảng thông qua kí tự dấu phẩy ','
            string[] values = csvLine.Split(',');
            this.MaSV = values[0];
            this.TenSV = values[1];
            this.GioiTinh = values[2];
            this.NgaySinh = DateTime.Parse(values[3]);
            this.DienThoai = values[4];
            this.Nganh = values[5];

        }
        public static int SaveToFile(List<Student> svList, string fileName, bool insert = false)
        {
            try
            {
                StreamWriter sw = new StreamWriter(fileName, append: insert);
                string header = "MaSV,TenSV,GioiTinh,NgaySinh,DienThoai,Nganh";
                //Headers                  
                sw.Write(header);
                sw.Write(sw.NewLine);
                // Lines
                foreach (var sv in svList)
                {
                    string line = "";
                    line += "," + sv.MaSV;
                    line += "," + sv.TenSV;
                    line += "," + sv.GioiTinh;
                    line += "," + sv.NgaySinh.ToShortDateString();
                    line += "," + sv.DienThoai;
                    line += "," + sv.Nganh;
                    line = line.Remove(0, 1);
                    sw.Write(line);
                    sw.Write(sw.NewLine);
                }
                sw.Close();
                return 1;
            }
            catch
            {
                return 0;
            }
        }

        public static List<Student> ReadFromFile(string fileName)
        {
            List<Student> list = new List<Student>();
           
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line = "";
                // Skip the column names row                
                if (!reader.EndOfStream) reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    Student st = new Student(line);

                    // Add Student to List
                    list.Add(st);
                }
            }
            return list;
        }
    }
}
