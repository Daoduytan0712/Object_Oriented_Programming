using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t52
{
    internal class PhanSo
    {
        int tuso, mauso;
        //khoi tao
        public PhanSo(int ts=0,int ms=1)
        {
            tuso = ts;mauso = ms;
        }
        public PhanSo(PhanSo ps)
        {
            tuso=ps.tuso;mauso=ps.mauso;
        }
        //phuong thuc cong 2 phan so: kg dung this
        public PhanSo Cong(PhanSo p1,PhanSo p2)
        {
            PhanSo kq=new PhanSo();
            kq.tuso = p1.tuso*p2.mauso + p2.tuso*p1.mauso;
            kq.mauso = p1.mauso*p2.mauso;
            return kq;
        }
        //phuong thuc cong 2 phan so: co dung this
        public PhanSo Cong1(PhanSo p2)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = tuso * p2.mauso + p2.tuso * mauso;
            kq.mauso = mauso * p2.mauso;
            return kq;
        }
        //toan tu +
        public static PhanSo operator+(PhanSo p1, PhanSo p2)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = p1.tuso * p2.mauso + p2.tuso * p1.mauso;
            kq.mauso = p1.mauso * p2.mauso;
            return kq;
        }
        //toan tu so sanh >,<
        public static bool operator >(PhanSo p1, PhanSo p2)
        {
            return p1.tuso * p2.mauso > p2.tuso * p1.mauso;
        }
        public static bool operator <(PhanSo p1, PhanSo p2)
        {
            return p1.tuso * p2.mauso < p2.tuso * p1.mauso;
        }
        //toan tu so sanh ==,!=
        public static bool operator ==(PhanSo p1, PhanSo p2)
        {
            return p1.tuso * p2.mauso == p2.tuso * p1.mauso;
        }
        public static bool operator !=(PhanSo p1, PhanSo p2)
        {
            return p1.tuso * p2.mauso != p2.tuso * p1.mauso;
        }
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
        //rut gon
        public PhanSo RutGon()
        {
          //  PhanSo kq=new PhanSo();
            int t=UCLN(tuso, mauso);
         //   kq.tuso = tuso / t;
          //  kq.mauso= mauso / t;
            return new PhanSo(tuso/t,mauso/t);
        }
        //rut gon tra ve con this
        public PhanSo RutGon1()
        {
            int t = UCLN(tuso, mauso);
            tuso = tuso / t;
            mauso= mauso / t;
            return this;
        }
        
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"{tuso}/{mauso}");
        }
    }
}
