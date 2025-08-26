using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Program
    {
        static void Bai4_1()
        {
            PTB1 pt = new PTB1();
            pt.Nhap();
            pt.Xuat();
            pt.Giai();
            PTB2 pt2 = new PTB2();
            pt2.Nhap();
            pt2.Xuat();
            pt2.Giai();
        }
        //bai 4.2
        static void Bai4_2()
        {
            DS_DTTM ds = new DS_DTTM();
            ds.NhapDS();
            ds.SapXep();
            ds.XuatDS();
            Console.WriteLine($"So luong DTTM co nam la x: {ds.Dem()}");
        }
        //bai 4.3
        static void Bai4_3()
        {
            List_Shape ls = new List_Shape();
            ls.Create_List();
            ls.Out_List();
            Console.WriteLine("Dien tich trung binh cua cac hinh chu nhat {0}", ls.Avg_Rectangle());
        }
        //bai 4.4
        static void Bai4_4()
        {
            // Xoa man hinh
            Console.Clear();
            // Tạo đối tượng Pixel và Colored_Pixel
            Pixel p1 = new Pixel(10, 5);
            Colored_Pixel p2 = new Colored_Pixel(20, 10, ConsoleColor.Red);

            // Xuất thông tin ra màn hình
            p1.Xuat();
            p2.Xuat();
            Console.SetCursorPosition(0, 15);
            
        }
        //bai 4.5
        static void Bai4_5()
        {
            DS_Xe ds = new DS_Xe();
            ds.NhapDS();
            ds.XuatDS();
            Console.WriteLine($"So luong xe may co trong danh sach la: {ds.Demxemay()}");
            ds.TinhLePhi();
        }
        //bai 4.6
        static void Bai4_6()
        {
            Console.WriteLine("Cau a: 3 5 7");
            Console.WriteLine("Cau b: 2 4");
            Console.WriteLine("Cau c: 1 4");
            Console.WriteLine("Cau d: 1 5 7");
            Console.WriteLine("Cau e: 1 2 7");
        }
        static void Main(string[] args)
        {
            //Bai4_1();
            //Bai4_2();
            //Bai4_3();
            //Bai4_4();
            //Bai4_5();
            Bai4_6();
            Console.ReadKey();
        }
    }
}
