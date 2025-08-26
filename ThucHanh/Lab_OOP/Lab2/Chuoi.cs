using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Chuoi
    {
        string s;
        int x, y;
        //khoi tao khong tham so
        public Chuoi()
        {
            s = "I love VietNam"; x = 7; y = 3;
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        //Hien Thi
        public void HienThi()
        {
            Console.Clear();
            Console.CursorLeft = x;
            Console.CursorTop = y;
            Console.Write(s);
            Console.CursorVisible = false;
        }
        //ham chuyen dong
        public void Chuyendong()
        {
            HienThi();
            while (true)
            {
                ConsoleKeyInfo phim = Console.ReadKey();
                if (phim.Key == ConsoleKey.LeftArrow)
                    x--;
                if (phim.Key == ConsoleKey.RightArrow)
                    x++;
                if (phim.Key == ConsoleKey.UpArrow)
                    y--;
                if (phim.Key == ConsoleKey.DownArrow)
                    y++;
                if (phim.Key == ConsoleKey.Escape)
                    break;

                //Xu ly duong bien
                if (x == 0)
                    x = Console.WindowWidth - s.Length;
                else if (y == 0)
                    y = Console.WindowHeight - 1;
                else if (x == Console.WindowWidth)
                    x = 0;
                else if (y == Console.WindowHeight)
                    y = 0;
                HienThi();
            }

            }
    }
}
