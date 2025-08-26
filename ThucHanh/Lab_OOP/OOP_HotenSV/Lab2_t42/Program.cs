using System;


namespace Lab2_t42
{
    internal class Program
    {
        //bai 2.1
        static void Bai2_1()
        {
            //tao doi tuong dung khoi tao khong tham so
            Time t1 = new Time();
            //tao doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio,phut,giay:");
            int h=int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            int s = int.Parse(Console.ReadLine());
            Time t2 = new Time(h,m,s);
            Console.WriteLine("Thong tin cua 2 doi tuong:");
            t1.Show();
            t2.Show();
            //thiet lap gia tri moi cho t1.hour = h
            t1.Set_Hour(h);
            //tong so giay
            int sogiay = (t2.Get_Hour() - t1.Get_Hour()) * 3600 + (t2.Minute - t1.Minute) * 60 + (t2.Second - t1.Second);
            Console.WriteLine("Tong so giay giua t2 - t1:{0}",sogiay);
        }
        //bai 2.2
        static void Bai2_2() { 
            HCN h1=new HCN();//khoi tao kg tham so
            Console.Write("Nhap chieu dai, chieu rong HCN:");
            float d=float.Parse(Console.ReadLine());
            float r = float.Parse(Console.ReadLine());
            HCN h2 = new HCN(d,r);//khoi tao co tham so
            HCN h3 = new HCN(h2);//khoi tao sao chep
            //
            Console.WriteLine("Thong tin 3 doi tuong HCN:");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            //cap nhat h1
            Console.WriteLine("Cap nhat gia tri cho doi tuong h1:");
            h1.CapNhat();
            Console.WriteLine("Thong tin 3 doi tuong HCN:");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            //tinh tong dien tich
            float dt = h1.TinhDT() + h2.TinhDT() + h3.TinhDT();
            Console.WriteLine("Tong dien tich 3 HCN {0}", dt);
        }
        //bai 2.3
        static void Bai2_3()
        {
            Chuoi s=new Chuoi();
            s.ChuyenDong();
        }
        static void Main(string[] args)
        {
            Bai2_3();
            Console.ReadKey();
        }
    }
}
