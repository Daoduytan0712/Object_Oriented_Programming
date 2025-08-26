using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    class HocPhan
    {
        string maHP, tenHP;
        byte soTC;
        bool daicuong;//hoc phan thuoc nhom dai cuong: true
        //khoi tao
        public HocPhan(string ma = "SOT331", string ten = "OOP", byte tc = 3, bool dc = false)
        {
            maHP = ma; tenHP = ten; soTC = tc; daicuong = dc;
        }
        public byte SoTC { get => soTC; set => soTC = value; }

        //nhap thong tin hoc phan
        public void Nhap()
        {
            Console.Write("Nhap ma hoc phan: ");
            maHP = Console.ReadLine();
            Console.Write("Nhap ten hoc phan: ");
            tenHP = Console.ReadLine();
            Console.Write("Nhap so tin chi: ");
            while (!byte.TryParse(Console.ReadLine(), out soTC) || soTC < 0 || soTC > 10)
                Console.Write("Nhap lai so tin chi: ");
            Console.Write("Hoc phan la dai cuong (true|false): ");
            while (!bool.TryParse(Console.ReadLine(), out daicuong))
                Console.Write("Hoc phan la dai cuong (true|false): ");
        }
        //tinh hoc phi
        public int TinhHP()
        {
            if (daicuong)
                return soTC * 310;
            else
                return soTC * 550;
        }
        //xuat thong tin
        public void Xuat()
        {
            Console.WriteLine($"{maHP}\t{tenHP}\t{soTC}\t{TinhHP()}");
        }
        //toan tu +
        public static int operator +(int n, HocPhan hp)
        {
            return n + hp.TinhHP();
        }
        //so sanh <
        public static bool operator <(HocPhan hp1, HocPhan hp2)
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
        public HDHocPhi(string ma = "", string ten = "")
        {
            maSV = ma; hoten = ten;
            ds = new HocPhan[n];
        }
        //nhâp hoa don
        public void Nhap()
        {
            Console.Write("Nhap ma so sinh vien: ");
            maSV = Console.ReadLine();
            Console.Write("Nhap ho ten sinh vien: ");
            hoten = Console.ReadLine();
            //nhap n hoc phan
            Console.Write("Nhap so luong hoc phan: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 9)
                Console.Write("Nhap lai so luong hoc phan: ");
            ds = new HocPhan[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap hoc phan thu {i + 1}:");
                ds[i] = new HocPhan();
                ds[i].Nhap();
            }
        }
        //sap xep
        public void SapXep()
        {
            for (int i = 0; i < ds.Length; i++)
                for (int j = i + 1; j < ds.Length; j++)
                    if (ds[i] < ds[j])
                    {
                        HocPhan hp = new HocPhan();
                        hp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = hp;
                    }
        }
        //xuat thong tin hoa don
        public void Xuat()
        {
            Console.WriteLine($"{maSV}\t{hoten}");
            //sap xep ds hoc phan
            SapXep();
            //xuat ds hoc phan
            foreach (HocPhan hp in ds)
                hp.Xuat();
            //tinh tong tien hoc phi
            int s = 0;
            foreach (HocPhan hp in ds)
                s += hp;
            Console.WriteLine("Tong hoc phi la {0}", s);
        }
        //tinh tong so tin chi
        public int TongTC()
        {
            int s = 0;
            foreach (HocPhan hp in ds)
                s += hp.SoTC;
            return s;
        }
    }
}
