using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Adult
    {
        string hoTen, sucKhoe;
        double canNang, chieuCao, tuoi;
        //khoi tao khong tham so
        public Adult()
        {
            hoTen = "Đào Duy Tấn";
            canNang = 55;
            chieuCao = 175;
            sucKhoe = "Tot";
            tuoi = 18;
        }
        //khoi tao co tham so
        public Adult(string hoTen, double canNang, double chieuCao, string sucKhoe, int tuoi)
        {
            this.hoTen = hoTen;
            this.canNang = canNang;
            this.chieuCao = chieuCao;
            this.tuoi = tuoi;
            this.sucKhoe = sucKhoe;
        }
        //khoi tao sao chep
        public Adult(Adult a)
        {
            hoTen = a.hoTen;
            canNang = a.canNang;
            chieuCao = a.chieuCao;
            tuoi = a.tuoi;
            sucKhoe= a.sucKhoe; 
        }
        //chi so BMI
        public double BMI()
        {
            return canNang / (chieuCao * chieuCao);
        }
        // Nhập thông tin thanh niên
        public void Nhap()
        {
            Console.Write("Nhap ho ten: ");
            hoTen = Console.ReadLine();

            Console.Write("Nhap tuoi: ");
            tuoi = int.Parse(Console.ReadLine());

            do
            {
                Console.Write("Nhap tinh trang suc khoe (Tot, Trung Binh, Yeu): ");
                sucKhoe = Console.ReadLine().Trim();
            } while (sucKhoe != "Tot" && sucKhoe != "Trung Binh" && sucKhoe != "Yeu");
        }

        // Kiểm tra thanh niên có đủ điều kiện nghĩa vụ không
        public bool DuDieuKien()
        {
            return sucKhoe == "Tot";
        }

        // Hiển thị thông tin
        public void Xuat()
        {
            Console.WriteLine($"Ho ten: {hoTen}, Tuoi: {tuoi}, Suc khoe: {sucKhoe}");
        }


    }
}
