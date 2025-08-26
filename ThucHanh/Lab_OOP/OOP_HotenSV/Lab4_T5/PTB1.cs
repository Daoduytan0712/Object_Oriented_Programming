using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_T5
{
    internal class PTB1
    {
        protected float b, c;
        //khởi tạo
        public PTB1()
        {
            b = 0; c = 0;
        }
        public PTB1(float b, float c)
        {
            this.b = b;
            this.c = c;
        }
        //nhap
        public void Nhap()
        {
            Console.Write("Nhap he so b,c:");
            while (!float.TryParse(Console.ReadLine(), out b))
                Console.Write("Nhap lai he so b:");
            while (!float.TryParse(Console.ReadLine(), out c))
                Console.Write("Nhap lai he so c:");
        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"{b}x + {c} = 0");
        }
        //giai
        public void Giai()
        {
            if (b == 0)
                if (c == 0)
                    Console.WriteLine("PT VSN!");
                else
                    Console.WriteLine("PT VN!");
            else
                Console.WriteLine($"PT co nghiem x = {-c / b}");
        }
    }
    //lớp dẫn xuất
    class PTB2 : PTB1
    {
        float a;       
        public PTB2():base() {
            a = 0;            
        }
        public PTB2(float a,float b,float c):base(b,c) { 
            this.a= a;
        }
        //nhap: cơ chế định nghĩa lại
        public new void Nhap() {
            Console.Write("Nhap he so a:");
            while (!float.TryParse(Console.ReadLine(), out a))
                Console.Write("Nhap lai he so a:");
           base.Nhap();
        }
        //xuat
        public new void Xuat() { 
            Console.WriteLine ($"{a}x^2 + {b}x + {c} = 0"); 
        }
        //giai
        public new void Giai() {
            float delta;
            if (a==0)
                base.Giai();
            else
            {
                delta=b*b -(4*a*c);
                if (delta < 0)
                    Console.WriteLine("PT VN!");
                else if(delta == 0)
                {
                    float x = -b / (2 * a);
                    Console.WriteLine($"PT co nghiem kep x1 = x2 = {x}");
                }
                else
                {
                    float x1 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                    float x2 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"PT co 2 nghiem x1 = {x1}, x2 = {x2}");
                }
            }
           
        }
    }
}
