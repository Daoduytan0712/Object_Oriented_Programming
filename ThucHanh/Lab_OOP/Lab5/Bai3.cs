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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab5
{
    public partial class Bai3 : Form
    {
        List<SinhVien> ls;
        string path = "";

        void Doc_File()
        {
            ls = new List<SinhVien>();
            try
            {
                FileStream f = new FileStream(@"C:\LapTrinhHuongDoiTuong\Lab5\Student.txt", FileMode.Open);
                StreamReader sr = new StreamReader(f);
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string ma = line;
                    string ten = sr.ReadLine();
                    string hinh = sr.ReadLine();
                    SinhVien sv = new SinhVien(ma, ten, hinh);
                    ls.Add(sv);
                }
                f.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public Bai3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void picHinhanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            //openFile.Filter = "Image file|*.jpg";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                path = openFile.FileName;
                picHinhanh.Image = Image.FromFile(path);
            }
        }

        private void Bai3_Load(object sender, EventArgs e)
        {
            Doc_File();
            dgvDanhsach.DataSource = ls;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SinhVien sv = new SinhVien(txtMaSV.Text, txtTenSV.Text, path);
            ls.Add(sv);
            dgvDanhsach.DataSource = null;
            dgvDanhsach.DataSource = ls;
            txtMaSV.Text = "";
            txtTenSV.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int i = -1;
            for (i = 0; i < ls.Count; i++)
                if (ls[i].MaSV == txtMaSV.Text)
                    break;
            if (i >= 0 && i < ls.Count)
            {
                ls.RemoveAt(i);
                dgvDanhsach.DataSource = null;
                dgvDanhsach.DataSource = ls;
                txtMaSV.Text = "";
            }
            else
                MessageBox.Show("Khong co SV nay trong danh sach!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int i = -1;
            for (i = 0; i < ls.Count; i++)
                if (ls[i].MaSV == txtMaSV.Text)
                    break;
            if (i >= 0 && i < ls.Count)
            {
                ls[i].TenSV = txtTenSV.Text;
                ls[i].Hinhanh = path;
                dgvDanhsach.DataSource = null;
                dgvDanhsach.DataSource = ls;
                txtMaSV.Text = "";
                txtTenSV.Clear();
            }

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            try
            {
                FileStream f = new FileStream(@"D:\OOP\SV_out.txt", FileMode.Create);
                StreamWriter sw = new StreamWriter(f);
                foreach (SinhVien sv in ls)
                {
                    sw.WriteLine(sv.MaSV);
                    sw.Flush();
                    sw.WriteLine(sv.TenSV);
                    sw.Flush();
                    sw.WriteLine(sv.Hinhanh);
                    sw.Flush();
                }
                f.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Close();
        }
    }
}
