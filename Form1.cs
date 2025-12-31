using System;
using System.Windows.Forms;

namespace KiemTra01_NguyenDucLa 
{
    public partial class Form1 : Form
    {
        // 1. Khai báo màn hình con (UserControl)
        UC_QuanLySanPham ucSP = new UC_QuanLySanPham();
        UC_QuanLyDanhMuc ucDM = new UC_QuanLyDanhMuc();
        UC_QuanLyNguoiDung ucND = new UC_QuanLyNguoiDung();

        public Form1()
        {
            InitializeComponent();
            ucSP.Dock = DockStyle.Fill;
            ucDM.Dock = DockStyle.Fill;
            ucND.Dock = DockStyle.Fill;
        }

        // Sự kiện khi Form vừa hiện lên (Load)
        private void Form1_Load(object sender, EventArgs e)
        {
            // Mẹo: Cho nó tự bấm nút "Sản phẩm" luôn để hiện giao diện ngay khi mở
            btMenu_SanPham_Click(null, null);
        }

        // 2. Xử lý nút Menu "Quản lý Sản phẩm"
        private void btMenu_SanPham_Click(object sender, EventArgs e)
        {
            // Xóa sạch những gì đang hiện trong khung chính (pnMain)
            pnMain.Controls.Clear();

            // Thiết lập cho màn hình con dãn full khung
            ucSP.Dock = DockStyle.Fill;

            // Thêm màn hình con vào khung
            pnMain.Controls.Add(ucSP);
        }

        private void btMenu_DanhMuc_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear(); // Xóa màn hình cũ
            pnMain.Controls.Add(ucDM); // Hiện màn hình danh mục
        }

        private void btMenu_NguoiDung_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            pnMain.Controls.Add(ucND); // Hiện màn hình người dùng
        }

        // 3. Xử lý nút "Thoát"
        private void btThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn thoát?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}