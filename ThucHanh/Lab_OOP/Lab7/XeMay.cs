using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal abstract class XeMay
    {
       protected string bienSo;
       protected int namDK;

        public string BienSo { get => bienSo; set => bienSo = value; }

        public XeMay()
        {
            bienSo = "79-AA-2019";
            namDK = 2019;
        }

        public XeMay(string bienSo, int namDK)
        {
            this.bienSo = bienSo;
            this.namDK = namDK;
        }

        //nhap
        public virtual void Nhap()
        {
            Console.Write("Nhap bien so xe: ");
            bienSo = Console.ReadLine();
            Console.Write("Nhap nam dang ky: ");
            while (!int.TryParse(Console.ReadLine(), out namDK))
                Console.Write("Nhap lai nam dang ky: ");
        }
        public abstract int thoihanbaohanh();

        public void Xuat()
        {
            Console.WriteLine("Bien so xe: " + bienSo);
            Console.WriteLine("Nam dang ky: " + namDK);
            Console.WriteLine("Thoi han bao hanh: " + thoihanbaohanh());

        }
    }

    //lop xe dien
    class XeDien : XeMay
    {
       private float dungluongpin;
        public XeDien(): base()
        {
            dungluongpin = 12.7f;
        }
        public XeDien(string bienSo, int namDK, float dungluongpin) : base(bienSo, namDK)
        {
            this.dungluongpin = dungluongpin;

        }

        public override void Nhap()
        {
            base.Nhap();
            Console.WriteLine("Nhap dung luong pin: ");
            while(!float.TryParse(Console.ReadLine(),out dungluongpin))
                Console.WriteLine("Nhap lai dung luong pin: ");

        }

        public override int thoihanbaohanh()
        {
            return namDK + 3;
        }
    }

    class XeXang: XeMay
    {
        private int dungtich;
        public XeXang() : base()
        {
            dungtich = 550;
        }

        public XeXang(string bienSo, int namDk, int dungtich) : base(bienSo, namDk)
        {
            this.dungtich = dungtich;
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung tich xang: ");
            while(!int.TryParse(Console.ReadLine(), out dungtich))
                Console.Write("Nhap lai dung tich xang: ");
        }
        public override int thoihanbaohanh()
        {
            return namDK + 2;
        }
    }
    class DS_Xe
    {
        int n;
        List<XeMay> ds;
        public void Nhap()
        {
            Console.Write("Nhap so  luong xe: ");
        }
    }
}
