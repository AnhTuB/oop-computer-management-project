using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class DSTra
    {
        public static List<PhieuMuon> DanhSachMuon = new List<PhieuMuon>();

        public static List<PhieuTra> LichSuMuonTra = new List<PhieuTra>();

        public static void GhiLichSuTra(string maPhieu, DateTime ngayThucTra)
        {
            for (int i = 0; i < DSTra.LichSuMuonTra.Count; i++)
            {
                if (DSTra.LichSuMuonTra[i].MaPhieu.Equals(maPhieu))
                {
                    DSTra.LichSuMuonTra[i].DaTra = true;
                    DSTra.LichSuMuonTra[i].NgayThucTra = ngayThucTra;
                }
            }
        }

        public static PhieuMuon FindMaPhieu(string content)
        {
            
            for (int i = 0; i < DanhSachMuon.Count; i++)
            {
               
                        if (DanhSachMuon[i].MaSV.Equals(content))
                        {
                             return DanhSachMuon[i];
                        }
  
                       
                
            }
            return null;
        }

        
    }
}
