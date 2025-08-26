using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Program
    {
        //Bai 2.1
        static void Bai2_1()
        {
            //tao doi tuong khoi tao khong tham so
            Time t1 = new Time();
            //tao doi tuong khoi tao co tham so
            Console.Write("Nhap gio, phut, giay:");
            int h = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());  
            int s = int.Parse(Console.ReadLine());  
            Time t2 = new Time(h, m, s);
            //Xuat thong tin 2 doi tuong
            Console.WriteLine("Thong tin hai doi tuong: ");
            t1.Show();
            t2.Show();
            t1.SetHour(h);
            int sogiay = (t2.Get_Hour() - t1.Get_Hour()) * 3600 + (t2.Minute - t1.Minute) * 60 + (t2.Second - t1.Second);
            Console.WriteLine("Tong so giay giua t2 - t1: {0}", sogiay);
        }
        static void Bai2_2()
        {
            //khoi tao khong tham so
            HCN h1 = new HCN();
            //khoi tao co tham so
            Console.Write("Nhap chieu dai: ");
            float cd = float.Parse(Console.ReadLine());
            Console.Write("Nhap chieu rong: ");
            float cr = float.Parse(Console.ReadLine());
            HCN h2 = new HCN(cd, cr);
            //khoi tao sao chep
            HCN h3 = new HCN(h2);
            //in ra thong tin
            Console.WriteLine("Thong tin 2 doi tuong vua tao: ");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            //cap nhat h1
            h1.Capnhat();
            //tong dien tich
            float tongDT = h1.DienTich() + h2.DienTich() + h3.DienTich();
            Console.WriteLine("Tong dien tich cua 3 hinh chu nhat la: {0}", tongDT);
        }
        static void Bai2_3()
        {
            Chuoi s = new Chuoi();
            s.Chuyendong();
        }
        static void Bai2_4()
        {
            Phanso p1 = new Phanso(3, 4);
            Phanso p2 = new Phanso(5, 6);
            Phanso p3 = new Phanso();
            p1.HienThi();
            p2.HienThi();
            //p3 = p1.Cong(p1, p2);
            //p3 = p1.Cong1(p2);
            //p3 = p1 + p2;
            // phuong thuc
            Console.WriteLine("Cong 2 phan so dung phuong thuc: ");
            p3 = p1.Cong(p1, p2); //p3=p1.Cong1(p2);
            p3 = p3.RutGon();
            p3.HienThi();
            //toan tu + 
            Console.WriteLine("Cong 2 phan so dung toan tu: ");
            p3 = p1 + p2;
            p3 = p3.RutGon1();
            p3.HienThi();
            //so sanh
            if (p1 > p2)
                Console.WriteLine("p1>p2");
            else if (p1 == p2)
                Console.WriteLine("p1==p2");
            else Console.WriteLine("p1<p2");

        }
        //bai 2.5
        static void Bai2_5()
        {
            Point p1 = new Point();//khoi tao khong tham so
            Point p2 = new Point(2, 4);//khoi tao co tham so
            p1.Xuat();
            p2.Xuat();
            Console.Write("Cap nhat toa do diem p1 \n");
            p1.Capnhat();
            double kc = p1.Khoangcach(p2);
            Console.WriteLine($"Khoang cach giua 2 diem: {kc}");
        }

        //bai 2.6
        static void Bai2_6()
        {
            Vemaybay ve1 = new Vemaybay();
            Vemaybay ve2 = new Vemaybay("VN123", "Nha Trang - Ho Chi Minh", DateTime.Now.AddDays(7), 2100, true);
            //Xuat thong tin
            Console.Write("Thong tin ve 1:\n");
            ve1.Xuat();
            Console.Write("Thong tin ve 2:\n");
            ve2.Xuat();
            //nhap thong tin cho ve 1
            Console.WriteLine("Nhap thong tin cho ve 1: ");
            ve1.Nhap();
            //xuat thong tin gia ve cao nhat
            double giave1 = ve1.TinhTien();
            double giave2 = ve2.TinhTien();
            if (giave1 > giave2)
                ve1.Xuat();
            else ve2.Xuat();
        }
        static void Bai2_7()
        {
            //thiet lap ma hoa va mau sac 
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;
            Console.BackgroundColor = ConsoleColor.White; // Màu nền
            Console.ForegroundColor = ConsoleColor.Red; // Màu chữ
            Console.Clear(); // Xóa màn hình
            //nhap thong tin
            Console.Write("Nhap ho va ten:");
            string hoTen = Console.ReadLine();
            Console.Write("Nhap can nang (kg):");
            double canNang = double.Parse(Console.ReadLine());
            Console.Write("Nhap chieu cao (m):");
            double chieuCao = double.Parse(Console.ReadLine());
            //tao doi tuong
            Adult a = new Adult(hoTen, canNang, chieuCao);//khoi tao co tham so
            //xuat thong tin
            Console.WriteLine("\nThong tin nguoi vua nhap:");
            a.Xuat();
        }

        static void Main(string[] args)
        {
            //Bai2_1();
            //Bai2_2();
            //Bai2_3();   
            //Bai2_4();
            //Bai2_5();
            //Bai2_6();
            Bai2_7();
            Console.ReadKey();
        }
    }
}
