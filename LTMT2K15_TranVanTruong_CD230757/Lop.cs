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
    public partial class Lop : Form
    {
        public Lop()
        {
            InitializeComponent();
        }

        NganhHoc_BUS bus_Nganh = new NganhHoc_BUS();
        LopHoc_BUS bus_Lop = new LopHoc_BUS();

        void LoadGrid()
        {
            if (comboBoxNganh.SelectedValue == null) return;
            if (!(comboBoxNganh.SelectedValue is int)) return;

            dataGridView.DataSource = bus_Lop.Load((int)comboBoxNganh.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Lop_Load(object sender, EventArgs e)
        {
            comboBoxNganh.DataSource = bus_Nganh.Load();
            comboBoxNganh.DisplayMember = "TenNganhHoc";
            comboBoxNganh.ValueMember = "ID";
            LoadGrid();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                text_Lop.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            LopHoc_DTO lop = new LopHoc_DTO();
            {
                lop.TenLop = text_Lop.Text;
                lop.ID_Nganh = (int)comboBoxNganh.SelectedValue;
            }

            bus_Lop.Insert(lop);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            LopHoc_DTO lop = new LopHoc_DTO();
            {
                lop.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
                lop.TenLop = text_Lop.Text;
                lop.ID_Nganh = (int)comboBoxNganh.SelectedValue;
            }

            bus_Lop.Update(lop);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            bus_Lop.Delete((int)dataGridView.CurrentRow.Cells[0].Value);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }
    }
}
