using System;
namespace Lab2_t52
{
    class Program
    {
        //bai 2.1
        static void Bai2_1()
        {
            //tao doi tuong dung khoi tao khong tham so
            Time t1=new Time();
            //tao doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio, phut, giay:");
            int h=int.Parse(Console.ReadLine());
            int m=int.Parse(Console.ReadLine());
            int s=int.Parse(Console.ReadLine());
            Time t2=new Time(h,m,s);
            Console.WriteLine("Thong tin 2 doi tuong:");
            t1.Show();
            t2.Show();
            Console.Write("Cap nhat hour cho t1");
            t1.SetHour(h); 
            Console.WriteLine("Thong tin 2 doi tuong sau cap nhat:");
            t1.Show();
            t2.Show();
            //tinh so giay
            int sogiay = (t2.GetHour()-t1.GetHour())*3600 + (t2.Minute - t1.Minute)*60 +t2.Second-t1.Second;
            Console.WriteLine("Tong so giay {0}",sogiay);
        }
        //bai 2.2
        static void Bai2_2() { 
            //dung khoi tao kg tham so
            HCN h1=new HCN();
            //khoi tao co tham so
            Console.Write("Nhap chieu dai, chieu rong cho doi tuong thu 2:");
            float d=float.Parse(Console.ReadLine());
            float r=float.Parse(Console.ReadLine());
            HCN h2=new HCN(d,r);
            //khoi tao sao chep
            HCN h3=new HCN(h2);//h3 se giong h2
            Console.WriteLine("Thong tin 3 hinh:");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            Console.WriteLine("Cap nhat chieu dai, chieu rong cho hinh 1:");
            h1.CapNhat();
            Console.WriteLine("Thong tin 3 hinh sau cap nhat:");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            float tongDT=h1.TinhDT()+h2.TinhDT()+h3.TinhDT();
            Console.WriteLine("Tong dien tich 3 hinh {0}",tongDT);
        }
        //bai 2.3
        static void Bai2_3()
        {
            Chuoi s=new Chuoi();
            s.ChuyenDong();
        }
        //bai 2.4
        static void Bai2_4()
        {
            PhanSo p1=new PhanSo(3,4);
            PhanSo p2 = new PhanSo(2, 3);
            PhanSo p3 = new PhanSo();
            //phuong thuc cong
            p3 = p1.Cong(p1,p2);
            p3 = p1.Cong1(p2);
            Console.WriteLine("Cong 2 phan so dung phuong thuc:");
            p3 = p3.RutGon();
            p3.Xuat();
            //toan tu cong
            p3 = p1 + p2;
            Console.WriteLine("Cong 2 phan so dung toan tu:");
            p3 = p3.RutGon();
            p3.Xuat();
            //toan tu so sanh
            if (p1 > p2)
                Console.WriteLine("p1>p2");
            else if (p1 == p2)
                Console.WriteLine("p1 == p2");
            else 
                Console.WriteLine("p1 < p2");
        }
        static void Main(string[] args)
        {
            Bai2_4();
            Console.ReadKey();
        }
    }
}