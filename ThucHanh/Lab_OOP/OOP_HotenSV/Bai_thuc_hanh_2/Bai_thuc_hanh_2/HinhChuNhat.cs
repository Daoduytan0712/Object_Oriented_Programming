using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class HinhChuNhat
    {
        float chieudai, chieurong;

        public float Chieudai { get => chieudai; set => chieudai = value; }
        public float Chieurong { get => chieurong; set => chieurong = value; }

        //khoi tao khong tham so
        public HinhChuNhat()
        {
            chieudai = 0;
            chieurong = 0;
        }
        //khoi tao co tham so
        public HinhChuNhat(float cd, float cr)
        {
            chieudai = cd;
            chieurong = cr;
        }
        //
        public HinhChuNhat(HinhChuNhat hcn)
        {
            chieudai = hcn.chieudai;
            chieurong = hcn.chieurong;
        }
        //tinh chu vi
        public float ChuVi()
        {
            return (chieudai + chieurong) * 2;
        }
        //
        public float DienTich()
        {
            return chieudai * chieurong;
        }

        public void In()
        {
            Console.WriteLine($"chieu dai:{chieudai}, chieu rong:{chieurong}, chu vi:{ChuVi()}, dien tich:{DienTich()}");
        }


    }
}
