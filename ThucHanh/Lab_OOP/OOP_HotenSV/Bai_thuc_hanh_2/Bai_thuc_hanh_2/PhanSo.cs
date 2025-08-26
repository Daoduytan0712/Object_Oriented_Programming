using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class PhanSo
    {
        int tuso, mauso;
        public PhanSo()
        {
            tuso = 0;
            mauso = 1;
        }
        //
        public PhanSo(int ts, int ms)
        {
            tuso = ts;
            mauso = ms;
        }
        //
        public PhanSo(PhanSo ps)
        {
            tuso = ps.tuso;
            mauso = ps.mauso;
        }
        //
        public PhanSo Cong(PhanSo p1, PhanSo p2)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = p1.tuso * p2.mauso + p2.tuso * p1.mauso;
            kq.mauso = p1.mauso * p2.mauso;
            return kq;
        }
        public PhanSo Cong2(PhanSo p1)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = tuso * p1.mauso + p1.tuso * mauso;
            kq.mauso = mauso * p1.mauso;
            return kq;
        }

        public PhanSo Tru(PhanSo p1)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = Math.Abs(tuso * p1.mauso - p1.tuso * mauso);
            kq.mauso = mauso * p1.mauso;
            return kq;
        }
        //
        public PhanSo Nhan(PhanSo p1)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = tuso * p1.tuso;
            kq.mauso = mauso * p1.mauso;
            return kq;
        }
        //
        public PhanSo Chia(PhanSo p1)
        {
            PhanSo kq = new PhanSo();
            kq.tuso = tuso * p1.mauso;
            kq.mauso = mauso * p1.tuso;
            return kq;
        }
        int UCLN(int x, int y)
        {
            while (x != y)
            {
                if (x > y)
                {
                    x -= y;
                }
                else if (x < y)
                {
                    y -= x;
                }
            }
            return x;
        }
        public PhanSo RutGon()
        {
            PhanSo kq = new PhanSo();
            int t = UCLN(tuso, mauso);
            try
            {
                kq.tuso = tuso / t;
                kq.mauso = mauso / t;
                return kq;
            }
            catch (Exception e)
            {
                return kq;
            }
        }
        //
        public void Xuat()
        {
            Console.Write($"{tuso}/{mauso}");
        }
    }
}
