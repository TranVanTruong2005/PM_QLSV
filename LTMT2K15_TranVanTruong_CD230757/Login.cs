using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace LTMT2K15_TranVanTruong_CD230757
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();   
            text_MK.UseSystemPasswordChar = true; // Ẩn mật khẩu
            
        }
        TK_BUS bus = new TK_BUS();
        private void btn_TK_Click(object sender, EventArgs e)
        {

        }

        private void btn_MK_Click(object sender, EventArgs e)
        {

        }

        private void text_TK_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_DN_Click(object sender, EventArgs e)
        {
            try
            {
                TK_DTO tk = new TK_DTO()
                {
                    TenDangNhap = text_TK.Text.Trim(),
                    MatKhau = text_MK.Text.Trim()
                };

                if (bus.DangNhap(tk))
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    this.Hide();
                    QuanLySinhVien qlsv = new QuanLySinhVien();
                    qlsv.Show();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void check_CheckedChanged(object sender, EventArgs e)
        {
            text_MK.UseSystemPasswordChar = !check.Checked;
        }

        private void btn_DN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_DN_Click(sender, e);
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
