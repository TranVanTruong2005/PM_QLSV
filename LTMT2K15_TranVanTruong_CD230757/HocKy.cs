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
    public partial class HocKy : Form
    {
        public HocKy()
        {
            InitializeComponent();
        }

        NganhHoc_BUS bus_Nganh = new NganhHoc_BUS();
        HocKy_BUS bus_HocKy = new HocKy_BUS();

        void LoadGrid()
        {
            if (comboBoxNganh.SelectedValue == null) return;
            if (!(comboBoxNganh.SelectedValue is int)) return;

            dataGridView.DataSource = bus_HocKy.Load((int)comboBoxNganh.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void comboBoxNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void HocKy_Load(object sender, EventArgs e)
        {
            comboBoxNganh.DataSource = bus_Nganh.Load();
            comboBoxNganh.DisplayMember = "TenNganhHoc";
            comboBoxNganh.ValueMember = "ID";
            LoadGrid();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                text_HocKy.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            HocKy_DTO hk = new HocKy_DTO();

            hk.TenHocKy = text_HocKy.Text;
            hk.ID_NganhHoc = (int)comboBoxNganh.SelectedValue;
            bus_HocKy.Insert(hk);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            HocKy_DTO hk = new HocKy_DTO();

            hk.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
            hk.TenHocKy = text_HocKy.Text;
            hk.ID_NganhHoc = (int)comboBoxNganh.SelectedValue;
            bus_HocKy.Update(hk);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView.CurrentRow.Cells[0].Value;

            bus_HocKy.Delete(id);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
