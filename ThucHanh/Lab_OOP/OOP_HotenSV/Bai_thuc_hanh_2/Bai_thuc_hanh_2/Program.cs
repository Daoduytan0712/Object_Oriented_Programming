using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class Program
    {
        static void Bai2_1()
        {
            //tao ra doi tuong dung khoi tao khong tham so
            Time t1 = new Time();
            t1.Show();
            //tao ra doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio, phut, giay: ");
            int h = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            int s = int.Parse(Console.ReadLine());
            Time t2 = new Time(h, m, s);
            t2.Show();
            //thiet lap gia tri moi cho hout cua t1
            Console.Write("Nhap vao gio moi cho doi tuong t1: ");
            h = int.Parse(Console.ReadLine());
            t1.SetHour(h);
            // tinh ra so giay cua 2 moc thoi gian
            int sogiay = (t2.GetHour() - t1.GetHour()) * 3600 + (t2.Minute - t1.Minute) * 60 + t2.Second - t1.Second;
            sogiay = Math.Abs(sogiay);
            Console.WriteLine("So giay giua 2 t1 va t2: {0}", sogiay);
        }
        static void Bai2_2()
        {
            //tao doi tuong dung khoi tao khong tham so
            HinhChuNhat hcn1 = new HinhChuNhat();
            Console.Write("Thong so DT1: ");
            hcn1.In();
            //
            Console.Write("Nhap vao chieu dai, chieu rong: ");
            float d = float.Parse(Console.ReadLine());
            float r = float.Parse(Console.ReadLine());
            HinhChuNhat hcn2 = new HinhChuNhat(d, r);
            Console.Write("Thong so DT2: ");
            hcn2.In();
            //tao doi tuong dung khoi tao sao chep
            HinhChuNhat hcn3 = new HinhChuNhat(hcn2);
            Console.Write("Thong so DT3: ");
            hcn3.In();
            //
            float tongDT = hcn1.DienTich() + hcn2.DienTich() + hcn3.DienTich();
            Console.WriteLine("Tong DT 3 HCN {0}", tongDT);
        }
        static void Bai2_3()
        {
            Chuoi s = new Chuoi();
            s.ChuyenDong();

        }
        static void Bai2_4()
        {
            PhanSo ps1 = new PhanSo(2, 5);
            //
            Console.Write("Nhap vao tu so va mau so ps2:");
            int t = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            PhanSo ps2 = new PhanSo(t, m);
            Console.Write("\nPhan so 1: ");
            ps1.Xuat();
            Console.Write("\nPhan so 2: ");
            ps2.Xuat();
            //
            PhanSo ps = new PhanSo();
            ps = ps1.Cong2(ps2);
            ps = ps.RutGon();
            Console.Write("\nTong 2 phan so: ");
            ps.Xuat();
            //
            ps = ps1.Tru(ps2);
            ps = ps.RutGon();
            Console.Write("\nHieu 2 phan so: ");
            ps.Xuat();
            //
            ps = ps1.Nhan(ps2);
            ps = ps.RutGon();
            Console.Write("\nTich 2 phan so: ");
            ps.Xuat();
            //
            ps = ps1.Chia(ps2);
            ps = ps.RutGon();
            Console.Write("\nThuong 2 phan so: ");
            ps.Xuat();

        }
        static void Bai2_5()
        {
            Point p1 = new Point(3, 2);
            Console.Write("Nhap toa do x, y cho p2: ");
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            Point p2 = new Point(x, y);
            //
            Console.Write("\nToa do cua p1: "); p1.Xuat();
            Console.Write("\nToa do cua p2: "); p2.Xuat();
            //
            Console.Write($"\nKhoang cach cua 2 diem: {p1.KhoangCach(p1, p2)}");
        }
        static void Bai2_6()
        {
            Vemaybay vmb1 = new Vemaybay();
            Console.Write("Nhap so hieu chuyen bay 2: ");
            string shcb2 = Console.ReadLine();
            Console.Write("Nhap ten chuyen bay 2: ");
            string tcb2 = Console.ReadLine();
            Console.Write("Nhap ngay bay may bay 2(dd/mm/yyyy): ");
            DateTime nb2 = DateTime.Parse(Console.ReadLine());
            Console.Write("Nhap gia ve may bay 2: ");
            int gv2 = int.Parse(Console.ReadLine());
            Console.Write("Chon cho ngoi may bay 2(true/false): ");
            bool cg2 = Convert.ToBoolean(Console.ReadLine());
            Vemaybay vmb2 = new Vemaybay(shcb2, tcb2, nb2, gv2, cg2);
            //
            Console.Write("\n\nVe may bay 1: ");    vmb1.Xuat();
            Console.Write("\nVe may bay 2: ");    vmb2.Xuat();
            //
            Console.WriteLine("\n\nNhap lai du lieu moi cho ve may bay 1!");
            Console.Write("Nhap so hieu chuyen bay 1: ");
            string shcb1 = Console.ReadLine();
            Console.Write("Nhap ten chuyen bay 1: ");
            string tcb1 = Console.ReadLine();
            Console.Write("Nhap ngay bay may bay 1(dd/mm/yyyy): ");
            DateTime nb1 = DateTime.Parse(Console.ReadLine());
            Console.Write("Nhap gia ve may bay 1: ");
            int gv1 = int.Parse(Console.ReadLine());
            Console.Write("Chon cho ngoi may bay 1(true/false): ");
            bool cg1 = Convert.ToBoolean(Console.ReadLine());
            Vemaybay vmb3 = new Vemaybay(shcb1, tcb1, nb1, gv1, cg1);
            vmb1 = new Vemaybay(vmb3);
            //
            Console.Write("\n\nChuyen bay co gia ve cao nhat: ");
            if(vmb1.Tinhtien() > vmb2.Tinhtien())
            {
                vmb1.Xuat();
            }
            else
            {
                vmb2.Xuat();
            }
        }
        static void Bai2_7()
        {
            string hoten;
            double cannang, chieucao;
            Console.WriteLine("Nhập thông tin!");
            Console.Write("Họ tên: ");
            hoten = Console.ReadLine();
            Console.Write("Cân nặng(kg): ");
            cannang = float.Parse(Console.ReadLine());
            Console.Write("Chiều cao(m): ");
            chieucao = float.Parse(Console.ReadLine());
            Adult adult = new Adult(hoten, cannang, chieucao);
            //
            adult.Xuat();
            //
            adult.CanNang();
        }
        static void Bai2_8()
        {
            Console.WriteLine("Cau a: 0+0=0");
            Console.WriteLine("Cau b: 7+8=15");
            Console.WriteLine("Cau c: 0+0=0");
            Console.WriteLine("Cau d: 7+8=15");
        }
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;
            Bai2_1();
            Bai2_2();
            Bai2_3();
            Bai2_4();
            Bai2_5();
            Bai2_6();
            Bai2_7();
            Bai2_8();
            Console.ReadKey();


        }
    }
}
