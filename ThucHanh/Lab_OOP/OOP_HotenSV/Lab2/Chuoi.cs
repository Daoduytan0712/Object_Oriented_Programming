using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Chuoi
    {
        string s;
        int x, y;
        //khoi tao khong tham so
        public Chuoi()
        {
            s = "Chao cac em!";
            x = 5; y = 3;
            Console.BackgroundColor = ConsoleColor.Blue;//mau nen
            Console.ForegroundColor = ConsoleColor.White;
        }
        public void HienThi()
        {
            Console.Clear();
            Console.CursorLeft = x;
            Console.CursorTop = y;
            Console.Write(s);
            Console.CursorVisible = false;
        }
        //
        public void ChuyenDong()
        {
            HienThi();
            while (true)
            {
                ConsoleKeyInfo phim = Console.ReadKey();
                if (phim.Key == ConsoleKey.LeftArrow)                
                    x--;                
                else if (phim.Key == ConsoleKey.RightArrow)                
                    x++;                
                else if (phim.Key == ConsoleKey.UpArrow)                
                    y--;                
                else if (phim.Key == ConsoleKey.DownArrow)                
                    y++;                
                else if (phim.Key == ConsoleKey.Escape)                
                    break;
                
                //xu ly duong bien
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
