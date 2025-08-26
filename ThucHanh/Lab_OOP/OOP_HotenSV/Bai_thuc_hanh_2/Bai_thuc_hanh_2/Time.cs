using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class Time
    {
        int hour, minute, second;
        //phuong thuc khoi tao
        public Time()
        {
            hour = 0;
            minute = 0;
            second = 0;
        }
        public Time(int h, int m, int s)
        {
            hour = h;
            minute = m;
            second = s;
        }

        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        //phuong thuc truy nhap vao thuoc tinh hour
        public int GetHour() // Cach 1
        {
            return hour;
        }
        public void SetHour(int h) // Cach 2
        {
            hour = h;
        }
        // 
        public void Show()
        {
            Console.WriteLine($"{hour}:{minute}:{second}");
        }
    }
}
