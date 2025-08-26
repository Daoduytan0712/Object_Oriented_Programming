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
    public partial class frmBai3 : Form
    {
        List<DienThoai> ls;
        string path = "";//duong dan den file anh
        public frmBai3()
        {
            InitializeComponent();
        }
        void Doc_File()
        {
            ls=new List<DienThoai>();
            FileStream f=new FileStream (@"D:\NTU\CNTT\CODE\Object_Oriented_Programming\OOP_HotenSV\dulieu.txt", FileMode.Open);
            StreamReader sr = new StreamReader (f);
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string ma = line;
                string hieu=sr.ReadLine();
                float gia = float.Parse(sr.ReadLine());
                string anh = sr.ReadLine();
                DienThoai dt=new DienThoai(ma,hieu,gia,anh );
                ls.Add(dt);
            }
            f.Close();
        }
        private void frmBai3_Load(object sender, EventArgs e)
        {
            //doc file
            Doc_File();
            dgvDanhSach.DataSource = ls;
        }

        private void pic_Click(object sender, EventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "Image file|*.jfif";          
            if(d.ShowDialog() == DialogResult.OK)
            {
                path = d.FileName;
                pic.Image=Image.FromFile(path);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnSapXep_Click(object sender, EventArgs e)
        {

        }
    }
}
