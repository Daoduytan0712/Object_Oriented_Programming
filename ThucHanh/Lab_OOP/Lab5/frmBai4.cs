using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5
{
    public partial class Bai4 : Form
    {
        string code = "";
        List<User> ls = new List<User>();
        public Bai4()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn0_Click(object sender, EventArgs e)
        {
            code = code + "0";
            txtcode.Text = code;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            code = code + "1";
            txtcode.Text = code;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            code = code + "2";
            txtcode.Text = code;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            code = code + "3";
            txtcode.Text = code;
        }
        

        private void btnC_Click(object sender, EventArgs e)
        {
            try
            {
                code = code.Remove(code.Length - 1,1);
                txtcode.Text = code;
            }
            catch 
            {
                MessageBox.Show("Empty!");
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            code = code + "4";
            txtcode.Text = code;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            code += "5";
            txtcode.Text = code;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            code += "6";
            txtcode.Text = code;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            code += "7";
            txtcode.Text = code;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            code += "8";
            txtcode.Text = code;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            code += "9";
            txtcode.Text = code;
        }

        private void Bai4_Load(object sender, EventArgs e)
        {
            ls = new List<User>();
            FileStream f = new FileStream(@"C:\LapTrinhHuongDoiTuong\Lab5\SecurityCode.txt", FileMode.Open);
            StreamReader sr = new StreamReader(f);
            string line;//luu dong dl doc tu file
            while ((line = sr.ReadLine()) != null)
            {
                string[] w = line.Split(';');
                User user = new User(w[1], w[0]);
                ls.Add(user);
            }
        }

        private void btnthang_Click(object sender, EventArgs e)
        {
            var user = ls.Find(u => u.Pass==code);
            if (user != null)
                listLog.Items.Add(DateTime.Now + "\t" + user.Name);
            else
                MessageBox.Show("Sai thong tin dang nhap!!!");
        }
    }
}
