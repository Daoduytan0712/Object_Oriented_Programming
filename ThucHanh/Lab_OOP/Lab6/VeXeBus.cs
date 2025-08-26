using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    //internal class VeXeBus
    //{
    //    protected byte tuyenXe;
    //    static int giaSan = 5000;
    //    protected string doiTuong;

    //   public byte TuyenXe { get => tuyenXe; set => tuyenXe = value; }

    //    //nhap
    //    public void Nhap()
    //    {
    //        Console.Write("Nhap tuyen xe: ");
    //        while (!byte.TryParse(Console.ReadLine(), out tuyenXe))
    //            Console.Write("Nhap lai tuyen xe: ");
    //        Console.Write("Nhap doi tuong: ");
    //        doiTuong = Console.ReadLine();
    //    }
    //    //tinh gia ve
    //    public float TinhGiaVe()

    //    {
    //        if (doiTuong.CompareTo("hoc sinh") == 0 || doiTuong.CompareTo("sinh vien") == 0)
    //            return giaSan;
    //        else return (float)(giaSan * 1.2);

    //    }
    //    //xuat
    //    public void Xuat()
    //    {
    //        Console.WriteLine($"Tuyen xe: {tuyenXe}");
    //        Console.WriteLine($"Doi tuong: {doiTuong}");
    //        Console.WriteLine($"Gia san: {giaSan}");
    //        Console.WriteLine($"Gia ve: {TinhGiaVe()}");
    //    }


    //}
    ////khai bao giao dien
    //interface IMuaVeThang
    //{
    //    byte SoThang { get; set; } //dong goi thuoc tinh
    //    float TinhTienGiam();
    //}

    //class VeBusLH : VeXeBus, IMuaVeThang
    //{
    //    byte soThang;
    //    float chieuDaiTuyen;
    //    public byte SoThang { get => soThang; set => soThang = value; }
    //    public float ChieuDaiTuyen { get => chieuDaiTuyen; set => chieuDaiTuyen = value; }

    //    public new void Nhap()
    //    {
    //        base.Nhap();
    //        Console.Write("Nhap chieu dai tuyen: ");
    //        while (!float.TryParse(Console.ReadLine(), out chieuDaiTuyen))
    //            Console.Write("Nhap lai chieu dai tuyen: ");
    //        Console.Write("Nhap so thang: ");
    //        while (!byte.TryParse(Console.ReadLine(), out soThang))
    //            Console.Write("Nhap lai so thang: ");
    //    }
    //    //tinh tien giam: cai dat cho phuong thuc o interface
    //    public float TinhTienGiam()
    //    {
    //        if (soThang >= 3 && chieuDaiTuyen >= 20)
    //            return 15 / 100 * base.TinhGiaVe();
    //        else return 10 / 100 * base.TinhGiaVe();
    //    }
    //    //tinh gia ve
    //    public new float TinhGiaVe()
    //    {
    //        return base.TinhGiaVe() - TinhTienGiam();
    //    }
    //    //Xuat
    //    public new void Xuat()
    //    {
    //        base.Xuat();
    //        Console.WriteLine($"Chieu dai tuyen: {chieuDaiTuyen}");
    //        Console.WriteLine($"So thang: {soThang}");
    //        Console.WriteLine($"Gia ve sau khi giam: {TinhGiaVe()}");
    //    }
    //}
    //class VeBusThang : VeXeBus, IMuaVeThang
    //{
    //    byte soThang;
    //    public byte SoThang { get => soThang; set => soThang = value; }
    //    public new void Nhap()
    //    {
    //        base.Nhap();
    //        Console.Write("Nhap so thang: ");
    //        while (!byte.TryParse(Console.ReadLine(), out soThang))
    //            Console.Write("Nhap lai so thang: ");
    //    }
    //    //tinh tien giam: cai dat cho phuong thuc o interface
    //    public float TinhTienGiam()
    //    {
    //        if (soThang >= 3)
    //            return 10 / 100 * base.TinhGiaVe();
    //        else return 0;
    //    }
    //    //tinh gia ve
    //    public new float TinhGiaVe()
    //    {
    //        return base.TinhGiaVe() - TinhTienGiam();
    //    }
    //    //Xuat
    //    public new void Xuat()
    //    {
    //        base.Xuat();
    //        Console.WriteLine($"So thang: {soThang}");
    //        Console.WriteLine($"Gia ve sau khi giam: {TinhGiaVe()}");
    //    }
    //}
    //class DS_VeXeBus
    //{
    //    List<VeXeBus> ds;
    //    public void nhap()
    //    {
    //        int n;
    //        ds = new List<VeXeBus>();
    //        Console.Write("Nhap so luong ve: ");
    //        while (!int.TryParse(Console.ReadLine(), out n) || n <= 3 || n >= 50)
    //            Console.Write("Nhap lai so luong ve: ");

    //        for (int i = 0; i < n; i++)
    //        {
    //            Console.WriteLine($"Nhap ve thu {i + 1}");
    //            VeBusLH l = new VeBusLH();
    //            l.Nhap();
    //            ds.Add(l);
    //        }
    //    }
    //    public void xuat()
    //    {
    //        foreach (VeBusLH l in ds)
    //        {
    //            l.Xuat();
    //        }
    //    }
    //    //dem
    //    public int DemVe()
    //    {
    //        float a, b;
    //        Console.Write("Nhap vao chieu dai tuyen xe tu: ");
    //        while (!float.TryParse(Console.ReadLine(), out a) || a<= 0)
    //            Console.Write("Nhap lai chieu dai tuyen xe tu: ");
    //        Console.Write("Nhap vao chieu dai tuyen xe den: ");
    //        while (!float.TryParse(Console.ReadLine(), out b))
    //            Console.Write("Nhap lai chieu dai tuyen xe den: ");
    //        int c = 0;
    //        foreach (VeBusLH l in ds)
    //        {
    //            if (l.ChieuDaiTuyen >= a && l.ChieuDaiTuyen <= b)
    //                c++;
    //        }
    //        return c;
    //    }

    //    public void Xoa()
    //    {
    //        for(int i = 0; i < ds.Count; i++)
    //        {
    //            if (ds[i].TuyenXe == 1)
    //            {
    //                ds.RemoveAt(i);
    //                //neu xoa phan tu dau tien thi 
    //                //break;
    //                i--;

    //               // c2
    //                ds.RemoveAll(x => x.TuyenXe == 1);
    //            }
    //        }
    //    }

    //    public void them()
    //    {
    //        Console.WriteLine("Nhap thong tin doi tuong can them");
    //        VeBusLH ve = new VeBusLH();
    //        ve.Nhap();
    //        int p;
    //        Console.Write("Nhap vao chieu dai tuyen xe tu: ");
    //        while (!int.TryParse(Console.ReadLine(), out p) || p < 0)
    //            Console.Write("Nhap lai chieu dai tuyen xe tu: ");
    //       if(p < ds.Count)
    //        {
    //            ds.Insert(p, ve);
    //        }
    //        else ds.Add(ve); //vi tri cuoi cung

    //    }
    //}
    internal class VeXeBus
    {
        protected byte tuyenxe;
        static int giasan = 5000;
        protected string doituong;

        public byte Tuyenxe { get => tuyenxe; set => tuyenxe = value; }

        //nhap
        public void Nhap()
        {
            Console.Write("Nhap vao tuyen xe:");
            while (!byte.TryParse(Console.ReadLine(), out tuyenxe))
                Console.Write("Nhap lai tuyen xe:");
            Console.Write("Nhap vao doi tuong:");
            doituong = Console.ReadLine();
        }
        //tinh gia ve
        public float TinhGiaVe()
        {
            if (doituong.CompareTo("hoc sinh") == 0 || doituong.CompareTo("sinh vien") == 0)
                return giasan;
            else
                return giasan * 1.2f;
        }
        //xuat
        public void Xuat()
        {
            Console.Write($"{tuyenxe}, {doituong}");
        }
    }
    //khai bao giao dien
    interface IMuaVeThang
    {
        byte SoThang { get; set; }//khai bao thuoc tinh
        float TinhTienGiam();
    }
    //lop dan xuat
    class VeBusLH : VeXeBus, IMuaVeThang
    {
        float sokm;
        byte sothang;
        public byte SoThang { get => sothang; set => sothang = value; }
        public float Sokm { get => sokm; set => sokm = value; }

        //nhap
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap vao chieu dai tuyen xe:");
            while (!float.TryParse(Console.ReadLine(), out sokm))
                Console.Write("Nhap lai chieu dai tuyen xe:");
            Console.Write("Nhap vao so thang:");
            while (!byte.TryParse(Console.ReadLine(), out sothang))
                Console.Write("Nhap lai so thang:");
        }
        //tinh tien giam: cai dat cho phuong thuc o interface
        public float TinhTienGiam()
        {
            if (sothang >= 3 && sokm >= 20)
                return 15 / 100 * base.TinhGiaVe();
            else
                return 10 / 100 * base.TinhGiaVe();
        }
        //tinh gia ve
        public new float TinhGiaVe()
        {
            return base.TinhGiaVe() - TinhTienGiam();
        }
        //xuat
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine($", {sothang}, {TinhGiaVe()}");
        }
    }
    //lop n doi tuong
    class DS_VeBusLH
    {
        List<VeBusLH> ls;
        //nhap
        public void NhapDS()
        {
            ls = new List<VeBusLH>();
            int n;
            Console.Write("Nhap vao so luong ve:");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 3 || n >= 50)
                Console.Write("Nhap lai so luong ve:");
            //nhap n doi tuong trong danh sach
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap thong tin ve thu {0}", i + 1);
                VeBusLH l = new VeBusLH();
                l.Nhap();
                ls.Add(l);
            }
        }
        //xuat
        public void XuatDS()
        {
            foreach (VeBusLH l in ls)
                l.Xuat();
        }
        //dem
        public int Dem()
        {
            float a, b;
            Console.Write("Nhap vao chieu dai tuyen xe tu:");
            while (!float.TryParse(Console.ReadLine(), out a) || a <= 0)
                Console.Write("Nhap lai chieu dai tuyen xe tu:");
            Console.Write("Nhap vao chieu dai tuyen xe den:");
            while (!float.TryParse(Console.ReadLine(), out b) || b < a)
                Console.Write("Nhap lai chieu dai tuyen xe den:");
            //c1
            int c = 0;
            foreach (VeBusLH l in ls)
                if (l.Sokm >= a && l.Sokm <= b)
                    c++;
            //c2
            //c = ls.Count(ve => ve.Sokm >= a && ve.Sokm <= b);
            return c;
        }
        //xoa tat ca
        public void Xoa()
        {
            //c1
            for (int i = 0; i < ls.Count; i++)
                if (ls[i].Tuyenxe == 1)
                {
                    ls.RemoveAt(i);
                    i--;
                }
            //c2
            // ls.RemoveAll (ve =>  ve.Tuyenxe == 1);
        }
        //them doi tuong vao vi tri p
        public void Them()
        {
            Console.WriteLine("Nhap thong tin doi tuong can them:");
            VeBusLH ve = new VeBusLH();
            ve.Nhap();
            int p;
            Console.Write("Nhap vao vi tri can them:");
            while (!int.TryParse(Console.ReadLine(), out p) || p < 0)
                Console.Write("Nhap lai vi tri can them:");
            if (p < ls.Count)
                ls.Insert(p, ve);
            else
                ls.Add(ve);//Console.Write("Vi tri them khong phu hop!");
        }
    }

}
