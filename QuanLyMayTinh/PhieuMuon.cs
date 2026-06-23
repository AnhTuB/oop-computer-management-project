using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QuanLyMayTinh
{
    class PhieuMuon
    {
      
        public string MaPhieu { get; set; }
        public string MaMT { get; set; }
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public int SoLuong { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime NgayTra { get; set; }

        public PhieuMuon()
        {
            MaPhieu = MaMT = MaSV = TenSV = "";
            NgayMuon = NgayTra = DateTime.MinValue;
            
        }

        public PhieuMuon(string maPhieu, string maMT, string maSV, string tenSV, int soLuong, DateTime ngayMuon, DateTime ngayTra)
        {
            MaPhieu = maPhieu;
            MaMT = maMT;
            MaSV = maSV;
            TenSV = tenSV;
            SoLuong = soLuong;
            NgayMuon = ngayMuon;
            NgayTra = ngayTra;
        }

        public PhieuMuon(string csvLine)
        {
            // đổi chuỗi ra mảng thông qua kí tự dấu phẩy ','
            string[] values = csvLine.Split(',');
            MaPhieu = values[0];
            MaMT = values[1];
            MaSV = values[2];
            TenSV = values[3];
            SoLuong = Int32.Parse(values[4]);
            NgayMuon = DateTime.Parse(values[5]);
            NgayTra = DateTime.Parse(values[6]);


        }
        // So sánh 2 Phiếu Mượn, nếu mã phiếu giống nhau thì trùng
        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;
            if (!(obj is PhieuMuon))
                return false;

            PhieuMuon t = (PhieuMuon) obj;
            return t.MaPhieu == this.MaPhieu;
        }

        public override int GetHashCode() => (MaPhieu).GetHashCode();

        public static int SaveToFile(List<PhieuMuon> svList, string fileName, bool insert = false)
        {
            try
            {
                StreamWriter sw = new StreamWriter(fileName, append: insert);
                string header = "MaPhieu,MaMT,MaSV,TenSV,SoLuong,NgayMuon,NgayTra";
                //Headers                  
                sw.Write(header);
                sw.Write(sw.NewLine);
                // Lines
                foreach (var sv in svList)
                {
                    string line = "";
                    line += "," + sv.MaPhieu;
                    line += "," + sv.MaMT;
                    line += "," + sv.MaSV;
                    line += "," + sv.TenSV;
                    line += "," + sv.SoLuong;
                    line += "," + sv.NgayMuon;
                    line += "," + sv.NgayTra;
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

        public static List<PhieuMuon> ReadFromFile(string fileName)
        {
            List<PhieuMuon> list = new List<PhieuMuon>();

            using (StreamReader reader = new StreamReader(fileName))
            {
                string line = "";
                // Skip the column names row                
                if (!reader.EndOfStream) reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    PhieuMuon st = new PhieuMuon(line);

                    // Add PhieuMuon to List
                    list.Add(st);
                }
            }
            return list;
        }

    }
}
