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
    public partial class MonHoc : Form
    {
        public MonHoc()
        {
            InitializeComponent();
        }

        MonHoc_BUS bus_MH = new MonHoc_BUS();
        HinhThuc_BUS bus_HT = new HinhThuc_BUS();

        void LoadGrid()
        {
            if (comboBoxHT.SelectedValue == null) return;
            if (!(comboBoxHT.SelectedValue is int)) return;

            dataGridView.DataSource = bus_MH.Load((int)comboBoxHT.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        }

        private void comboBoxHT_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void MonHoc_Load(object sender, EventArgs e)
        {
            comboBoxHT.DataSource = bus_HT.Load();
            comboBoxHT.DisplayMember = "HinhThuc";
            comboBoxHT.ValueMember = "ID";

            LoadGrid();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                text_MaMH.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();

                text_TenMH.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();

                text_SoGio.Text = dataGridView.CurrentRow.Cells[3].Value.ToString();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            MonHoc_DTO mh = new MonHoc_DTO();

            mh.MaMonHoc = text_MaMH.Text;
            mh.TenMonHoc = text_TenMH.Text;
            mh.SoGio = int.Parse(text_SoGio.Text);
            mh.ID_HinhThuc = (int)comboBoxHT.SelectedValue;

            bus_MH.Insert(mh);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            MonHoc_DTO mh = new MonHoc_DTO();

            mh.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
            mh.MaMonHoc = text_MaMH.Text;
            mh.TenMonHoc = text_TenMH.Text;
            mh.SoGio = int.Parse(text_SoGio.Text);
            mh.ID_HinhThuc = (int)comboBoxHT.SelectedValue;

            bus_MH.Update(mh);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView.CurrentRow.Cells[0].Value;

            bus_MH.Delete(id);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
