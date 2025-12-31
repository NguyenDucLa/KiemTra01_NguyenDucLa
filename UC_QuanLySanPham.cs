using System;
using System.Drawing;
using System.Windows.Forms;

namespace KiemTra01_NguyenDucLa
{
    public partial class UC_QuanLySanPham : UserControl
    {
        string duongDanAnh = "";

        public UC_QuanLySanPham()
        {
            InitializeComponent();
        }

        // --- 1. CHẶN NHẬP CHỮ CHO Ô GIÁ 
        private void tbGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu phím bấm KHÔNG phải là số VÀ KHÔNG phải là phím điều khiển (như Backspace, Delete)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Chặn lại, không cho in ra màn hình
            }
        }

        // 2. NÚT CHỌN ẢNH
        private void btChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "File ảnh|*.jpg;*.jpeg;*.png;*.gif";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                duongDanAnh = dlg.FileName;
                pbAnh.ImageLocation = duongDanAnh;
            }
        }

        // 3. NÚT THÊM
        private void btThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập thiếu
            if (tbMa.Text == "" || tbTen.Text == "" || tbGia.Text == "")
            {
                MessageBox.Show("Vui lòng nhập Mã, Tên và Giá sản phẩm!");
                return;
            }

            // Thêm dòng mới vào Grid
            dgvSP.Rows.Add(tbMa.Text, tbTen.Text, cbLoai.Text, tbGia.Text, duongDanAnh);

            ResetO();
        }

        // 4. NÚT XÓA
        private void btXoa_Click(object sender, EventArgs e)
        {
            if (dgvSP.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    // Kiểm tra dòng được chọn có phải là dòng mới (trống) không để tránh lỗi
                    if (!dgvSP.SelectedRows[0].IsNewRow)
                    {
                        dgvSP.Rows.RemoveAt(dgvSP.SelectedRows[0].Index);
                        ResetO();
                    }
                }
            }
        }

        // 5. SỰ KIỆN CLICK VÀO BẢNG
        private void dgvSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            DataGridViewRow row = dgvSP.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            tbMa.Text = row.Cells[0].Value?.ToString();
            tbTen.Text = row.Cells[1].Value?.ToString();
            cbLoai.Text = row.Cells[2].Value?.ToString();
            tbGia.Text = row.Cells[3].Value?.ToString();

            string linkAnhTam = row.Cells[4].Value?.ToString();

            if (!string.IsNullOrEmpty(linkAnhTam) && System.IO.File.Exists(linkAnhTam))
            {
                pbAnh.ImageLocation = linkAnhTam;
                duongDanAnh = linkAnhTam;
            }
            else
            {
                pbAnh.Image = null;
                duongDanAnh = "";
            }
        }

        // 6. NÚT SỬA
        private void btSua_Click(object sender, EventArgs e)
        {
            if (dgvSP.CurrentRow != null && !dgvSP.CurrentRow.IsNewRow)
            {
                dgvSP.CurrentRow.Cells[0].Value = tbMa.Text;
                dgvSP.CurrentRow.Cells[1].Value = tbTen.Text;
                dgvSP.CurrentRow.Cells[2].Value = cbLoai.Text;
                dgvSP.CurrentRow.Cells[3].Value = tbGia.Text;
                dgvSP.CurrentRow.Cells[4].Value = duongDanAnh;
                MessageBox.Show("Đã sửa thành công!");
                ResetO();
            }
        }

        // Hàm Reset
        void ResetO()
        {
            tbMa.Text = ""; tbTen.Text = ""; tbGia.Text = "";
            pbAnh.Image = null;
            duongDanAnh = "";
        }

        private void dgvSP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}