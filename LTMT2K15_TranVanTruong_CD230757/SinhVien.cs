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
    public partial class SinhVien : Form
    {
        public SinhVien()
        {
            InitializeComponent();
        }

        SinhVien_BUS bus_SV = new SinhVien_BUS();
        LopHoc_BUS bus_Lop = new LopHoc_BUS();

        void LoadGrid()
        {
            if (comboBoxLop.SelectedValue == null) return;
            if (!(comboBoxLop.SelectedValue is int)) return;

            dataGridView.DataSource = bus_SV.Load((int)comboBoxLop.SelectedValue);

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }
        private void comboBoxLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                text_MaSV.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();

                text_TenSV.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();

                dateTime.Value = Convert.ToDateTime(dataGridView.CurrentRow.Cells[3].Value);
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            SinhVien_DTO sv = new SinhVien_DTO();
            {
                sv.MaSinhVien = text_MaSV.Text;
                sv.TenSinhVien = text_TenSV.Text;
                sv.NgaySinh = dateTime.Value;
                sv.ID_Lop = (int)comboBoxLop.SelectedValue;
            }

            bus_SV.Insert(sv);
            LoadGrid();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            SinhVien_DTO sv = new SinhVien_DTO();
            {
                sv.ID = (int)dataGridView.CurrentRow.Cells[0].Value;
                sv.MaSinhVien = text_MaSV.Text;
                sv.TenSinhVien = text_TenSV.Text;
                sv.NgaySinh = dateTime.Value;
                sv.ID_Lop = (int)comboBoxLop.SelectedValue;
            }

            bus_SV.Update(sv);
            LoadGrid();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            bus_SV.Delete((int)dataGridView.CurrentRow.Cells[0].Value);
            LoadGrid();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SinhVien_Load(object sender, EventArgs e)
        {
            comboBoxLop.DataSource = bus_Lop.Load();
            comboBoxLop.DisplayMember = "TenLop";
            comboBoxLop.ValueMember = "ID";
            dateTime.Format = DateTimePickerFormat.Custom;
            dateTime.CustomFormat = "dd/MM/yyyy";
            LoadGrid();
        }
    }
}
