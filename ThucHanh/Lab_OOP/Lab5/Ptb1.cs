using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
        internal class Ptb1
        {
            protected float b, c;
            
            public Ptb1(float b = 0, float c = 0)
            {
                this.b = b;
                this.c = c;
            }

            
            public string Giai()
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        return "Phuong trinh vo so nghiem.";
                    }
                    else
                    {
                        return "Phuong trinh vo nghiem.";
                    }

                }
                else
                {
                    double nghiem = -c / b;
                    return "Phuong trinh co nghiem: x = " + nghiem.ToString();
                }

            }
        }
    }
