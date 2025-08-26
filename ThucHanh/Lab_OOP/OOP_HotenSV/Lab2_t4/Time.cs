using System;

namespace Lab2_t4
{
    internal class Time
    {
        //khai bao thuoc tinh
        int hour,minute,second;
        //khoi tao khong tham so
        public Time()
        {
            hour = 0;minute = 0;second = 0;
        }
        //khoi tao co tham so
        public Time(int h, int m,int s)
        {
            hour = h;minute = m;second = s;
        }
        //dong goi thuoc tinh
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        //phuong thuc truy nhap
        public int Get_h() {  return hour; }
        public void Set_h(int h) { hour = h; }
        //phuong thuc hien thi
        public void HienThi()
        {
            Console.WriteLine($"{hour}:{minute}:{second}");
        }
    }
}
