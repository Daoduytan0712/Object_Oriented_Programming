using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Program
    {
        static void Bai1_1()
        {
            //khai bao bien
            string hoten;
            bool gtnam;
            DateTime ngaysinh;

            //nhap du lieu
            Console.Write("Nhap ho ten: ");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh: ");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            Console.Write("Nhap gioi tinh (true - nam, false - nu): ");
            gtnam = Convert.ToBoolean(Console.ReadLine()); ;
            //Xuat du lieu
            if (gtnam)
                Console.WriteLine($"{hoten} \t {ngaysinh.ToShortDateString()} \t Nam");
            else Console.WriteLine($"{hoten} \t {ngaysinh.ToShortDateString()} \t Nu");
        }
        //bai1_2
        static void Bai1_2()
        {
            string hoten;
            DateTime ngaysinh;
            Console.Write("Nhap ho ten: ");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh: ");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            //tinh tuoi
            int tuoi = DateTime.Today.Year - ngaysinh.Year;
            Console.WriteLine("{0} {1}", hoten, tuoi);
        }
        static void Bai1_3()
        {
            byte sogio;
            float luong, tienluong;
            Console.Write("Nhap so gio lam: ");
            while (!byte.TryParse(Console.ReadLine(), out sogio) || sogio > 24)
                Console.Write("Nhap lai so gio lam: ");
            Console.Write("Nhap luong 1 gio lam: ");
            while (!float.TryParse(Console.ReadLine(), out luong) || luong < 0 || luong > 50)
                Console.Write("Nhap lai luong 1 gio lam: ");
            //tinh tien li=uong
            if (sogio <= 8)
                tienluong = sogio * luong;
            else tienluong = 8 * luong + (sogio - 8) * luong * (float)1.5;
            Console.WriteLine("Tien luong 1 ngay la {0}", tienluong);
        }
        //bai1_4
        static void Bai1_4()
        {
            int a, b;
            char c;
            float? kq = null;
            Console.Write("Nhap so nguyen thu 1");
            while (!int.TryParse(Console.ReadLine(), out a))
                Console.Write("Nhap lai so nguyen thu 1");
            Console.Write("Nhap so nguyen thu 2:");
            while (!int.TryParse(Console.ReadLine(), out b))
                Console.Write("Nhap lai so nguyen thu 2");
            Console.Write("Nhap ky hieu phep toan (+ , -, *, /)");
            while (!char.TryParse(Console.ReadLine(), out c) || (c != '+' && c != '-' && c != '*' && c != '/'))
                Console.Write("Nhap lai ky hieu phep toan (+ , -, *, /)");
            switch (c)
            {
                case '+': kq = a + b; break;
                case '-': kq = a - b; break;
                case '*': kq = a * b; break;
                case '/':
                    if (b != 0)
                        kq = (float)a / b;
                    else Console.Write("Loi chia 0");
                    break;
            }
            Console.WriteLine($"{a} {c} {b} = {kq}");
        }
        //bai 1_5
        static void Bai1_5()
        {
            string pass;
            byte count = 0;
            do
            {
                Console.Write("Nhap mat khau: ");
                pass = Console.ReadLine();
                count++;
                if (pass == "123")
                {
                    Console.WriteLine("dang nhap thanh cong.");
                    break;
                }
                else Console.WriteLine("Mat khau khong hop le.");
            } while (count < 3);
        }
        //bai 1_6
        // KT Boi
        static bool KTBoi(int x, int y)
        {
            return (x % y == 0);
        }

        // Hoan Doi
        static void Swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        // UCLN - Eculid
        static int GCD(int x, int y)
        {
            while (y != 0)
            {
                int temp = y;
                y = x % y;
                x = temp;
            }
            return Math.Abs(x);
        }
        //ham main
        static void Bai1_6()
        {
            int x, y;
            Console.Write("Nhap so nguyen x: ");
            x = int.Parse(Console.ReadLine());

            Console.Write("Nhap so nguyen y: ");
            y = int.Parse(Console.ReadLine());

            // kiem tra boi
            if (KTBoi(x, y))
                Console.WriteLine($"{x} la boi so cua {y}.");
            else
                Console.WriteLine($"{x} khong phai la boi so cua {y}.");

            // Swap
            Swap(ref x, ref y);
            Console.WriteLine($"Sau khi hoan doi: x = {x}, y = {y}");

            // Tìm USCLN
            int gcd = GCD(x, y);
            Console.WriteLine($"Uoc chung lon nhat cua {x} va {y} la: {gcd}");
        }
        //Bai 1_7
        static void Bai1_7()
        {
            int n;
            int[] a;
            Console.Write("Nhap so phan tu cua day so: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 3 || n > 20)
                Console.Write("Nhap lai so phan tu:");
            a = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[{i}]:");
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            //sap xep
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (a[i] > a[j])
                        Swap(ref a[i], ref a[j]); ;
            //Xuat mang
            //for(int i = 0;i<n; i++)
            //    Console.Write("0", a[i]);
            foreach (int x in a)
                Console.Write("{0} ", x);
        }
        //Bai1_8
        static void Bai1_8()
        {
            int nam;
            Console.Write("Nhap nam can kiem tra:");
            nam = Convert.ToInt32(Console.ReadLine());
            if (nam % 400 == 0 || (nam % 4 == 0 && nam % 100 != 0))
                Console.WriteLine($"Nam {nam} la nam nhuan.");
            else Console.WriteLine($"Nam {nam} khong phai la nam nhuan.");
        }
        //Bai1_9
        static void Bai1_9()
        {
            char kitu;
            Console.Write("Nhap vao 1 ki tu: ");
            kitu = Convert.ToChar(Console.ReadLine());
            switch (kitu)
            {
                //nguyen am
                case 'u':
                case 'e':
                case 'o':
                case 'a':
                case 'i':
                    Console.WriteLine("Day la nguyen am.");
                    break;
                //phu am
                case 'b':
                case 'c':
                case 'd':
                case 'f':
                case 'g':
                case 'h':
                case 'j':
                case 'k':
                case 'l':
                case 'm':
                case 'q':
                case 'r':
                case 's':
                case 't':
                case 'v':
                case 'w':
                case 'x':
                case 'y':
                case 'z':
                    Console.WriteLine("Day la phu am");
                    break;
                //so
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    Console.WriteLine("Day la chu so.");
                    break;
                default:
                    Console.WriteLine("Ki tu nhap khong hop le.");
                    break;
            }
        }
        //Bai1_10
        static void Bai1_10()
        {
            int n, p;
            double m;
            Console.Write("Nhap so nam muon tinh: ");
            n = int.Parse(Console.ReadLine());
            Console.Write("Nhap dan so hien tai: ");
            p = int.Parse(Console.ReadLine());
            Console.Write("Nhap ti le tang dan so hang nam: ");
            m = double.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                p += (int)(p * (m / 100));
            }

            Console.WriteLine($"Dan so sau {n} nam la: {p}");
        }
        //Bai1_11
        static void Bai1_11()
        {
            Console.WriteLine("Cau a: 15, 10");
            Console.WriteLine("Cau b: 1,0");
            Console.WriteLine("Cau c: Loi bien dich. (Vi chua chuyen doi kieu du lieu)");
            Console.WriteLine("Cau d: Loi! (Vi bien chk chua duoc khoi tao gia tri truoc)");
            Console.WriteLine("Cau e: 1");
        }
        static void Main(string[] args)
        {
            byte choose;
            while (true)
            {
                Console.Write("\nChon bai de chay: ");
                choose = Convert.ToByte(Console.ReadLine());
                if (choose > 11) break;
                switch (choose)
                {
                    case 1:
                        Bai1_1(); break;
                    case 2:
                        Bai1_2(); break;
                    case 3:
                        Bai1_3(); break;
                    case 4:
                        Bai1_4(); break;
                    case 5:
                        Bai1_5(); break;
                    case 6:
                        Bai1_6(); break;
                    case 7:
                        Bai1_7(); break;
                    case 8:
                        Bai1_8(); break;
                    case 9:
                        Bai1_9(); break;
                    case 10:
                        Bai1_10(); break;
                    case 11:
                        Bai1_11(); break;
                }
            }
            Console.ReadKey();
        }
    }
}
