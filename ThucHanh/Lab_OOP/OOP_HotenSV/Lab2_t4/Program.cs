using System;
using System.Security.Cryptography;
namespace Lab2_t4
{
    class Program
    {
        //bai 2.1
        static void Bai2_1()
        {
            //tao 1 doi tuong dung khoi tao khong tham so
            Time t1 = new Time();
            //tao 1 doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio:");
            int h=int.Parse(Console.ReadLine());
            Console.Write("Nhap phut:");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Nhap giay:");
            int s = int.Parse(Console.ReadLine());
            Time t2 = new Time(h,m,s);
            //xuat thong tin 2 doi tuong
            t1.HienThi();
            t2.HienThi() ;
            //thiet lap gia tri moi cho hour cua t1
            t1.Set_h(h);
            //tinh so giay
            int sogiay = (t2.Get_h()-t1.Get_h())*3600 +(t2.Minute-t1.Minute) * 60 + t2.Second -t1.Second;
            Console.WriteLine("Tong so giay: {0}", sogiay);
        }
        //bai 2.2
        static void Bai2_2() { 
            //tao doi tuong dung khoi tao khong tham so
            HCN h1 = new HCN();
            //tao doi tuong dung khoi tao co tham so
            float cd, cr;
            Console.Write("Nhap chieu dai:");
            while (!float.TryParse(Console.ReadLine(), out cd) || cd <= 0)
                Console.Write("Nhap lai chieu dai:");
            Console.Write("Nhap chieu rong:");
            while (!float.TryParse(Console.ReadLine(), out cr) || cr <= 0)
                Console.Write("Nhap lai chieu rong:");
            HCN h2 = new HCN(cd,cr);
            //tao doi tuong dung khoi tao sao chep tu h2
            HCN h3=new HCN(h2);
            //in 3 doi tuong vua tao
            Console.WriteLine("Thong tin 3 doi tuong:");
            h1.In();
            h2.In ();
            h3.In();
            //cap nhat gia tri moi cho h1
            h1.CapNhap();
            //tinh tong dien tich 3 hinh
            float tongDT = h1.DienTich() + h2.DienTich() + h3.DienTich();
            Console.WriteLine("Tong DT 3 HCN: {0}",tongDT);
        }
        static void Bai2_3()
        {
            Chuoi s=new Chuoi();
            s.ChuyenDong();
        }
        static void Bai2_4() { 
            PhanSo p1=new PhanSo();
            PhanSo p2=new PhanSo();
            PhanSo kq=new PhanSo();
            //cong
            kq = p1.Cong(p1, p2);
            kq = p1.Cong1(p2);
            kq = kq.RutGon();
            kq.HienThi();
        }
        static void Main(string[] args)
        {
            Bai2_3();
            Console.ReadKey();
        }
    }

}