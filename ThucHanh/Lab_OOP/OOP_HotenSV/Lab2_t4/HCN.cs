using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t4
{
    internal class HCN
    {
        float chieudai, chieurong;

        //khoi tao khong tham so
        public HCN()
        {
            chieudai = 0;
            chieurong = 0;
        }
        //khoi tao co tham so
        public HCN(float cd, float cr)
        {
            chieudai = cd;
            chieurong = cr;
        }
        //khoi tao sao chep
        public HCN(HCN hcn)
        {
            chieudai = hcn.chieudai;
            chieurong = hcn.chieurong;
        }
        //phuong thuc cap nhat
        public void CapNhap()
        {
            Console.Write("Nhap chieu dai:");
            while (!float.TryParse(Console.ReadLine(), out chieudai) || chieudai <= 0)
                Console.Write("Nhap lai chieu dai:");
            Console.Write("Nhap chieu rong:");
            while (!float.TryParse(Console.ReadLine(), out chieurong) || chieurong <= 0)
                Console.Write("Nhap lai chieu rong:");
        }
        //tinh chu vi
        public float ChuVi()
        {
            return (chieudai + chieurong) * 2;
        }
        //tinh dien tich
        public float DienTich()
        {
            return chieudai * chieurong;
        }
        //xuat thong tin
        public void In()
        {
            Console.WriteLine($"chieu dai:{chieudai}, chieu rong:{chieurong}, chu vi:{ChuVi()}, dien tich:{DienTich()}");
        }
    }
}
