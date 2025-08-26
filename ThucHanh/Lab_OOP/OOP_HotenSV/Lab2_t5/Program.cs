using System;

namespace Lab2_t5
{
    internal class Program
    {
        //bai 2.1
        static void Bai2_1()
        {
            //tao doi tuong dung khoi tao khong tham so
            Time t1=new Time();
            //tao doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio, phut, giay:");
            int h=int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            int s = int.Parse(Console.ReadLine());
            Time t2=new Time(h,m,s);
            Console.WriteLine("Thong tin 2 doi tuong:");
            t1.HienThi();
            t2.HienThi();
            Console.WriteLine("Cap nhat gio cua t1:");          
            t1.Set_h(h);
            //tinh so giay
            int sogiay=(t2.Get_h()-t1.Get_h())*3600 +(t2.M - t1.M)*60 +(t2.S - t1.S);
            Console.WriteLine($"Tong so giay {sogiay}");
        }
        static void Bai2_3() { 
            Chuoi s=new Chuoi();
            s.ChuyenDong();
        }
        static void Main(string[] args)
        {
            Bai2_3();
            Console.ReadKey ();
        }
    }
}
