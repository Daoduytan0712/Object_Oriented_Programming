using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_thuc_hanh_2
{
    internal class Vemaybay
    {
        string shcb, tcb;
        DateTime ngaybay;
        int giave;
        bool chongoi;//true || false
        //
        public Vemaybay()
        {
            shcb = "VN123";
            tcb = "Nha Trang - Ha Noi";
            ngaybay = DateTime.Now;
            giave = 500;
            chongoi = false;
        }
        //
        public Vemaybay(string shcb, string tcb, DateTime ngaybay, int giave, bool chongoi)
        {
            this.shcb = shcb;
            this.tcb = tcb;
            this.ngaybay = ngaybay;
            this.giave = giave;
            this.chongoi = chongoi;
        }
        //
        public Vemaybay(Vemaybay vmb)
        {
            shcb = vmb.shcb;
            tcb = vmb.tcb;
            ngaybay = vmb.ngaybay;
            giave = vmb.giave;
            chongoi = vmb.chongoi;
        }
        //
        public int Tinhtien()
        {
            if (chongoi)
            {
                return giave + 350 + 50;
            }
            else
            {
                return giave + 350;
            }
        }
        //
        public void Xuat()
        {
            Console.Write($"{tcb}, {ngaybay.ToShortDateString()}, {Tinhtien()}");
        }



    }
}
