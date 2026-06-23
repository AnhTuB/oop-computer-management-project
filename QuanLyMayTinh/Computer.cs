using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class Computer
    {
        public string MaMT { get; set; }
        public string TenMT { get; set; }
        public string LoaiMT { get; set; }
        public string TrangThai { get; set; }
        public int SoLuong { get; set; }

        public Computer()
        {
            MaMT = TenMT = LoaiMT = TrangThai = "";
            SoLuong = 0;
        }

        public Computer(string maMT, string tenMT, string loaiMT, string trangThai, int soLuong)
        {
            MaMT = maMT;
            TenMT = tenMT;
            LoaiMT = loaiMT;
            TrangThai = trangThai;
            SoLuong = soLuong;
        }

        public Computer(string csvLine)
        {
            // đổi chuỗi ra mảng thông qua kí tự dấu phẩy ','
            string[] values = csvLine.Split(',');
            this.MaMT = values[0];
            this.TenMT = values[1];
            this.LoaiMT = values[2];
            this.SoLuong = Int32.Parse(values[4]);
            this.TrangThai = values[3];


        }
        public static int SaveToFile(List<Computer> svList, string fileName, bool insert = false)
        {
            try
            {
                StreamWriter sw = new StreamWriter(fileName, append: insert);
                string header = "MaMT,TenMT,LoaiMT,TrangThai,SoLuong";
                //Headers                  
                sw.Write(header);
                sw.Write(sw.NewLine);
                // Lines
                foreach (var sv in svList)
                {
                    string line = "";
                    line += "," + sv.MaMT;
                    line += "," + sv.TenMT;
                    line += "," + sv.LoaiMT;
                    line += "," + sv.TrangThai;
                    line += "," + sv.SoLuong;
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

        public static List<Computer> ReadFromFile(string fileName)
        {
            List<Computer> list = new List<Computer>();

            using (StreamReader reader = new StreamReader(fileName))
            {
                string line = "";
                // Skip the column names row                
                if (!reader.EndOfStream) reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    Computer st = new Computer(line);

                    // Add Computer to List
                    list.Add(st);
                }
            }
            return list;
        }
    }
}
