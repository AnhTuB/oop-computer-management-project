using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class PhieuTra : PhieuMuon
    {
        public DateTime NgayThucTra { get; set; }
        public bool DaTra { get; set; }
        public PhieuTra()
        {
            NgayThucTra = DateTime.MinValue;
            DaTra = false;
        }

        public PhieuTra(DateTime ngayThucTra, bool daTra, PhieuMuon phieuMuon)
        {
            NgayThucTra = ngayThucTra;
            DaTra = daTra;
            MaPhieu = phieuMuon.MaPhieu;
            MaMT = phieuMuon.MaMT;
            MaSV = phieuMuon.MaSV;
            TenSV = phieuMuon.TenSV;
            SoLuong = phieuMuon.SoLuong;
            NgayMuon = phieuMuon.NgayMuon;
            NgayTra = phieuMuon.NgayTra;
        }

        public PhieuTra(string csvLine)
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
            NgayThucTra = DateTime.Parse(values[6]);
            // Nếu chưa có ngày thực trả,Datra = false
                DaTra = !values[6].Equals("");

        }
        public static int SaveToFile(List<PhieuTra> svList, string fileName, bool insert = false)
        {
            try
            {
                StreamWriter sw = new StreamWriter(fileName, append: insert);
                string header = "MaPhieu,MaMT,MaSV,TenSV,SoLuong,NgayMuon,NgayTra,NgayThucTra";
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
                    line += "," + sv.NgayThucTra.ToString();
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

        public static List<PhieuTra> ReadFromFile(string fileName)
        {
            List<PhieuTra> list = new List<PhieuTra>();

            using (StreamReader reader = new StreamReader(fileName))
            {
                string line = "";
                // Skip the column names row                
                if (!reader.EndOfStream) reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    PhieuTra st = new PhieuTra(line); //Constructor tham số bằng tstring đâu

                    // Add PhieuMuon to List
                    list.Add(st);
                }
            }
            return list;
        }
    }
}
