using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Circle
    {
        float r;
        public Circle()
        {
            r = 1;
        }
        public Circle(float r)
        {
            this.r = r;
        }
        //tinh chu vi, dien tich
        public double Cal_perimeter()
        {
            return 2 * r * Math.PI;
        }
        public double Cal_Area()
        {
            return Math.Pow(r,2) * Math.PI;
        }
        //in ra 
        public void Info()
        {
            Console.WriteLine($"BK: {r},CV: {Cal_perimeter()},DT{Cal_Area()}");
        }
        //toan tu +
        public static double operator+(double d,Circle c)
        {
            return d + c.Cal_Area();
        }
        //so sanh < theo chu vi
        public static bool operator <(Circle c1, Circle c2)
        {
            return c1.Cal_perimeter() < c2.Cal_perimeter();
        }
        public static bool operator >(Circle c1, Circle c2)
        {
            return c1.Cal_perimeter() > c2.Cal_perimeter();
        }
    }
    //
    class List_Circle
    {
        int n;
        Circle[] ls;
        //nhap
        public void Input()
        {
            Console.Write("Nhap so luong duong tron:");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 2 || n >= 30)
                Console.Write("Nhap lai so luong duong tron:");
           ls = new Circle[n];
            //
            for (int i = 0; i < n; i++)
            {
                float r;
                Console.Write("Nhap ban kinh duong tron thu {0}:", i + 1);
                while (!float.TryParse(Console.ReadLine(), out r) || r <= 0)
                    Console.Write("Nhap lai ban kinh duong tron thu {0}:", i + 1);
                ls[i] = new Circle(r);
            }
        }
        //xuat ra man hinh
        public void Output()
        {            
            foreach (Circle c in ls)
                c.Info();
        }
        //tong dien tich
        public double Sum_Area()
        {
            double s = 0;
            foreach (Circle c in ls)
                s += c; // c.Cal_Area(); 
            return s;
        }
        //tim duong tron co chu vi lớn nhất, dung toan tử
        public Circle Find_Max()
        {
            Circle max = new Circle();
            max = ls[0];//giai su phan tu dau tien co Chu vi lon nhat
            for (int i = 1; i < ls.Length; i++)
                if (max < ls[i]) //max.Cal_perimeter() < ds[i].Cal_perimeter()
                    max = ls[i];
            return max;
        }
    }
}
