using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal abstract class MayTinh
    {
        protected string nhanHieu;
        protected byte RAM;
        protected int boNho, giaNhap;

        //khoi tao khong tham so
        public MayTinh()
        {
            nhanHieu = "Dell";
            RAM = 8;
            boNho = 256;
            giaNhap = 15000000;
        }

        //khoi tao co tham so
        public MayTinh(string nhanHieu, byte RAM, int boNho, int giaNhap)
        {
            this.nhanHieu = nhanHieu;
            this.RAM = RAM;
            this.boNho = boNho;
            this.giaNhap = giaNhap;
        }

        //nhap
        public virtual void Nhap()
        {
            Console.Write("Nhap nhan hieu: ");
            nhanHieu = Console.ReadLine();
            Console.Write("Nhap dung luong RAM: ");
            while (!byte.TryParse(Console.ReadLine(), out RAM))
                Console.Write("Nhap lai dung luong RAM: ");
            Console.Write("Nhap dung luong bo nho: ");
            while (!int.TryParse(Console.ReadLine(), out boNho))
                Console.Write("Nhap lai dung luong bo nho: ");
            Console.Write("Nhap gia nhap: ");
            while (!int.TryParse(Console.ReadLine(), out giaNhap))
                Console.Write("Nhap lai gia nhap: ");
        }
        //Tinh gia ban
        public abstract float TinhGiaBan();
        //Xuat
        public void Xuat()
        {
            Console.WriteLine($"Nhan hieu: {nhanHieu}");
            Console.WriteLine($"Dung luong RAM: {RAM}");
            Console.WriteLine($"Dung luong bo nho: {boNho}");
            Console.WriteLine($"Gia nhap: {giaNhap}");
            Console.WriteLine($"Gia ban: {TinhGiaBan()}");
        }
    }
    //lop dan xuat
    class Laptop : MayTinh
    {
        private float trongLuong;
        public Laptop() : base()
        {
            trongLuong = 5.5f;
        }
        public Laptop(string nhanHieu, byte RAM, int boNho, int giaNhap, float trongLuong) : base(nhanHieu, RAM, boNho, giaNhap)
        {
            this.trongLuong = trongLuong;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap trong luong cua laptop (kg): ");
            while (!float.TryParse(Console.ReadLine(), out trongLuong) || trongLuong <= 0)
                Console.Write("Nhap trong luong cua laptop (kg): ");
        }
        public override float TinhGiaBan()
        {
            if (trongLuong >= 2)
                return giaNhap + giaNhap * 15 / 100;
            else return giaNhap + giaNhap * 20 / 100;
        }
    }
    //lop dan xuat
    class MacBook : MayTinh
    {
        private string loaiMacBook;
        public MacBook() : base()
        {
            loaiMacBook = "MacBook Air";
        }
        public MacBook(string nhanHieu, byte RAM, int boNho, int giaNhap, string loaiMacBook) : base(nhanHieu, RAM, boNho, giaNhap)
        {
            this.loaiMacBook = loaiMacBook;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap loai MacBook (MacBook Air, MacBook Pro 13 inch, MacBook Pro 16 inch): ");
            loaiMacBook = Console.ReadLine();
        }
        public override float TinhGiaBan()
        {
            if (loaiMacBook.CompareTo("MacBook Air") == 0)
                return giaNhap + giaNhap * 50 / 100;
            else if (loaiMacBook.CompareTo(" MacBook Pro 13 inch") == 0)
                return giaNhap + giaNhap * 80 / 100;
            else return giaNhap * 2;
        }
    }
    //Nhap mot may tinh
    class motMayTinh
    {
        public MayTinh May { get; set; }

        public void NhapMayTinh()
        {
            Console.Write("Chon loai may tinh (1 - Laptop, 2 - MacBook): ");
            int loai = int.Parse(Console.ReadLine());

            if (loai == 1)
                May = new Laptop();
            else
                May = new MacBook();

            May.Nhap();
        }

        public void XuatMayTinh()
        {
            if (May != null)
            {
                Console.WriteLine("\nThong tin may tinh:");
                May.Xuat();
            }
            else
            {
                Console.WriteLine("ERROR.");
            }
        }
    }
    //Nhap danh sach doi tuong
    class DS_MayTinh
    {
        List<MayTinh> ds;
        int n;
        public void nhap()
        {
            Console.Write("Nhap so luong may tinh: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 30)
                Console.Write("Nhap lai so luong may tinh: ");
            ds = new List<MayTinh>(n);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n Nhap may tinh thu {i + 1}:");
                Console.Write("Nhap loai may tinh (1: Laptop, 2: MacBook): ");
                int loai = int.Parse(Console.ReadLine());
                if (loai == 1)
                {
                    Laptop laptop = new Laptop();
                    laptop.Nhap();
                    ds.Add(laptop);
                }
                else
                {
                    MacBook macbook = new MacBook();
                    macbook.Nhap();
                    ds.Add(macbook);
                }
            }
        }
        public void xuat()
        {
            foreach (var item in ds)
            {
                item.Xuat();
            }
        }
        //dem so luong laptop
        public void DemLaptop()
        {
            int demLaptop = 0;
            int demMacBook = 0;
            foreach (var item in ds)
            {
                if (item is Laptop)
                    demLaptop++;
                else
                    demMacBook++;
            }
            Console.WriteLine($"So luong Laptop: {demLaptop}");
            Console.WriteLine($"So luong MacBook: {demMacBook}");

        }
    }
    
}