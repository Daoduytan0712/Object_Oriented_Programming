using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t5
{
    internal class Time
    {
        //khai bao thuoc tinh - field, attribute
        int h, m, s;
        //khoi tao khong tham so
        public Time()
        {
            h = 0; m = 0; s = 0;
        }
        //khoi tao co tham so
        public Time (int h1, int m1, int s1)
        {
            h = h1;m = m1;s = s1;
        }
        //dong goi thuoc tinh m, s
        public int M { get => m; set => m = value; }
        public int S { get => s; set => s = value; }
        //phuong thuc truy nhap thuoc tinh h
        public int Get_h() { return h; }
        public void Set_h(int h) { this.h = h; }
        //phuong thuc hien thi
        public void HienThi()
        {           
            Console.WriteLine($"{h}:{m}:{s}");
        }
    }
}
