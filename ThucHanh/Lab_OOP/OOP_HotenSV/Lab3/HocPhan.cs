using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class HocPhan
    {
        string maHP, tenHP;
        byte soTC;
        bool daicuong;//dai cuong: true
        //khoi tao
        public HocPhan (string m="SOT331",string t="OOP",byte tc=3,bool dc=false)
        {
            maHP = m;tenHP = t;soTC = tc;daicuong = dc;
        }

        public byte SoTC { get => soTC; set => soTC = value; }

        //nhap 
        public void Nhap()
        {
            Console.Write("Nhap ma hoc phan:");
            maHP = Console.ReadLine();
            Console.Write("Nhap ten hoc phan:");
            tenHP = Console.ReadLine();
            Console.Write("Nhap so tin chi hoc phan:");
            while (!byte.TryParse( Console.ReadLine(),out soTC)|| soTC <0 ||soTC>10)
                Console.Write("Nhap lai so tin chi hoc phan:");
            Console.Write("Hoc phan la dai cuong (true|false):");
            while (!bool.TryParse(Console.ReadLine(), out daicuong))
                Console.Write("Hoc phan la dai cuong (true|false):");
        }
        //tinh hoc phi
        public int TinhHP()
        {
            if (daicuong)
                return soTC * 310;
            else 
                return soTC * 550;
        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"{maHP}\t{tenHP}\t{soTC}\t{TinhHP()}");
        }
        //toan tu
        public static int operator+(int n,HocPhan hp)
        {
            return  n * hp.TinhHP();
        }
        //so sanh tin chi cua 2 doi tuong
        public static bool operator<(HocPhan hp1,HocPhan hp2)
        {
            return hp1.soTC < hp2.soTC;
        }
        public static bool operator >(HocPhan hp1, HocPhan hp2)
        {
            return hp1.soTC > hp2.soTC;
        }
    }
    //
    class HDHocPhi
    {
        string maSV, hoten;
        int n;
        HocPhan[] ds;
        //khoi tao
        public HDHocPhi(string m="",string t = "",int n=0)
        {
            maSV = m;hoten = t;this.n = n;
            ds = new HocPhan[n];
        }
        //nhap
        public void Nhap()
        {
            Console.Write("Nhap ma sinh vien:");
            maSV = Console.ReadLine();
            Console.Write("Nhap ho ten sinh vien:");
            hoten = Console.ReadLine();
            Console.Write("Nhap so hoc phan:");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 9)
                Console.Write("Nhap lai so hoc phan:");
            ds = new HocPhan[n];
            //nhap n hoc phan
            for (int i = 0; i < n; i++) {
                Console.WriteLine("Nhap hoc phan thu {0}", i + 1);
                ds[i] = new HocPhan();
                ds[i].Nhap();
            }
        }
        //tong so tin chi
        public int TinhTongTC()
        {
            int s = 0;
            foreach (HocPhan h in ds)
                s += h.SoTC;
            return s;
        }
        //sap xep
        void SapXep()
        {
            for (int i = 0;i < n;i++) 
                for (int j = i+1; j < n;j++)
                    if (ds[i] < ds[j]) //ds[i].SoTC < ds[j].SoTC
                    {
                        HocPhan h=new HocPhan();
                        h = ds[i];
                        ds[i] = ds[j];
                        ds[j] = h;
                    }
        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"{maSV}\t{hoten}");
            Console.WriteLine("Danh sach cac hoc phan:");
            SapXep();
            foreach(HocPhan h in ds)
                h.Xuat();
            //tong hoc phi
            int s = 0;
            foreach (HocPhan h in ds)
                s += h;
            Console.WriteLine("Tong hoc phi la {0}", s);
        }
    }
}
