using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t52
{
    internal class HCN
    {
        float cd, cr;
        //khoi tao
        public HCN() {  cd = 0.0f; cr = 0.0f;}
        public HCN(float cd, float cr)
        {
            this.cd = cd;
            this.cr = cr;
        }
        public  HCN(HCN h)
        {
            cd = h.cd;
            cr = h.cr;
        }
        //cap nhat
        public void CapNhat()
        {
            Console.Write("Cap nhat chieu dai:");
            while(!float.TryParse(Console.ReadLine(),out cd)||cd<=0)
                Console.Write("Cap nhat lai chieu dai:");
            Console.Write("Cap nhat chieu rong:");
            while (!float.TryParse(Console.ReadLine(), out cr) || cr <= 0)
                Console.Write("Cap nhat lai chieu rong:");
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
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"Chieu dai {cd}, chieu rong {cr}, chu vi {TinhCV()}, dien tich {TinhDT()}");
        }
    }
}
