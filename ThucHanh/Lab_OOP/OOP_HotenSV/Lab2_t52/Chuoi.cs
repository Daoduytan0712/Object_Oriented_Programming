using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_t52
{
    internal class Chuoi
    {
        string s;
        int x, y;
        //khoi tao
        public Chuoi()
        {
            s = "Chao cac em!";
            x = 5;y = 3;
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Red;
        }
        //hien thi
        public void HienThi()
        {
            Console.Clear();
            Console.CursorLeft = x;
            Console.CursorTop = y;
            Console.Write(s);
            Console.CursorVisible = false;
        }
        //chuyen dong
        public void ChuyenDong()
        {
            HienThi();
            while (true)
            {
                ConsoleKeyInfo phim = Console.ReadKey();
                if (phim.Key == ConsoleKey.RightArrow)
                    x++;
                if (phim.Key == ConsoleKey.LeftArrow)
                    x--;
                if (phim.Key == ConsoleKey.UpArrow)
                    y--;
                if (phim.Key == ConsoleKey.DownArrow)
                    y++;
                //xu ly duong bien

                HienThi();
            }
        }
    }
}
