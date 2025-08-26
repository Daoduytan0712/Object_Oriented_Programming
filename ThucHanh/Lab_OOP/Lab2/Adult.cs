using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Adult
    {
        string hoTen;
        double canNang, chieuCao;
        //khoi tao khong tham so
        public Adult()
        {
            hoTen = "Đào Duy Tấn";
            canNang = 55;
            chieuCao = 175;
        }
        //khoi tao co tham so
        public Adult(string hoTen, double canNang, double chieuCao)
        {
            this.hoTen = hoTen;
            this.canNang = canNang;
            this.chieuCao= chieuCao;
        }
        //khoi tao sao chep
        public Adult(Adult a)
        {
            hoTen = a.hoTen;
            canNang= a.canNang;
            chieuCao= a.chieuCao;
        }
        //chi so BMI
        public double BMI()
        {
            return canNang / (chieuCao * chieuCao);
        }
        //Xuat thong tin
        public void Xuat()
        {
            double bmi = BMI();
            Console.WriteLine($"Thong tin va tinh trang suc khoe:\nHo ten: {hoTen}\nCan nang: {canNang} kg\nChieu cao: {chieuCao}m\nChi so BMI: {BMI()}\n");
            //tinh trang suc khoe
            if (bmi < 18.5)
            {
                Console.WriteLine("Tinh trang suc khoe: Thieu can");
                Console.WriteLine($"Ban can tang it nhat {18.5 * (chieuCao * chieuCao) - canNang:F2} kg de co suc khoe tot");
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                Console.WriteLine("Tinh trang suc khoe: Binh thuong");
                Console.WriteLine("Chuc mung ban.");
            }
            else if (bmi >= 25 && bmi < 30)
            {
                Console.WriteLine("Tinh trang suc khoe: Thua can");
                Console.WriteLine($"Ban can giam it nhat {canNang - 24.9 * (chieuCao * chieuCao):F2} kg de co suc khoe tot");
            }
            else
            {
                Console.WriteLine("Tinh trang suc khoe: Beo phi");
                Console.WriteLine($"Ban can giam it nhat {canNang - 24.9 * (chieuCao * chieuCao):F2} kg de co suc khoe tot");
            }
        }


    }
}
