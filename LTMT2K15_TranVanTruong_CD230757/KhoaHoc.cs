using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;

namespace LTMT2K15_TranVanTruong_CD230757
{
    public partial class KhoaHoc : Form
    {
        KhoaHoc_BUS bus = new KhoaHoc_BUS();
        public KhoaHoc()
        {
            InitializeComponent();
        }
        void LoadGrid()
        {
            dataGridView.DataSource = bus.Load();
            dataGridView.Columns["TenKhoa"].HeaderText = "Tên Khóa";
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void KhoaHoc_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView.Rows.Count>0)
            {
                text_KH.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();
            }    

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            KhoaHoc_DTO kh = new KhoaHoc_DTO();
            kh.TenKhoa = text_KH.Text.Trim();

            bus.Insert(kh);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            KhoaHoc_DTO kh = new KhoaHoc_DTO();

            kh.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
            kh.TenKhoa = text_KH.Text.Trim();

            bus.Update(kh);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            bus.Delete((int)dataGridView.CurrentRow.Cells[0].Value);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
