using System;

namespace Lab4
{
    internal class Program
    {
        //bai 4.1
        static void Bai4_1()
        {
            PTB1 pt1 = new PTB1();
            pt1.Nhap();
            pt1.Xuat();
            pt1.Giai();

            PTB2 pt2 = new PTB2();
            pt2.Nhap();
            pt2.Xuat();
            pt2.Giai();
        }
        //bai 4.2
        static void Bai4_2() { 
            DS_DTTM ds=new DS_DTTM();
            ds.NhapDS();
            ds.SapXep();
            ds.XuatDS();
            Console.WriteLine($"So luong: {ds.Dem()}");
        }
        //bai 4.3
        static void Bai4_3()
        {
            List_Shape ls = new List_Shape();
            ls.Create_List();
            ls.Out_List();
            Console.WriteLine($"Dien tich TB cac Rectangle {ls.Avg_Rectangle()}");
        }
        static void Main(string[] args)
        {
            Bai4_2();
            Console.ReadKey();
        }
    }
}
