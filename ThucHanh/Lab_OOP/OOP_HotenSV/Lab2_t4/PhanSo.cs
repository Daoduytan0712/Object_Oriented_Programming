using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t4
{
    internal class PhanSo
    {
        int ts, ms;
        //khoi tao
        public PhanSo()
        {
            ts = 0;ms = 1;
        }
        public PhanSo(int ts, int ms)
        {
            this.ts = ts;
            this.ms = ms;
        }
        public PhanSo(PhanSo ps)
        {
            ts = ps.ts;ms = ps.ms;
        }

        //cong khong dung doi tuong mac dinh
        public PhanSo Cong(PhanSo p1, PhanSo p2)
        {
            PhanSo kq=new PhanSo();
            kq.ts = p1.ts * p2.ms + p2.ts * p1.ms;
            kq.ms = p1.ms*p2.ms;
            return kq;
        }
        //cong co dung doi tuong mac dinh
        public PhanSo Cong1(PhanSo ps)
        {
            PhanSo kq = new PhanSo();
            kq.ts = ts * ps.ms + ps.ts * ms;
            kq.ms = ms * ps.ms;
            return kq;
        }
        //Tru, Nhan, Chia
       
        //tim uoc chung lon nhat
        int UCLN(int x, int y)
        {
            while (x != y)
            {
                if (x > y)
                    x -= y;
                else if (x < y)
                    y -= x;
            }
            return x;
        }
        //phuong thuc rut gon phan so
        public PhanSo RutGon()
        {
            PhanSo kq = new PhanSo();
            int t = UCLN(ts, ms);
            kq.ts = ts / t;
            kq.ms = ms / t;
            return kq;            
        }
        //hien thi phan so
        public void HienThi()
        {
            Console.Write($"{ts}/{ms}");
        }
    }
}
