using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t52
{
    internal class Time
    {
        //khai bao thuoc tinh
        int hour,minute, second;
        //khoi tao khong tham so
        public Time()
        {
            hour = 0;minute = 0; second = 0;
        }
        //khoi tao co tham so
        public Time(int h,int m,int s)
        {
            hour=h;minute=m;second=s;
        }
 //dong goi thuoc tinh de truy xuat ngoai class Time
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        //phuong thuc truy nhap hour ngoai class Time
        public int GetHour() { return hour; }
        public void SetHour(int h) { hour = h; }
        //hien thi
        public void Show()
        {
            Console.WriteLine($"{hour}:{minute}:{second}");
        }
    }
}
