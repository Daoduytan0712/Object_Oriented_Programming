using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Circle
    {
        float radius;
        //khoi tao khong tham so
        public Circle()
        {
            radius = 1;
        }
        //khoi tao co tham so
        public Circle(float r)
        {
            radius = r;
        } 
        //chu vi duong tron
        public double Cal_Perimeter()
        {
            return radius * 2 *Math.PI;
        }
        //dien tich duong tron
        public double Cal_Area()
        {
            return radius* radius * Math.PI;
        }
        //in thong tin
        public void Info()
        {
            Console.WriteLine($"Ban kinh: {radius}\t Chu vi: {Cal_Perimeter()}\t Dien tich: {Cal_Area()}");
        }

        //Toan tu +
        public static double operator+(double d, Circle c)
        {
            return d + c.Cal_Area();
        }
        //Toan tu <
        public static bool operator<(Circle c1, Circle c2)
        {
            return c1.Cal_Perimeter() < c2.Cal_Perimeter();
        }
        public static bool operator >(Circle c1, Circle c2)
        {
            return c1.Cal_Perimeter() > c2.Cal_Perimeter();
        }
    }
}
