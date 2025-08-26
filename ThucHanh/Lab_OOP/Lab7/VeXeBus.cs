using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class VeXeBus
    {
        protected byte tuyenXe;
        static int giaSan = 5000;
        protected string doiTuong;

        public byte TuyenXe { get => tuyenXe; set => tuyenXe = value; }

        public void Nhap()
        {
            Console.Write("Nhap tuyen xe: ");
            while (!byte.TryParse(Console.ReadLine(), out tuyenXe))
                Console.Write("Nhap lai tuyen xe: ");
            Console.Write("Nhap doi tuong: ");
            doiTuong = Console.ReadLine();

        }
        //Tinh gia ve
        public float TinhGiaVe()
        {
            if (doiTuong.CompareTo("hoc sinh") == 0 || doiTuong.CompareTo("sinh vien") == 0)
                return giaSan;
            else return giaSan * 1.2f;
        }

        //Xuat
        public void Xuat()
        {
            Console.Write($"{tuyenXe}, {doiTuong}");
        }
    }

    //giao dien
    interface IMuaVeThang
    {
        byte SoThang { get; set; }
        float TinhTienGiam();
    }

    class VeXeLH : VeXeBus, IMuaVeThang
    {
        float sokm;
        byte soThang;
 
        public byte SoThang { get => soThang; set => soThang = value; }
        public float Sokm { get => sokm; set => sokm = value; }

        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap chieu dai tuyen: ");
            while (!float.TryParse(Console.ReadLine(), out sokm))
                Console.Write("Nhap lai chieu dai tuyen: ");
            Console.Write("Nhap so thang: ");
            while (!byte.TryParse(Console.ReadLine(), out soThang))
                Console.Write("Nhap lai so thang: ");
        }
        public float TinhTienGiam()
        {
            if (soThang >= 3 && sokm >= 20)
                return 15 / 100 * base.TinhGiaVe();
            else return 10 / 100 * base.TinhGiaVe();
        }

        public new float TinhGiaVe()
        {
            return base.TinhGiaVe() - TinhTienGiam();
        }

        //Xuat()
        public new void Xuat()
        {
            base.Xuat();
            Console.Write($"{soThang},{TinhGiaVe()} ");
        }

        //ds
    }
    class DS_VeXeBus
    {
        int n;
        List<VeXeLH> ds;
        //nhap
        public void Nhap()
        {
            ds = new List<VeXeLH>();
            Console.Write("Nhap so luong ve xe: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 3 || n >= 50)
                Console.Write("Nhap lai so luong ve xe: ");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap vao ve thu {i + 1}");
                VeXeLH l = new VeXeLH();
                l.Nhap();
                ds.Add(l);
            }
        }
        //xuat
        public void Xuat()
        {
            foreach (VeXeLH l in ds)
            {
                l.Xuat();
            }
        }

        public int Dem() {
            float a, b;
            Console.Write("Nhap chieu dai tuyen tu: ");
            while (!float.TryParse(Console.ReadLine(), out a))
                Console.Write("Nhap lai chieu dai tuyen tu: ");
            Console.Write("Nhap chieu dai tuyen den: ");
            while (!float.TryParse(Console.ReadLine(), out b))
                Console.Write("Nhap lai chieu dai tuyen den: ");

            //dem
            int c = 0;
            c = ds.Count(Ve => Ve.Sokm >= a && Ve.Sokm <= b);
            return c;
        }

        public void xoa()
        {
            //// c1
            //for (int i = 0; i < ds.Count(); i++)
            //{
            //    if (ds[i].tuyenXe == 1)
            //    {
            //        ds.RemoveAt(i);
            //        i--;
            //    }
            //}

            //c2
            ds.RemoveAll(x => x.TuyenXe == 1);

        }

        public void them()
        {
            Console.Write("Nhap thong tin doi tuong can them: ");
            VeXeLH ls = new VeXeLH();
            ls.Nhap();

            int p;
            Console.Write("Nhap vi tri can them: ");
            while (!int.TryParse(Console.ReadLine(), out p) || p < 0)
                Console.Write("Nhap lai vi tri can them: ");

            if (p < ds.Count)
                ds.Insert(p, ls);
            else ds.Add(ls);
        }
    }
}
