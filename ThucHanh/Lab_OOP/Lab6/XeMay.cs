using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal abstract class XeMay
    {
        protected string bienSo;
        protected int namDangKy;
        public XeMay()
        {
            bienSo = "79-AA-12315";
            namDangKy = 2025;
        }
        public XeMay(string bienSo, int namDangKy)
        {
            this.bienSo = bienSo;
            this.namDangKy = namDangKy;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap bien so: ");
            bienSo = Console.ReadLine();
            Console.Write("Nhap nam dang ky: ");
            while(!int.TryParse(Console.ReadLine(), out namDangKy))
                Console.Write("Nhap lai nam dang ky: ");
        }
        public abstract int ThoiHanBaoHanh();
        public void Xuat()
        {
            Console.WriteLine("Bien so: " + bienSo);
            Console.WriteLine("Nam dang ky: " + namDangKy);
            Console.WriteLine("Thoi han bao hanh: " + ThoiHanBaoHanh());
        }
    }
    class XeDien:XeMay
    {
        private float dungLuongPin;
        public XeDien() : base()
        {
            dungLuongPin = 12.7f;
        }
        public XeDien(string bienSo, int namDangKy, float dungLuongPin) : base(bienSo, namDangKy)
        {
            this.dungLuongPin = dungLuongPin;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong pin: ");
            while (!float.TryParse(Console.ReadLine(), out dungLuongPin))
                Console.Write("Nhap lai dung luong pin: ");
        }
        public override int ThoiHanBaoHanh()
        {
            return namDangKy + 3;
        }
    }
    class XeXang : XeMay
    {
        private int dungTichBinhXang;
        public XeXang() : base()
        {
            dungTichBinhXang = 50;
        }
        public XeXang(string bienSo, int namDangKy, int dungTichBinhXang) : base(bienSo, namDangKy)
        {
            this.dungTichBinhXang = dungTichBinhXang;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung tich binh xang: ");
            while (!int.TryParse(Console.ReadLine(), out dungTichBinhXang))
                Console.Write("Nhap lai dung tich binh xang: ");
        }
        public override int ThoiHanBaoHanh()
        {
            return namDangKy + 2;
        }
    }
    class DS_Xe
    {
        List<XeMay> ds;
        int n;
        public void nhap()
        {
            Console.Write("Nhap so luong xe: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 1 || n>=20)
                Console.Write("Nhap lai so luong xe: ");
            ds = new List<XeMay>(n);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n Nhap xe thu {i + 1}:");
                Console.Write("Nhap loai xe (1: Xe Dien, 2: Xe Xang): ");
                int loaiXe = int.Parse(Console.ReadLine());
                XeMay xe;
                if (loaiXe == 1)
                {
                    xe = new XeDien();
                }
                else
                {
                    xe = new XeXang();
                }
                xe.Nhap();
                ds.Add(xe);
            }
        }

        //xuat
        public void xuat()
        {
            foreach (XeMay xe in ds)
            {
                xe.Xuat();
                Console.WriteLine();
            }
        }

        //Dem
        public int DemXe()
        {
            int dem = 0;
            foreach (XeMay xe in ds)
            {
                if( DateTime.Now.Year > xe.ThoiHanBaoHanh() )
                    dem++;
            }
            return dem;
        }

    }
}

