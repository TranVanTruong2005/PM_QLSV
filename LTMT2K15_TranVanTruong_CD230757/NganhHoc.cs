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
    public partial class NganhHoc : Form
    {
        NganhHoc_BUS bus_Nganh = new NganhHoc_BUS();
        KhoaHoc_BUS bus_Khoa = new KhoaHoc_BUS();
        public NganhHoc()
        {
            InitializeComponent();
        }
       void LoadGrid()
        {
            if (comboBoxKhoa.SelectedValue == null) return;
            if (!(comboBoxKhoa.SelectedValue is int)) return;

            dataGridView.DataSource = bus_Nganh.Load((int)comboBoxKhoa.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        } 


        private void NganhHoc_Load(object sender, EventArgs e)
        {
            comboBoxKhoa.DataSource = bus_Khoa.Load();
            comboBoxKhoa.DisplayMember = "TenKhoa";
            comboBoxKhoa.ValueMember = "ID";
            LoadGrid();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            NganhHoc_DTO nganh = new NganhHoc_DTO();
            {
                nganh.TenNganhHoc = text_Nganh.Text;
                nganh.ID_Khoa = (int)comboBoxKhoa.SelectedValue;
            }
            bus_Nganh.Insert(nganh);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            NganhHoc_DTO nganh = new NganhHoc_DTO();
            {
                nganh.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
                nganh.TenNganhHoc = text_Nganh.Text;
                nganh.ID_Khoa = (int)comboBoxKhoa.SelectedValue;
            }
            bus_Nganh.Update(nganh);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            bus_Nganh.Delete((int)dataGridView.CurrentRow.Cells[0].Value);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView.Rows.Count>0)
            {
                text_Nganh.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void comboBoxKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();

        }
    }
}
