using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMayTinh
{
    class DanhSachMT 
    {
        public static List<Computer> DanhSach = new List<Computer>();
        
        public static List<Computer> FindComputer(string content, int thamso)
        {
            List<Computer> timduoc = new List<Computer>();
            for (int i = 0; i < DanhSach.Count; i++)
            {
                switch (thamso)
                {
                    case 1:
                        if (DanhSach[i].MaMT.Equals(content))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;
                    case 2:
                        if (DanhSach[i].TenMT.Equals(content))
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

        public static List<Computer> FindComputerContain(string content, int thamso)
        {

            List<Computer> timduoc = new List<Computer>();
            for (int i = 0; i < DanhSach.Count; i++)
            {
                switch (thamso)
                {
                    case 1:

                        if (DanhSach[i].MaMT.Contains(content))
                        {
                            timduoc.Add(DanhSach[i]);
                        }
                        break;
                    case 2:
                        if (DanhSach[i].TenMT.ToUpper().Contains(content.ToUpper()))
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
        public static bool MuonMT(string maMT, bool muon)
        {
            for (int i = 0; i < DanhSach.Count; i++)
            {
                if (DanhSach[i].MaMT.Equals(maMT))
                {
                    if (muon)
                    {
                        if ((DanhSach[i].SoLuong == 0) || (DanhSach[i].TrangThai.Equals("Bảo Dưỡng")))
                        {
                            return false;

                        }
                        DanhSach[i].SoLuong--;
                        return true;

                    }
                    else
                    {
                        DanhSach[i].SoLuong++;
                        return true;
                    }

                }
            }
            return false;
        }

    }
}
