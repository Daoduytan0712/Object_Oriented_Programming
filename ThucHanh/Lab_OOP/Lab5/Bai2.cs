using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Bai2_Load(object sender, EventArgs e)
        {
            rdbPTB1.Checked = true;
            rdbPTB2.Checked = false;
            txtsoc.Visible = false;
        }

        private void rdbPTB2_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbPTB2.Checked == true)
                txtsoc.Visible = true;
            else
                txtsoc.Visible = false;
        }

        private void rdbPTB1_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbPTB1.Checked == true)
                txtsoc.Visible = false;
            else
                txtsoc.Visible = true;
        }

        private void btnthuchien_Click(object sender, EventArgs e)
        {
            float a=float.Parse(txtsoa.Text);
            float b=float.Parse(txtsob.Text);
            if (rdbPTB1.Checked == true)
            {
                Ptb1 pt1 = new Ptb1(a,b);
                txtkq.Text = pt1.Giai();
            }
            else
            {
                float c = float.Parse(txtsoc.Text);
                Ptb2 pt2 = new Ptb2(a, b, c);
                txtkq.Text = pt2.Giai();
            }
        }
    }
}
