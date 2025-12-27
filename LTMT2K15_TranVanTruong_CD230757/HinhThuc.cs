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
    public partial class HinhThuc : Form
    {
        public HinhThuc()
        {
            InitializeComponent();
        }

        HinhThuc_BUS bus_HinhThuc = new HinhThuc_BUS();
        HocKy_BUS bus_HocKy = new HocKy_BUS();

        void LoadGrid()
        {
            if (comboBoxHK.SelectedValue == null) return;
            if (!(comboBoxHK.SelectedValue is int)) return;

            dataGridView.DataSource = bus_HocKy.Load((int)comboBoxHK.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void HinhThuc_Load(object sender, EventArgs e)
        {

        }

        private void comboBoxNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {

        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {

        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {

        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
