using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal abstract class MayTinh
    {
       protected string nhanhieu;
       protected int ram, bonho;
       protected float gianhap;

        public MayTinh()
        {
            nhanhieu = "dell";
            ram = 16;
            bonho = 256;
            gianhap = 16500;
        }
        public MayTinh(string nhanhieu, int ram, int bonho, float gianhap)
        {
            this.nhanhieu = nhanhieu;
            this.ram = ram;
            this.bonho = bonho;
            this.gianhap = gianhap;
        }

        //nhap
        public virtual void nhap()
        {
            Console.Write("Nhap nhan hieu: ");
            nhanhieu = Console.ReadLine();
            Console.Write("Nhap dung luong RAM: ");
            while(!int.TryParse(Console.ReadLine(), out ram))
                Console.Write("Nhap lai dung luong RAM: ");
            Console.Write("Nhap dung luong bo nho: ");
            while (!int.TryParse(Console.ReadLine(), out bonho))
                Console.Write("Nhap lai dung luong bo nho: ");
            Console.Write("Nhap gia nhap: ");
            while (!float.TryParse(Console.ReadLine(), out gianhap))
                Console.Write("Nhap lai gia nhap: ");
        }

        public abstract float TinhGiaBan();

        public void Xuat()
        {
            Console.WriteLine($"{nhanhieu}, {ram}, {bonho}, {TinhGiaBan()}");
        }
    }

    class Laptop : MayTinh
    {
        float trongluong;

        public Laptop() : base()
        {
            trongluong = 5.2f;
        }
        public Laptop(string nhanhieu, int ram, int bonho, float gianhap, float trongluong) : base(nhanhieu, ram, bonho, gianhap)
        {
            this.trongluong = trongluong;
        }

        public override void nhap()
        {
            base.nhap();
            Console.Write("Nhap trong luong cua Laptop: ");
            while(!float.TryParse(Console.ReadLine(), out trongluong))
                Console.Write("Nhap lai trong luong cua Laptop: ");
        }

        //tinh gia ban
        public override float TinhGiaBan()
        {
            if (trongluong >= 2)
                return gianhap + gianhap * 15 / 100;
            else return gianhap + gianhap * 20 / 100;
        }
    }
    class Macbook : MayTinh
    {
        string loaiMacbook;
        public Macbook() : base()
        {
            loaiMacbook = "MacBook Air";
        }
        public Macbook(string nhanhieu, int bonho, int ram, float gianhap, string loaiMacbook) : base(nhanhieu, bonho, ram, gianhap)
        {
            this.loaiMacbook = loaiMacbook;
        }

        public override void nhap()
        {
            base.nhap();
            Console.Write("Nhap loai Macbook");
            loaiMacbook = Console.ReadLine();
        }
        public override float TinhGiaBan()
        {
            if (loaiMacbook.CompareTo("MacBook Air") == 0)
                return gianhap + gianhap * 50 / 100;
            else if (loaiMacbook.CompareTo("MacBook Pro 13 inch") == 0)
                return gianhap + gianhap * 80 / 100;

            else return gianhap * 2;
        }
    }
    class DS_MayTinh
    {
        int n;
        List<MayTinh> ls;
        public void nhapDS()
        {
            ls = new List<MayTinh>();
            Console.Write("Nhap vao so luong may tinh: ");
            while(!int.TryParse(Console.ReadLine(), out n) || n < 2|| n> 30 )
                Console.Write("Nhap lai so luong may tinh: ");
            byte chon;
            for(int i = 0; i< n; i++)
            {
                Console.Write($"May tinh thu {i + 1} la laptop hay Macbook:(1: Laptop | 2:Macbook) ");
                while(!byte.TryParse(Console.ReadLine(), out chon))
                    Console.Write("Nhap lai lua chon: ");
                MayTinh may;
                if (chon == 1)
                    may = new Laptop();
                else may = new Macbook();

                may.nhap();
                ls.Add(may);

            }
        }
        //xuat
        public void xuatDS()
        {
            foreach(MayTinh may in ls)
            {
                may.Xuat();
            }
        }

        //dem va in ra

        public void dem()
        {
            int demLaptop = 0;
            int demMacBook = 0;

            foreach(MayTinh may in ls)
            {
                if (may is Macbook)
                    demMacBook++;
                else demLaptop++;
            }
            Console.WriteLine($"So luong Laptop: {demLaptop}");
            Console.WriteLine($"So luong MacBook: {demMacBook}");
        }

    }
}
