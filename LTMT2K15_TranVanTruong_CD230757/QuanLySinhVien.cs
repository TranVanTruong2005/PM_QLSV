using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTMT2K15_TranVanTruong_CD230757
{
    public partial class QuanLySinhVien : Form
    {
        public QuanLySinhVien()
        {
            InitializeComponent();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Close();
        }

        private void khóaHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KhoaHoc f = new KhoaHoc();
            f.MdiParent = this;
            f.Show();
        }

        private void ngànhHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NganhHoc f = new NganhHoc();
            f.MdiParent = this;
            f.Show();
        }

        private void họcKỳToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HocKy f = new HocKy();
            f.MdiParent = this;
            f.Show();
        }

        private void mônHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MonHoc f = new MonHoc();
            f.MdiParent = this;
            f.Show();
        }

        private void lớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Lop f = new Lop();
            f.MdiParent = this;
            f.Show();
        }

        private void sinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SinhVien f = new SinhVien();
            f.MdiParent = this;
            f.Show();
        }

        private void điểmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Diem f = new Diem();
            f.MdiParent = this;
            f.Show();
        }

        private void hìnhThứcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HinhThuc f = new HinhThuc();
            f.MdiParent = this;
            f.Show();
        }

        private void thôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
