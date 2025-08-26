using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Lab5.Ptb1;

namespace Lab5
{
        internal class Ptb2 : Ptb1
        {
            float a;
            public Ptb2(float a = 0, float b = 0, float c = 0) : base(b, c)
            {
                this.a = a;
            }
            public new string Giai()
            {
                if (a == 0)       
                    return base.Giai();
                else
                {
                    double delta = b * b - 4 * a * c;
                    if (delta < 0)
                    {
                       return "Phuong trinh vo nghiem";
                    }
                    else
                    {
                        if (delta == 0)
                        {
                            double nghiemkep = -b / (2 * a);
                            return $"Phuong trinh co nghiem kep: x1 = x2 = {nghiemkep}";
                        }
                        else
                        {
                            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                            return "Phuong trinh co 2 nghiem phan biet: x1 = " + x1.ToString() + " x2 = " + x2.ToString();    
                        }
                    }
                }
            }
        }
    }
