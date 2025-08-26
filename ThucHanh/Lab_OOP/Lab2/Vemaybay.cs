using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Vemaybay
    {
        string sohieu, tenchuyenbay;
        DateTime Ngaybay;
        double giave;
        bool chongoi;
        //khoi tao khong tham so
        public Vemaybay()
        {
            sohieu = "VN123";
            tenchuyenbay = "Nha Trang - Ha Noi";
            chongoi = false;
            Ngaybay = DateTime.Now;
            giave = 500;
        }
        //khoi taoi co tham so
        public Vemaybay(string sohieu, string tenchuyenbay, DateTime Ngaybay, double giave, bool chongoi)
        {
            sohieu = "VN123";
            this.tenchuyenbay = tenchuyenbay;
            this.Ngaybay = Ngaybay;
            giave = 500;
            this.chongoi = chongoi;
        }
        //Nhap thong tin cho mot ve may bay
        public void Nhap()
        {
            Console.Write("Nhap so hieu chuyen bay: ");
            sohieu = Console.ReadLine();
            Console.Write("Nhap ten chuyen bay: ");
            tenchuyenbay = Console.ReadLine();
            Console.Write("Nhap ngay bay: ");
            Ngaybay = DateTime.Parse(Console.ReadLine());
            Console.Write("Nhap gia ve may bay: ");
            giave = double.Parse(Console.ReadLine());
            Console.Write("Co cho ngoi(True |false): ");
            chongoi =bool.Parse(Console.ReadLine());                                        
        }
        //tinh tien
        public double TinhTien()
        {
            double tongtien = giave + 350;
            if (chongoi)
            {
                tongtien += 50;
            }
            return tongtien;
        }
        //Xuat
        public void Xuat()
        {
            Console.WriteLine($"Ten chuyen bay: {tenchuyenbay} \nNgay bay:{Ngaybay.ToString("dd/MM/yyyy")}\nTien khach phai tra:{TinhTien()}\n");
        }
    }
}
