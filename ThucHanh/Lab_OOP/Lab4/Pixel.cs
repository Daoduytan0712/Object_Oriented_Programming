using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Pixel
    {
        protected int x;
        protected int y;

        //khoi tao khong tham so
        public Pixel()
        {
            x = 0; y = 0;
        }
        //Khoi tao co tham so;
        public Pixel(int x, int y)
        {
            this.x = x; this.y = y;
        }

        //Xuat ki tu 'o' tai vi tri x, y
        public virtual void Xuat()
        /*virtual được dùng trong lớp cha để đánh dấu rằng phương thức này có thể bị lớp con ghi đè lại bằng override.
            Nếu không có virtual, thì lớp con không thể dùng override để thay đổi hành vi của phương thức đó.*/
        {
            Console.SetCursorPosition(x, y); //Di chuyển con trỏ in (cursor) trong cửa sổ console đến vị trí có tọa độ (x, y)
            Console.Write("o");
        }

    }
    //Lớp dẫn xuất
    class Colored_Pixel: Pixel
    {
        private ConsoleColor c;
        //Khoi tao khong tham so
        public Colored_Pixel() : base()
        {
            c = ConsoleColor.Yellow;
        }
        
        //khoi tao co tham so
        public Colored_Pixel(int x, int y, ConsoleColor c):base(x, y)
        {
            this.c = c;
        }

        public override void Xuat ()
        {
            //override: Đây là từ khóa quan trọng — nó cho biết rằng phương thức này ghi đè (override) một phương thức Draw() đã được định nghĩa trong lớp cha (Pixel).
            Console.ForegroundColor = c; //Thay đổi màu chữ trong console thành màu c
            Console.SetCursorPosition(x, y); //Di chuyển con trỏ in (cursor) trong cửa sổ console đến vị trí có tọa độ (x, y)
            Console.Write("o");
            Console.ResetColor(); //Đặt lại màu chữ về mặc định
        }
    }
}
