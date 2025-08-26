using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class Adult
    {
        string hoten;
        double cannang, chieucao;
        //
        public Adult()
        {
            hoten = "Nguyễn Hữu Trọng";
            cannang = 68;
            chieucao = 1.71;
        }
        //
        public Adult(string ht, double cn, double cc)
        {
            hoten = ht;
            cannang = cn;
            chieucao = cc;
        }
        //
        public Adult(Adult adult)
        {
            adult.hoten = hoten;
            adult.cannang = cannang;
            adult.chieucao = chieucao;
        }
        //
        public void Xuat()
        {
            Console.Write($"Họ tên: {hoten}\nCân nặng: {cannang:F2}kg\nChiều cao: {chieucao:F2}m");
            double BMI = cannang / Math.Pow(chieucao, 2);
            Console.Write("\nTình trạng sức khỏe: ");
            if(BMI < 18.5)
            {
                Console.Write("Thiếu cân!");
            }
            else if(BMI <= 25)
            {
                Console.Write("Sức khỏe tốt!");
            }else if(BMI < 30)
            {
                Console.Write("Thừa cân!");
            }
            else
            {
                Console.Write("Béo phì!");
            }
        }
        //
        public void CanNang()
        {
            double BMI = cannang / Math.Pow(chieucao, 2);
            if(BMI < 18.5)
            {
                double cannang1 = (18.5 * cannang) / BMI;
                Console.Write($"\nSố cân cần tăng để có sức khỏe tốt: {(cannang - cannang1):F2}");
            }else if (BMI > 25)
            {
                double cannang2 = (25 * cannang) / BMI;
                Console.Write($"\nSố cân cần giảm để có sức khỏe tốt: {(cannang2 - cannang):F2}");
            }
        }
    }
}
