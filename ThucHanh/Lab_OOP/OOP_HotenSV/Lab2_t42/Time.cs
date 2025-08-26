using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t42
{
    internal class Time
    {
        //cac thuoc tinh - field, attribute
        int hour, minute, second;
        //phuong thuc khoi tao
        public Time()
        {
            hour = 0;minute = 0; second = 0;
        }
        public Time(int h, int m, int s)
        {
            hour = h;
            minute = m;
            second = s;
        }
  //dong goi thuoc tinh - properties
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
      //truy nhap thuoc tinh hour
        public int Get_Hour() { return hour; }
        public void Set_Hour(int h) { hour = h; }
        //hien thi
        public void Show()
        {
            Console.WriteLine($"{hour}:{minute}:{second}");
        }
    }
}
