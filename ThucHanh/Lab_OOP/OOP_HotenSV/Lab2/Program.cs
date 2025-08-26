using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Program
    {
        static void Bai2_2()
        {
            //tao doi tuong dung khoi tao khong tham so
            HCN hcn1 = new HCN();
            //tao doi tuong dung khoi tao co tham so
            Console.Write("Nhap vao chieu dai, chieu rong: ");
            float d = float.Parse(Console.ReadLine());
            float r = float.Parse(Console.ReadLine());
            HCN hcn2 = new HCN(d, r);
            Console.Write("DT1: ");
            hcn1.In();
            Console.Write("DT2: ");
            hcn2.In();
            //tao doi tuong dung khoi tao sao chep
            HCN hcn3 = new HCN(hcn2);
            Console.Write("DT3: ");
            hcn3.In();
            //
            float tongDT = hcn1.DienTich() + hcn2.DienTich() + hcn3.DienTich();
            Console.WriteLine("Tong DT 3 HCN {0}", tongDT);
        }
        static void Bai2_3()
        {
            Chuoi s = new Chuoi();
            s.ChuyenDong();
        }
        static void Bai2_4()
        {
            PhanSo ps1 = new PhanSo(2, 5);
            //
            Console.Write("Nhap vao tu so va mau so ps2:");
            int t = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            PhanSo ps2 = new PhanSo(t, m);
            Console.Write("\nPhan so 1: ");
            ps1.HienThi();
            Console.Write("\nPhan so 2: ");
            ps2.HienThi();
            //
            PhanSo ps = new PhanSo();
            ps = ps1.Cong(ps1,ps2);
            ps = ps1.Cong1(ps2);
            ps = ps.RutGon();
            Console.Write("\nTong 2 phan so: ");
            ps.HienThi();
            //
            ps = ps1.Tru(ps2);
            ps = ps.RutGon();
            Console.Write("\nHieu 2 phan so: ");
            ps.HienThi();
            //
            ps = ps1.Nhan(ps2);
            ps = ps.RutGon();
            Console.Write("\nTich 2 phan so: ");
            ps.HienThi();
            //
            ps = ps1.Chia(ps2);
            ps = ps.RutGon();
            Console.Write("\nThuong 2 phan so: ");
            ps.HienThi();

        }
        static void Main(string[] args)
        {
            Bai2_4();
            Console.ReadKey();
        }
    }
}
