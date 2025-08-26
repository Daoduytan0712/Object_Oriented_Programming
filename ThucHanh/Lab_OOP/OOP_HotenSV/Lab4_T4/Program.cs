using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_T4
{
    internal class Program
    {
        //bai 4.1
        static void Bai4_1()
        {
            PTB1 pt=new PTB1();
            pt.Nhap();
            pt.Xuat();
            pt.Giai();

            PTB2 pt2 = new PTB2();
            pt2.Nhap();
            pt2.Xuat();
            pt2.Giai();
        }
        static void Main(string[] args)
        {
            Bai4_1();
            Console.ReadKey();
        }
    }
}
