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
    public partial class Form1 : Form
    {
        List<User> ls;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ls = new List<User>();
            FileStream f = new FileStream(@"C:\LapTrinhHuongDoiTuong\Lab5\User.txt",FileMode.Open);
            StreamReader sr = new StreamReader(f);
            string line;//luu dong dl doc tu file
            while ((line = sr.ReadLine()) != null)
            {
                string[] w = line.Split(';');
                User user = new User(w[0], w[1]);
                ls.Add(user);
            }
        }

        private void bntDangnhap_Click(object sender, EventArgs e)
        {
            //foreach (User user in ls) 
            //{
            //    if (user.Name == txtten.Text && user.Pass == txtmatkhau.Text)
            //        this.Close();
            //}
            var user = ls.Find(u => u.Name ==txtten.Text && u.Pass == txtmatkhau.Text);
            if (user != null)
                this.Close();
            else
                MessageBox.Show("Sai thong tin dang nhap!!!");
        }
    }
}
