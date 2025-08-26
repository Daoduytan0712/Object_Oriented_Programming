using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class Point
    {
        int x, y;
        //
        public Point()
        {
            x = 0; y = 0;
        }
        //
        public Point(int x, int y)
        {
            this.x = x; this.y = y;
        }
        //
        public void Xuat()
        {
            Console.Write($"({x},{y})");
        }
        //
        public double KhoangCach(Point p1, Point p2)
        {
            double kq;
            kq = Math.Sqrt(Math.Pow(Math.Abs(p2.x - p1.x), 2) + Math.Pow(Math.Abs(p2.y - p1.y), 2));
            return kq;
        }
    }
}
