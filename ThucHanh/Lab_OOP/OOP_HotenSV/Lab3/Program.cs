using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Program
    {
        //bai 3.2: khong them class thao tac tren n Circle
        static void Bai3_2()
        {
            //nhap n Circle
            int n;
            Console.Write("Nhap so luong duong tron:");
            while(!int.TryParse(Console.ReadLine(), out n)|| n<=2|| n>=30)
                Console.Write("Nhap lai so luong duong tron:");
            Circle[] ds = new Circle[n];
            //
            for(int i = 0; i < n; i++)
            {
                float r;
                Console.Write("Nhap ban kinh duong tron thu {0}:",i+1);
                while (!float.TryParse(Console.ReadLine(), out r) || r <= 0)
                    Console.Write("Nhap lai ban kinh duong tron thu {0}:", i + 1);
                ds[i] = new Circle(r);
            }
            //xuat ra man hinh
            foreach (Circle c in ds)
                c.Info();
            //tinh tong dien tich dung toan tu +
            double s = 0;
            foreach (Circle c in ds)
                s += c ; // c.Cal_Area(); 
            Console.WriteLine("Tong DT la {0}", s);
            //tim duong tron co chu vi lớn nhất, dung toan tử
            Circle max = new Circle();
            max = ds[0];//giai su phan tu dau tien co Chu vi lon nhat
            for (int i = 1;i<ds.Length;i++) 
                if(max< ds[i]) //max.Cal_perimeter() < ds[i].Cal_perimeter()
                    max = ds[i];
            Console.WriteLine("Duong tron co chu vi lon nhat");
            max.Info();
        }
        //bai 3.2_c2: them class thao tac tren n Circle
        static void Bai3_2_c2()
        {
            List_Circle ls=new List_Circle ();
            ls.Input();
            ls.Output();
            Console.WriteLine("Tong DT {0}",ls.Sum_Area());
            Console.WriteLine("Duong tron co chu vi lon nhat:");
            Circle  c=new Circle();
            c = ls.Find_Max();
            c.Info();
        }
        //bai 3.3
        static void Bai3_3()
        {
            HDHocPhi hd = new HDHocPhi();
            hd.Nhap();
            hd.Xuat();
            Console.WriteLine("Tong so tin chi {0}", hd.TinhTongTC());
        }
        static void Main(string[] args)
        {
            Bai3_3();
            Console.ReadKey();
        }
    }
}
