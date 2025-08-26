using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_T5
{
    internal class Program
    {
        //bai 4.1
        static void Bai4_1()
        {
            PTB1 pt1=new PTB1();
            pt1.Nhap();
            pt1.Xuat();
            pt1.Giai();

            PTB2 pt2 = new PTB2();
            pt2.Nhap();
            pt2.Xuat();
            pt2.Giai();
        }
        static void Main(string[] args)
        {
            Bai4_1();
            Console.ReadKey ();
        }
    }
}
