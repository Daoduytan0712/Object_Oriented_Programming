using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal abstract class Xe
    {
        protected string tenxe, mauxe;
        protected float giaxe;

        //khoi tao
        public Xe()
        {
            tenxe = "Xe";
            mauxe = "Do";
            giaxe = 1000;
        }
        public Xe(string ten = "Xe", string mau = "Do", float gia = 1000)
        {
            tenxe = ten; mauxe = mau; giaxe = gia;
        }

        //nhap
        public virtual void Nhap()
        {
            Console.Write("Nhap ten xe: ");
            tenxe = Console.ReadLine();
            Console.Write("Nhap mau xe: ");
            mauxe = Console.ReadLine();
            Console.Write("Nhap gia xe: ");
            while (!float.TryParse(Console.ReadLine(), out giaxe) || giaxe <= 0)
                Console.Write("Nhap lai gia xe: ");
        }

        //tinh le phi
        public abstract float TinhLePhi();

        //xuat
        public void Xuat()
        {
            Console.Write($"{tenxe}\t{mauxe}\t{giaxe}\t{TinhLePhi()}");
        }

    }
    //Lop dan xuat
    class XeMay:Xe
    {
       private bool DKLD;
        public XeMay(): base()
        {
            DKLD = true;
        }
        public XeMay(string ten, string mau, float gia, bool dkld) : base(ten, mau, gia)
        {
            DKLD = dkld;
        }
        //Nhap
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Xe dang ki lan dau (true | false): ");
            while (!bool.TryParse(Console.ReadLine(), out DKLD))
                Console.Write("Xe dang ki lan dau (true | false): ");
        }
        //tinh le phi
        public override float TinhLePhi()
        {
            if (DKLD)
                return giaxe * 5 / 100;
            else
                return giaxe * 1 / 100;
        }

    }
    //Lop dan xuat: Xe hoiw
    class XeHoi : Xe
    {
        private int loaixe;
        public XeHoi() : base()
        {
            loaixe = 1;
        }
        public XeHoi(string ten, string mau, float gia, int loaixe) : base(ten, mau, gia)
        {
            this.loaixe = loaixe;
        }

        //nhap
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap loai xe (1|2|3): ");
            while (!int.TryParse(Console.ReadLine(), out loaixe) || loaixe < 1 || loaixe > 3)
                Console.Write("Nhap loai xe (1|2|3): ");
        }

        //tinh le phi
        public override float TinhLePhi()
        {
            switch (loaixe)
            {
                case 1:
                    return giaxe * 10 / 100;
                case 2:
                    return giaxe * 0 / 100;
                case 3:
                    return giaxe * 2 / 100;
                default:
                    return 0;
            }
        }
    }
    //Lop danh sach xe
    class DS_Xe
    {
        List<Xe> ds;
        int n;
        //nhap danh sasch xe
        public void NhapDS()
        {
            Console.Write("Nhap so luong xe: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 20)
                Console.Write("Nhap lai so luong xe: ");

            //khoi tao list
            ds = new List<Xe>(n);
            //nhap danh sach
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhap xe thu {i + 1} ---");
                Console.Write("Chon loai xe(1: Xe May | 2: Xe hoi): ");
                int loai = int.Parse(Console.ReadLine());

                Xe xe;
                if (loai == 1)
                    xe = new XeMay();
                else
                    xe = new XeHoi();

                xe.Nhap();
                ds.Add(xe);
            }
        }
        //xuat danh sach
        public void XuatDS()
        {
            foreach (Xe xe in ds)
            {
                xe.Xuat();
                Console.WriteLine();
            }
        }
        //Dem xe may
        public int Demxemay()
        {
            int dem = 0;
            foreach (Xe xe in ds)
                if (xe is XeMay)
                    dem++;
            return dem;
        }
        //tinh le phi trung binh

        public void TinhLePhi()
        {
            float tong = 0;
            int soxe = 0;
            foreach (Xe xe in ds)
            {
                if(xe is XeHoi)
                {
                    tong += xe.TinhLePhi();
                    soxe++;
                }
            }
            if (soxe > 0)
            {
                double trungBinh = tong / soxe;
                Console.WriteLine($"Le phi truoc ba trung binh cua xe hoi: {trungBinh}");
            }
            else
            {
                Console.WriteLine("Khong co xe hoi trong danh sach.");
            }
        }
    }

}
