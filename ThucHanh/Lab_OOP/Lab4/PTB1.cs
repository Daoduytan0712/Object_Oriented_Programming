using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class PTB1
    {
        protected float b, c;
        //khoi tao
        public PTB1()
        {
            b = 0;
            c = 0;
        }
        public PTB1(float b, float c)
        {
            this.b = b;
            this.c = c;
        }
        //Nhap
        public void Nhap()
        {
            Console.WriteLine("Nhap he so b: ");
            while(!float.TryParse(Console.ReadLine(), out b))
            {
                Console.WriteLine("Nhap lai he so b: ");
            }
            Console.WriteLine("Nhap he so c: ");
            while (!float.TryParse(Console.ReadLine(), out c))
            {
                Console.WriteLine("Nhap lai he so c: ");
            }
        }
        //Xuat
        public void Xuat()
        {
            Console.Write($"{b}x + {c} = 0");
        }
        //giai
        public void Giai()
        {
            if(b == 0)
                if (c == 0) 
                    Console.WriteLine("Phuong trinh vo so nghiem");
                else
                    Console.WriteLine("Phuong trinh vo nghiem");
            else
                Console.WriteLine($"Phuong trinh co nghiem x = {-c / b}");
        }
    }
    //Lop dan xuat
    internal class PTB2: PTB1
    {
        float a;
        //khoi tao
        public PTB2():base() //gọi phương thức từ lớp cơ
        {
            a = 0;
        }
        public PTB2(float a, float b, float c) : base(b, c) //gọi phương thức từ lớp cơ sở
        {
            this.a = a;
        }
        //Nhap
        public new void Nhap()
        {
            Console.WriteLine("Nhap he so a: ");
            while (!float.TryParse(Console.ReadLine(), out a))
            {
                Console.WriteLine("Nhap lai he so a: ");
            }
            base.Nhap();
        }
        //Xuat
        public new void Xuat()
        {
            Console.Write($"{a}x^2 + {b}x + {c} = 0");
        }

        //giai
        public new void Giai()
        {
            if (a == 0)
                base.Giai();
            else
            {
                float delta = (b * b) - (4 * a * c);
                if (delta < 0)
                    Console.WriteLine("Phuong trinh vo nghiem");
                else if (delta == 0)
                    Console.WriteLine($"Phuong trinh co nghiem kep x1 = x2 = {-b / (2 * a)}");
                else
                {
                    float x1 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                    float x2 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"Phuong trinh co 2 nghiem phan biet: x1 = {x1}, x2 = {x2}");
                }

            }
                
                
        }
    }
}
