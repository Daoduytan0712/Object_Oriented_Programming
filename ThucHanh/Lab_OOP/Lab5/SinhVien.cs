using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class SinhVien
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public string Hinhanh { get; set; }
        public SinhVien(string m = "", string t = "", string hinh = "")
        {
            MaSV = m; TenSV = t; Hinhanh = hinh;
        }
    }
}
