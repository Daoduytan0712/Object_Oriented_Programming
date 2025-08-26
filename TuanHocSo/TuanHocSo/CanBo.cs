using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TuanHocSo
{
    internal class CanBo
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }

        public virtual double TinhLuong()
        {
            return 0; // Mặc định trả về 0, sẽ được ghi đè ở các lớp con
        }

        public virtual void NhapThongTin()
        {
            Console.Write("Mã số: ");
            MaSo = Console.ReadLine();
            Console.Write("Họ tên: ");
            HoTen = Console.ReadLine();
            Console.Write("Giới tính: ");
            GioiTinh = Console.ReadLine();
        }

        public virtual void InThongTin()
        {
            Console.WriteLine($"Mã số: {MaSo}");
            Console.WriteLine($"Họ tên: {HoTen}");
            Console.WriteLine($"Giới tính: {GioiTinh}");
        }
    }
    internal class GiaoVien : CanBo
    {
        public int SoTietGiang { get; set; }
        public double TienThueLaoMotTiet { get; set; }

        public override double TinhLuong()
        {
            return SoTietGiang * TienThueLaoMotTiet;
        }

        public override void NhapThongTin()
        {
            base.NhapThongTin();

            // Nhập số tiết giảng
            while (true)
            {
                Console.Write("Số tiết giảng: ");
                if (int.TryParse(Console.ReadLine(), out int soTiet) && soTiet >= 0)
                {
                    SoTietGiang = soTiet;
                    break;
                }
                else
                {
                    Console.WriteLine("Số tiết giảng không hợp lệ. Vui lòng nhập lại.");
                }
            }

            // Nhập tiền thù lao một tiết
            while (true)
            {
                Console.Write("Tiền thù lao một tiết: ");
                if (double.TryParse(Console.ReadLine(), out double tienThueLao) && tienThueLao >= 0)
                {
                    TienThueLaoMotTiet = tienThueLao;
                    break;
                }
                else
                {
                    Console.WriteLine("Tiền thù lao một tiết không hợp lệ. Vui lòng nhập lại.");
                }
            }
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Tiền lương: {TinhLuong()}");
        }
    }
    internal class NhanVienHanhChinh : CanBo
    {
        public int SoNgayCong { get; set; }
        public double LuongThang { get; set; }

        public override double TinhLuong()
        {
            return SoNgayCong * LuongThang / 26;
        }

        public override void NhapThongTin()
        {
            base.NhapThongTin();

            // Nhập số ngày công
            while (true)
            {
                Console.Write("Số ngày công: ");
                if (int.TryParse(Console.ReadLine(), out int ngayCong) && ngayCong >= 0)
                {
                    SoNgayCong = ngayCong;
                    break;
                }
                else
                {
                    Console.WriteLine("Số ngày công không hợp lệ. Vui lòng nhập lại.");
                }
            }

            // Nhập lương tháng
            while (true)
            {
                Console.Write("Lương tháng: ");
                if (double.TryParse(Console.ReadLine(), out double luongThang) && luongThang >= 0)
                {
                    LuongThang = luongThang;
                    break;
                }
                else
                {
                    Console.WriteLine("Lương tháng không hợp lệ. Vui lòng nhập lại.");
                }
            }
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Tiền lương: {TinhLuong()}");
        }
    }
}
