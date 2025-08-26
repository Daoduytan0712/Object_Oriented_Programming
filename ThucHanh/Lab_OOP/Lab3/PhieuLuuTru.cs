using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class PhieuLuuTru
    {
        int soPhong,  loaiPhong;
        string hoTenKhach;
        DateTime ngayDen, ngayDi;

        //khoi tao khong tham so
        public PhieuLuuTru()
        {
            soPhong = 0;
            hoTenKhach = "";
            ngayDen = DateTime.Now;
            ngayDi = DateTime.Now;
            loaiPhong = 3;
        }

        //khoi tao co tham so
        public PhieuLuuTru(int soPhong, string hoTenKhach, DateTime ngayDen, DateTime ngayDi, int loaiPhong)
        {
            this.soPhong = soPhong;
            this.hoTenKhach = hoTenKhach;
            this.ngayDen = ngayDen;
            this.ngayDi = ngayDi;
            this.loaiPhong = loaiPhong;
        }
        //nhap thong tin
        public void Nhap()
        {
            Console.Write("Nhap so phong: ");
            soPhong = int.Parse(Console.ReadLine());

            Console.Write("Nhap ho ten khach: ");
            hoTenKhach = Console.ReadLine();

            Console.Write("Nhap ngay den (MM/DD/YYYY): ");
            ngayDen = DateTime.Parse(Console.ReadLine());

            Console.Write("Nhap ngay di(MM/DD/YYYY): ");
            ngayDi = DateTime.Parse(Console.ReadLine());

            Console.Write("Nhap loai phong (1, 2, 3): ");
            loaiPhong = int.Parse(Console.ReadLine());
        }

        // So ngay o
        public int SoNgayO()
        {
            int soNgay = (ngayDi - ngayDen).Days;
            return soNgay > 0 ? soNgay : 1; // ngày đi = ngày đến = 1 ngay
        }

        // Gia phong
        public double GiaPhong()
        {
            if (loaiPhong == 1) return 1.5 * 300;
            if (loaiPhong == 2) return 1.3 * 300;
            return 300;
        }
        // Tien phong
        public double TienPhong()
        {
            return SoNgayO() * GiaPhong();
        }

        // Xuất thông tin phiếu lưu trú
        public void Xuat()
        {
            Console.WriteLine($"So phong: {soPhong}, Ho ten: {hoTenKhach}, So ngay o: {SoNgayO()}, Gia phong: {GiaPhong()}, Tien phong: {TienPhong()}");
        }

        // Toán tử <
        public static bool operator <(PhieuLuuTru p1, PhieuLuuTru p2)
        {
            return p1.SoNgayO() < p2.SoNgayO();
        }

        public static bool operator >(PhieuLuuTru p1, PhieuLuuTru p2)
        {
            return p1.SoNgayO() > p2.SoNgayO();
        }

        // Toán tử + 
        public static double operator +(double soTien, PhieuLuuTru p)
        {
            return soTien + p.TienPhong();
        }

        // Kiểm tra phiếu lưu trú có thuộc quý 4 năm 2024 không
        public bool ThuocQuy4Nam2024()
        {
            return (ngayDen.Year == 2024 && ngayDen.Month >= 10 && ngayDen.Month <= 12);
        }
    }
}
