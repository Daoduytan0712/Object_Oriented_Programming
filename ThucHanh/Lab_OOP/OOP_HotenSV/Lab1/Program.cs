using System;

namespace Lab1
{
    class Program
    {
        //bai 1.1
        static void Bai1_1()
        {
            //khai bao bien
            string hoten;
            DateTime ngaysinh;
            bool gtnam;
            //nhap du lieu
            Console.Write("Nhap ho ten:");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh:");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            Console.Write("Nhap gioi tinh (true - nam, false - nu):");
            gtnam = Convert.ToBoolean(Console.ReadLine());
            //xuat du lieu
            if (gtnam)
                Console.WriteLine($"{hoten}\t{ngaysinh.ToShortDateString()}\tNam");
            else
                Console.WriteLine($"{hoten}\t{ngaysinh.ToShortDateString()}\tNu");
        }
        //bai 1.2
        static void Bai1_2()
        {
            string hoten;
            DateTime ngaysinh;           
            //nhap du lieu
            Console.Write("Nhap ho ten:");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh:");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            //tinh tuoi
            int tuoi = DateTime.Today.Year - ngaysinh.Year;
            Console.WriteLine("{0} {1} tuoi", hoten, tuoi);
        }
        //bai 1.3
        static void Bai1_3()
        {
            byte sogio;
            float luong, tienluong;
            Console.Write("nhap so gio lam:");
            while (!byte.TryParse(Console.ReadLine(), out sogio) || sogio > 24)
                Console.Write("nhap lai so gio lam:");
            Console.Write("nhap luong 1 gio lam:");
            while (!float.TryParse(Console.ReadLine(), out luong) || luong < 0 || luong > 50)
                Console.Write("nhap lai luong 1 gio lam:");
            //tinh tien luong 
            if (sogio <= 8)
                tienluong = sogio * luong;
            else
                tienluong = 8 * luong + (sogio - 8) * luong * 1.5f;
            Console.Write("Tien luong 1 ngay la {0}", tienluong);
        }
        static void Main(string[] args)
        {
            Bai1_3();
            Console.ReadKey();//dung man hinh
        }
    }
}
