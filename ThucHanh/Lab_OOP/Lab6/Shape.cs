using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab6
{
    public abstract class Shape
    {
        public string tenHinh { get; set; }
        public Shape(string th = "hinh vuong")
        {
            tenHinh = th;
        }
        public abstract float tinhDienTich();
    }
    public interface IPaint
    {
        float donGiaVe1DonVi { get; set; }
        float tinhDonGia(float dienTich);
    }
    public class Rectangle : Shape, IPaint, IComparable<Rectangle>
    {
        public float chieuDai { get; set; }
        public float chieuRong { get; set; }
        public float donGiaVe1DonVi { get; set; }
        public Rectangle(string th, float cd, float cr, float dgv)
            : base(th)
        {
            chieuDai = cd;
            chieuRong = cr;
            donGiaVe1DonVi = dgv;
        }
        public override float tinhDienTich()
        {
            return chieuDai * chieuRong;
        }
        public float tinhDonGia(float dienTich)
        {
            return dienTich * donGiaVe1DonVi;
        }
        public int CompareTo(Rectangle other)
        {
            return other.tinhDonGia(tinhDienTich()).CompareTo(this.tinhDonGia(tinhDienTich()));
        }
        public void xuatThongTin()
        {
            float dt = tinhDienTich();
            float chiPhi = tinhDonGia(dt);
            Console.WriteLine($"Ten hinh: {tenHinh}, dien tich: {dt}, chi phi ve: {chiPhi}");
        }
    }
    class DS_Shape
    {
        List<Shape> ds = new List<Shape>();
        public void nhap()
        {
            int n;
            Console.Write("Nhap so luong hinh (2 <= n <= 10): ");
            while(!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 10)
            {
                Console.Write("Nhap lai so luong hinh (2 <= n <= 10): ");
            }
            ds = new List<Shape>(n);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"nhap thong tin hinh thu {i + 1}:");
                Console.Write("Ten: ");
                string ten = Console.ReadLine();
                Console.Write("Chieu dai: ");
                float cd = float.Parse(Console.ReadLine());
                Console.Write("Chieu rong: ");
                float cr = float.Parse(Console.ReadLine());
                Console.Write("Don gia ve 1 don vi: ");
                float dgv = float.Parse(Console.ReadLine());
                ds.Add(new Rectangle(ten, cd, cr, dgv));
            }
        }
        public void xuat()
        {
            ds.Sort((a, b) =>
            {
                if (a is Rectangle ra && b is Rectangle rb)
                {
                    return rb.tinhDonGia(rb.tinhDienTich()).CompareTo(ra.tinhDonGia(ra.tinhDienTich()));
                }
                return 0;
            });

            Console.WriteLine("\nDanh sach hinh chu nhat duoc sap xep giam dan theo chi phi ve: ");
            foreach (var hinh in ds)
            {
                if (hinh is Rectangle rectangle)
                {
                    rectangle.xuatThongTin();
                }
            }
        }

        public void xoa()
        {
            Console.Write("\nNhap dien tich hinh chu nhat nho nhat de xoa x: ");
            float x= float.Parse(Console.ReadLine());
            var hinhDeXoa = ds.FirstOrDefault(r => r.tinhDienTich() < x);
            if (hinhDeXoa != null)
            {
                ds.Remove(hinhDeXoa);
                Console.WriteLine("Hinh chu nhat da xoa");
            }
            else
            {
                Console.WriteLine("Khong co hinh chu nhat de xoa");
            }
        }

        public void them()
        {
            Console.Write("\nNhap vi tri hinh chu nhat can them vao: ");
            int viTri = int.Parse(Console.ReadLine());
            if (viTri < 0 || viTri > ds.Count)
            {
                Console.WriteLine("Vi tri khong phu hop");
            }
            else
            {
                Console.Write("Ten: ");
                string ten = Console.ReadLine();
                Console.Write("Chieu dai: ");
                float cd = float.Parse(Console.ReadLine());
                Console.Write("Chieu rong: ");
                float cr = float.Parse(Console.ReadLine());
                Console.Write("Don gia ve 1 don vi: ");
                float dgv = float.Parse(Console.ReadLine());
                ds.Add(new Rectangle(ten, cd, cr, dgv));

            }
        }

        public float tongChiPhi()
        {
            float tong = 0;
            foreach (var hinh in ds)
            {
                if (hinh is Rectangle rectangle)
                {
                    tong += rectangle.tinhDonGia(rectangle.tinhDienTich());
                }
            }
            return tong;
        }
    }
}
