using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t42
{
    internal class HCN
    {
        float cd, cr;
        //khoi tao
        public HCN() //khoi tao khong tham so
        {
            cd = 0; cr=0;
        }
        public HCN(float cd, float cr) //khoi tao co tham so
        {
            this.cd = cd;
            this.cr = cr;
        }
        public HCN(HCN h)//khoi tao sao chep
        {
            cd = h.cd; cr= h.cr;
        }
        //cap nhat gia tri
        public void CapNhat()
        {
            Console.Write("Nhap chieu dai:");
            while(!float.TryParse(Console.ReadLine(), out cd) || cd<=0)
                Console.Write("Nhap lai chieu dai:");
            Console.Write("Nhap chieu rong:");
            while (!float.TryParse(Console.ReadLine(), out cr) || cr <= 0)
                Console.Write("Nhap lai chieu rong:");
        }
        //tinh chu vi, dien tich
        public float TinhCV()
        {
            return (cd + cr) * 2;
        }
        public float TinhDT()
        {
            return cd * cr;
        }
        //xuat thong tin
        public void Xuat()
        {
            Console.WriteLine ($"Chieu dai {cd}, chieu rong {cr}, chu vi {TinhCV()}, dien tich {TinhDT()}");
        }
    }
}
