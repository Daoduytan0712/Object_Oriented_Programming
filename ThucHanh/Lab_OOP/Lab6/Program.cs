using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal class Program
    {
        static void Bai6_1()
        {
            DS_Xe ds = new DS_Xe();
            ds.nhap();
            ds.xuat();
            Console.WriteLine($"So luong xe het han bao hanh la {ds.DemXe()}");
        }

        static void Bai6_2()
        {
            DS_VeBusLH ds = new DS_VeBusLH();
            ds.NhapDS();
            ds.XuatDS();
            Console.WriteLine($"Dem so luong {ds.Dem()}");
            ds.Xoa();
            Console.WriteLine("Danh sach sau xoa:");
            ds.XuatDS();
            ds.Them();
            Console.WriteLine("Danh sach sau them:");
            ds.XuatDS();


        }
        static void Bai6_3()
        {
            DS_Shape ds = new DS_Shape();
            ds.nhap();
            ds.xuat();
            ds.xoa();
            Console.WriteLine("Danh sach hinh sau khi xoa:");
            ds.xuat();
            ds.them();
            Console.WriteLine("Danh sach hinh sau khi them:");
            ds.xuat();
            Console.WriteLine($"Tong chi phi ve: {ds.tongChiPhi()}");

        }
        static void Bai6_4()
        {
            //nhap mot doi tuong
            motMayTinh mayTinh = new motMayTinh();
            mayTinh.NhapMayTinh();
            mayTinh.XuatMayTinh();
            //nhap danh sach doi tuong
            DS_MayTinh ds = new DS_MayTinh();
            Console.Write("-------------------------------------\n");
            ds.nhap();
            ds.xuat();
            ds.DemLaptop();
        }
        static void Main(string[] args)
        {
            //Bai6_1();
            Bai6_2();
            //Bai6_3();
            //Bai6_4();
        }
    }
}
