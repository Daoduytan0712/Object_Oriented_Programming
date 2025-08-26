using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ontap1
{
    internal abstract class XeMay
    {
        protected string bienSo;
        protected int namDK;

        //khoi tao khong tham so
        public XeMay()
        {
            bienSo = "79-AA-2015";
            namDK = 2024;
        }
        //khoi tao co tham so
        public XeMay(string bienSo, int namDK)
        {
            this.bienSo = bienSo;
            this.namDK = namDK;
        }
        //nhap thong tin xe may
        public virtual void Nhap()
        {
            Console.Write("Nhap bien so xe: ");
            bienSo = Console.ReadLine();
            Console.Write("Nhap nam dang ky: ");
            while (!int.TryParse(Console.ReadLine(), out namDK))
                Console.Write("Nhap lai nam dang ky: ");
        }
        //tinh thoi han bao hanh
        public abstract int thoihanbaohanh();
        //xuat
        public void Xuat()
        {
            Console.WriteLine("Bien So xe: " + bienSo);
            Console.WriteLine("Nam Dang Ky: " + namDK);
            Console.WriteLine("Thoi han bao hanh: " + thoihanbaohanh());
        }
    }
    class XeDien :XeMay
    {
        private float dungluongpin;
        public XeDien() : base()
        {
            dungluongpin = 7.2f;
        }
        public XeDien(string bienSo, int namDk, float dungluongpin) : base(bienSo, namDk)
        {
            this.dungluongpin= dungluongpin;
        }

        //nhap thong tin
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong pin: ");
            while(!float.TryParse(Console.ReadLine(), out dungluongpin))
                Console.Write("Nhap lai dung luong pin: ");
        }

        public override int thoihanbaohanh()
        {
            return namDK + 3;
        }
    }
    class XeXang : XeMay
    {
        private int dungtich;
        public XeXang() : base()
        {
            dungtich = 500;
        }

        public XeXang(string bienSo, int namDk, int dungtich): base(bienSo, namDk)
        {
            this.dungtich = dungtich;
        }
        //nhap
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung tich binh xang: ");
            while(!int.TryParse(Console.ReadLine(), out dungtich))
               Console.Write("Nhap dung tich binh xang: ");
        }

        public override int thoihanbaohanh()
        {
            return namDK + 2;
        }
    }

    class DS_Xe
    {
        List<XeMay> ds;
        int n;
        public void nhap()
        {
            Console.Write("Nhap so luong xe: ");
            while (!int.TryParse(Console.ReadLine(),out n)|| n <= 1 || n >= 20)
                Console.Write("Nhap lai so luong xe: ");
            ds = new List<XeMay>();
            for(int i = 0; i<= n;i++)
            {
                Console.WriteLine($"\nNhap xe thu {i + 1}");
                Console.Write("Nhap loai xe: (1: Xe May | 2: Xe Xang)");
                int LoaiXe = int.Parse(Console.ReadLine());
                XeMay xe;
                if (LoaiXe == 1)
                {
                    xe = new XeDien();
                }
                else
                {
                    xe = new XeXang();
                }
            }
        }
    }
}
