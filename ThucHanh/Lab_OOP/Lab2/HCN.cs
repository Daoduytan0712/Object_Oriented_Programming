using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class HCN
    {
        float cd, cr;
        //khoi tao khong tham so
        public HCN()
        {
            cd = 0;
            cr = 0;
        }
        //khoi tao co tham so
        public HCN(float cd, float cr)
        {
            this.cd = cd;
            this.cr = cr;
        }
        //khoi tao sao chep
        public HCN(HCN h)
        {
            cd = h.cd;
            cr = h.cr;
        }
        //cap nhat
        public void Capnhat()
        {
            Console.Write("Nhap chieu dai: ");
            while (!float.TryParse(Console.ReadLine(), out cd) || cd <= 0)
                Console.Write("Nhap lai chieu dai: ");
            Console.WriteLine("Nhap chieu rong: ");
            while(!float.TryParse(Console.ReadLine(),out cr) || cr <= 0)
                Console.Write("Nhap lai chieu rong: ");
        }
        //tinh cv, DT
        public float chuvi()
        {
            return (cd + cr) * 2;
        }
        public float DienTich()
        {
            return cd * cr;
        }
        //Xuat
        public void Xuat()
        {
            Console.WriteLine($"{cd}\t {cr}\t {chuvi()}\t {DienTich()}");
        }
    }
}
