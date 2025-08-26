using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class HocVien
    {
        string maHV, hoTen, Lop;
        int soTiet;

        public int SoTiet { get => soTiet; set => soTiet = value; }

        public HocVien()
        {
            maHV = "A123";
            hoTen = "Dao Duy Tan";
            Lop = "A";
            SoTiet = 10;
        }

        public HocVien(string ma, string ten, string lop, int tiet)
        {
            maHV = ma;
            hoTen = ten;
            Lop = lop;
            SoTiet = tiet;
        }

        public void Nhap()
        {
            Console.Write("Nhao ma hoc vien: ");
            maHV = Console.ReadLine();
            Console.Write("Nhap ho ten hoc vien: ");
            hoTen = Console.ReadLine();
            Console.Write("Nhap lop hoc (A/B/C): ");
            Lop = Console.ReadLine();
            Console.Write("Nhap so tiet hoc: ");
            SoTiet = int.Parse(Console.ReadLine());
        }

        public int TienHocPhi()
        {
            int tongTien = SoTiet * 100;
            double giamGia = 0;

            if (SoTiet > 50)
                giamGia = 0.1 * tongTien;
            else if (SoTiet > 30)
                giamGia = 0.07 * tongTien;

            return (int)(tongTien - giamGia);
        }

        public void Xuat()
        {
            Console.WriteLine($"Ho ten: {hoTen}\nLop: {Lop}\nSo tiet: {SoTiet}\nHoc phi: {TienHocPhi()}");
        }

        public static bool operator >(HocVien a, HocVien b)
        {
            return a.SoTiet > b.SoTiet;
        }

        public static bool operator <(HocVien a, HocVien b)
        {
            return a.SoTiet < b.SoTiet;
        }

        public static int operator +(int so, HocVien hv)
        {
            return so + hv.TienHocPhi();
        }
    }
}
