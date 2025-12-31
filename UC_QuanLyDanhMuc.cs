using System;
using System.Windows.Forms;

namespace KiemTra01_NguyenDucLa 
{
    public partial class UC_QuanLyDanhMuc : UserControl
    {
        public UC_QuanLyDanhMuc()
        {
            InitializeComponent();
        }

        // 1. NÚT THÊM
        private void btThem_Click(object sender, EventArgs e)
        {
            if (tbMaDM.Text == "" || tbTenDM.Text == "")
            {
                MessageBox.Show("Nhập thiếu thông tin!");
                return;
            }

            // Thêm vào bảng
            dgvDM.Rows.Add(tbMaDM.Text, tbTenDM.Text, tbMoTa.Text);
            ResetO();
        }

        // 2. NÚT XÓA
        private void btXoa_Click(object sender, EventArgs e)
        {
            if (dgvDM.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Xóa danh mục này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvDM.Rows.RemoveAt(dgvDM.SelectedRows[0].Index);
                    ResetO();
                }
            }
        }

        // 3. NÚT SỬA
        private void btSua_Click(object sender, EventArgs e)
        {
            if (dgvDM.CurrentRow != null && !dgvDM.CurrentRow.IsNewRow)
            {
                dgvDM.CurrentRow.Cells[0].Value = tbMaDM.Text;
                dgvDM.CurrentRow.Cells[1].Value = tbTenDM.Text;
                dgvDM.CurrentRow.Cells[2].Value = tbMoTa.Text;
                MessageBox.Show("Đã sửa xong!");
            }
        }

        // 4. CLICK VÀO BẢNG -> HIỆN LÊN Ô NHẬP
        private void dgvDM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || dgvDM.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow row = dgvDM.Rows[e.RowIndex];

            // Dùng ?.ToString() ?? "" để chống lỗi null
            tbMaDM.Text = row.Cells[0].Value?.ToString() ?? "";
            tbTenDM.Text = row.Cells[1].Value?.ToString() ?? "";
            tbMoTa.Text = row.Cells[2].Value?.ToString() ?? "";
        }

        void ResetO()
        {
            tbMaDM.Text = ""; tbTenDM.Text = ""; tbMoTa.Text = "";
        }
    }
}