using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Point
    {
        double x, y;
        //khoi tao khong tham so
        public Point()
        {
            x = 0; y = 0;
        }
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        //Xuat
        public void Xuat()
        {
            Console.WriteLine($"Toa do: {x}, {y}"); 
        }
        //cap nhat
        public void Capnhat()
        {
            Console.Write("Nhap toa do x: ");
            while(!double.TryParse(Console.ReadLine(), out x))
                Console.Write("Nhap lai toa do x: ");
            Console.Write("Nhap toa do y: ");
            while (!double.TryParse(Console.ReadLine(), out y))
                Console.Write("Nhap lai toa do y: ");
        }
        //khoang cach
        public double Khoangcach(Point p)
        {
            return Math.Sqrt(Math.Pow(x - p.x, 2) + Math.Pow(y - p.y, 2));
        }
    }
}
