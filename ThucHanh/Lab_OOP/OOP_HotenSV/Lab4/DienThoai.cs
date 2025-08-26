using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class DienThoai
    {
        protected string maso, nhanhieu;
        protected float gianhap;
        private int namsx;

        public  float Gianhap { get => gianhap; set => gianhap = value; }
        public int Namsx { get => namsx; set => namsx = value; }       

        //khoi tao
        public DienThoai(string ma = "ipX", string hieu = "Iphone", float gia = 7.5f, int nam = 2020)
        {
            maso = ma; nhanhieu = hieu; gianhap = gia; namsx = nam;
        }
        //nhap
        public void Nhap()
        {
            Console.Write("Nhap ma so:");
            maso = Console.ReadLine();
            Console.Write("Nhap nhan hieu:");
            nhanhieu = Console.ReadLine();
            Console.Write("Nhap gia nhap:");
            while (!float.TryParse(Console.ReadLine(), out gianhap) || gianhap <= 0)
                Console.Write("Nhap lai gia nhap:");
            Console.Write("Nhap nam san xuat:");
            while (!int.TryParse(Console.ReadLine(), out namsx))
                Console.Write("Nhap lai nam san xuat:");
        }
        //xuat
        public void Xuat()
        {
            Console.Write($"{maso}\t{nhanhieu}\t{gianhap}\t{namsx}");
        }
        //tinh thue nhap
        public float TinhThue()
        {
            if (nhanhieu.CompareTo("Iphone") == 0)
                return gianhap * 10 / 100;
            else
                return gianhap * 5 / 100;
        }
    }
    //lớp dẫn xuât
    class DTTM : DienThoai
    {
        int dungluong;
        //khoi tao
        public DTTM(string ma = "ipX", string hieu = "Iphone", float gia = 7.5f, int nam = 2020, int dl = 4) : base(ma, hieu, gia, nam)
        {
            dungluong = dl;
        }
        //nhap: cơ chế định nghĩa lại
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong bo nho:");
            while (!int.TryParse(Console.ReadLine(), out dungluong) || dungluong <= 0)
                Console.Write("Nhap lai dung luong bo nho:");
        }
        //xuat
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"\t{dungluong}\t{TinhGiaBan()}");
        }
        //tinh gia ban
        public float TinhGiaBan()
        {
            if (dungluong >= 128)
                return gianhap + 20 / 100 * gianhap + TinhThue();
            else if (dungluong > 16)
                return gianhap + 10 / 100 * gianhap + TinhThue();
            else
                return gianhap + 5 / 100 * gianhap + TinhThue();
        }
    }
    //lớp thao tác trên danh sách
    class DS_DTTM
    {       
        List<DTTM> ls;
        //nhap 
        public void NhapDS()
        {
            int n;
            Console.Write("Nhap so luong DTTM:");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 30)
                Console.Write("Nhap lai so luong DTTM:");
            //khoi tao list
            ls = new List<DTTM>();
            //nhap vao danh sach
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap thong tin cho DTTM thu {0}", i + 1);
                DTTM dt = new DTTM();
                dt.Nhap();
                ls.Add(dt);
            }
        }
        //sap xep
        public void SapXep()
        {
            for (int i = 0; i < ls.Count; i++)
                for (int j = i + 1; j < ls.Count; j++)
                    if (ls[i].Gianhap < ls[j].Gianhap)
                    {
                        DTTM dt = new DTTM();
                        dt = ls[i];
                        ls[i] = ls[j];
                        ls[j] = dt;
                    }
        }
        //xuat danh sach
        public void XuatDS()
        {
            foreach (DTTM dt in ls)
                dt.Xuat();
        }
        //dem so luong DTTM co namsx = x
        public int Dem()
        {
            int x;
            Console.Write("Nhap nam san xuat can dem:");
            while (!int.TryParse(Console.ReadLine(), out x))
                Console.Write("Nhap lai nam san xuat:");
            //dem
            int c = 0;
            foreach (DTTM dt in ls)
                if (dt.Namsx == x)
                    c++;
            return c;
        }
    }
}
