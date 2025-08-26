using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Phanso
    {
        int tuso, mauso;
        //khoi tao khong tham so
        public Phanso()
        {
            tuso = 0;
            mauso = 1;
        }
        //khoi tao co tham so
        public Phanso(int ts, int ms)
        {
            tuso=ts;
            mauso=ms;
        }
        //Khoi tao sao chep
        public Phanso(Phanso ps)
        {
            tuso= ps.tuso;
            mauso= ps.mauso;
        }
        //phuong thuc cong
        public Phanso Cong(Phanso p1, Phanso p2)
        {
            Phanso kq = new Phanso();
            kq.tuso = p1.tuso * p2.mauso + p2.tuso * p1.mauso;
            kq.mauso = p1.mauso * p2.mauso;
            return kq;
        }
        //cong theo cach dung doi tuong mac dinh
        public Phanso Cong1(Phanso p2)
        {
            Phanso kq = new Phanso();
            kq.tuso = tuso * p2.mauso + p2.tuso * mauso;
            kq.mauso = mauso * p2.mauso;
            return kq;
        }
        //Phuong thuc -
        public Phanso Tru(Phanso ps)
        {
            Phanso kq = new Phanso();
            kq.tuso = tuso * ps.mauso - ps.tuso * mauso;
            kq.mauso= mauso*  ps.mauso;
            return kq;
        }
        //Phuong thuc *
        public Phanso Nhan(Phanso ps)
        {
            Phanso kq = new Phanso();
            kq.tuso = tuso * ps.tuso;
            kq.mauso=mauso *ps.mauso;
            return kq;
        }
        //phuong tuc chia
        public Phanso Chia(Phanso ps)
        {
            Phanso kq = new Phanso();
            if (ps.tuso == 0)
                throw new DivideByZeroException("ERROR");
            kq.tuso = tuso * ps.mauso;
            kq. mauso = mauso * ps.tuso;
            return kq;
        }
        //Toan tu Cong
        public static Phanso operator +(Phanso ps1, Phanso ps2)
        {
            Phanso kq = new Phanso();
            kq.tuso = ps1.tuso * ps2.mauso + ps2.tuso * ps1.mauso;
            kq.mauso = ps1.mauso * ps2.mauso;
            return kq;
        }
        //Toan tu -
        public static Phanso operator -(Phanso ps1, Phanso ps2)
        {
            Phanso kq = new Phanso();
            kq.tuso = ps1.tuso * ps2.mauso - ps2.tuso * ps1.mauso;
            kq.mauso = ps1.mauso * ps2.mauso;
            return kq;
        }
        //Toan tu *
        public static bool operator <(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso < p2.tuso * p1.mauso);
        }
        public static bool operator >(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso > p2.tuso * p1.mauso);
        }
        public static bool operator ==(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso == p2.tuso * p1.mauso);
        }
        public static bool operator !=(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso != p2.tuso * p1.mauso);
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
        //phuong thuc rut gon phan so
        public Phanso RutGon()
        {
            //  PhanSo kq = new PhanSo();
            int t = UCLN(tuso, mauso);
            //kq.tuso = tuso / t;
            //kq.mauso = mauso / t;
            //return kq;
            return new Phanso(tuso / t, mauso / t);
        }
        public void HienThi()
        {
            Console.WriteLine($"{tuso}/{mauso}");
        }
        //dung con tro this
        public Phanso RutGon1()
        {
            int t = UCLN(tuso, mauso);
            tuso = tuso / t;
            mauso = mauso / t;
            return this;
        }
    }
}
