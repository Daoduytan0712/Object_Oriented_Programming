using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Time
    {
        //khai bao
        int hour, minute, second;
        //khoi tao khong tham so
        public Time()
        {
            hour = 0;
            Minute = 0; 
            Second = 0; 
        }
        //khoi tao co tham so
        public Time(int h, int m, int s)
        {
            hour = h;
            Minute = m;
            Second = s;
        }
        //dong goi thuoc tinh
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        
        public int Get_Hour()
        {
            return hour;
        }
        public void SetHour(int i)
        {
            hour = i;
        }
        //hien thi ra man hinh
        public void Show()
        {
            Console.WriteLine("{0} : {1} : {2}", hour, minute, second);
        }
    }
}
