using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t5
{
    internal class Chuoi
    {
        string s;
        int x, y;
        //khoi tao khong tham so
        public Chuoi()
        {
            s = "Chao cac em!";
            x = 5;y = 3;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        //hien thi chuoi o vi tri x,y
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
            while (true) { 
                ConsoleKeyInfo phim = Console.ReadKey();
                if (phim.Key == ConsoleKey.RightArrow)
                    x++;
                if (phim.Key == ConsoleKey.LeftArrow)
                    x--;
                if (phim.Key == ConsoleKey.UpArrow)
                    y--;
                if (phim.Key == ConsoleKey.DownArrow)
                    y++;
                //xu ly bien

                HienThi();
            }
        }
    }
}
