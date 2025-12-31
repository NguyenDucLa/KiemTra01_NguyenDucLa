using System;
using System.Windows.Forms;

namespace KiemTra01_NguyenDucLa 
{
    public partial class UC_QuanLyNguoiDung : UserControl
    {
        public UC_QuanLyNguoiDung()
        {
            InitializeComponent();
        }

        // 1. NÚT THÊM
        private void btThem_Click(object sender, EventArgs e)
        {
            if (tbTenDangNhap.Text == "" || tbMatKhau.Text == "")
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được để trống!");
                return;
            }

            // Thêm vào bảng
            dgvNguoiDung.Rows.Add(
                tbTenDangNhap.Text,
                tbHoTen.Text,
                tbMatKhau.Text,
                cbQuyen.Text
            );

            ResetO();
        }

        // 2. NÚT XÓA
        private void btXoa_Click(object sender, EventArgs e)
        {
            if (dgvNguoiDung.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Xóa tài khoản này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvNguoiDung.Rows.RemoveAt(dgvNguoiDung.SelectedRows[0].Index);
                    ResetO();
                }
            }
        }

        // 3. NÚT SỬA
        private void btSua_Click(object sender, EventArgs e)
        {
            if (dgvNguoiDung.CurrentRow != null && !dgvNguoiDung.CurrentRow.IsNewRow)
            {
                dgvNguoiDung.CurrentRow.Cells[0].Value = tbTenDangNhap.Text;
                dgvNguoiDung.CurrentRow.Cells[1].Value = tbHoTen.Text;
                dgvNguoiDung.CurrentRow.Cells[2].Value = tbMatKhau.Text;
                dgvNguoiDung.CurrentRow.Cells[3].Value = cbQuyen.Text;
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
        }

        // 4. CLICK VÀO BẢNG -> HIỆN LÊN Ô NHẬP
        private void dgvNguoiDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || dgvNguoiDung.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow row = dgvNguoiDung.Rows[e.RowIndex];

            tbTenDangNhap.Text = row.Cells[0].Value?.ToString() ?? "";
            tbHoTen.Text = row.Cells[1].Value?.ToString() ?? "";
            tbMatKhau.Text = row.Cells[2].Value?.ToString() ?? "";
            cbQuyen.Text = row.Cells[3].Value?.ToString() ?? "";
        }

        void ResetO()
        {
            tbTenDangNhap.Text = ""; tbHoTen.Text = ""; tbMatKhau.Text = "";
            cbQuyen.SelectedIndex = -1;
        }
    }
}