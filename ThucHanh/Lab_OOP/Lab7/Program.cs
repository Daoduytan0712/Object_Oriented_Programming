using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class Program
    {
        static void Bai6_2()
        {
            DS_VeXeBus ds = new DS_VeXeBus();
            ds.Nhap();
            ds.Xuat();
            Console.WriteLine($"Dem so luong {ds.Dem()}");
            ds.xoa();
            Console.WriteLine("Danh sach sau xoa:");
            ds.Xuat();
            ds.them();
            Console.WriteLine("Danh sach sau them:");
            ds.Xuat();

        }
        static void Bai6_4()
        {
            ////nhap mot doi tuong
            //motMayTinh mayTinh = new motMayTinh();
            //mayTinh.NhapMayTinh();
            //mayTinh.XuatMayTinh();
            //nhap danh sach doi tuong
            DS_MayTinh ds = new DS_MayTinh();
          
            ds.nhapDS();
            ds.xuatDS();
            ds.dem();
        }
        static void Main(string[] args)
        {
            Bai6_4();
        }
    }
}
