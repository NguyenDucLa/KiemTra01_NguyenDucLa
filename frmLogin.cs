using System;
using System.Windows.Forms;

namespace KiemTra01_NguyenDucLa 
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        // 1. Xử lý nút Đăng nhập
        private void btLogin_Click(object sender, EventArgs e)
        {
            // Kiểm tra tài khoản cứng (Admin / 123)
            // Sau này học nâng cao sẽ lấy từ Database sau
            string user = tbUser.Text;
            string pass = tbPass.Text;

            if (user == "admin" && pass == "123")
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                
                this.Hide(); // 1. Ẩn form đăng nhập đi

                Form1 f = new Form1(); // 2. Khởi tạo Form chính (Dashboard)
                f.ShowDialog(); // 3. Hiện Form chính lên và bắt chương trình dừng ở đây chờ

                // 4. Khi Form chính tắt đi (người dùng bấm X), dòng này mới chạy
                this.Close(); // Đóng form đăng nhập -> Kết thúc toàn bộ chương trình
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbPass.Focus();
            }
        }

        // 2. Xử lý nút Thoát
        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Mẹo: Bấm Enter thì tự đăng nhập luôn (Không cần click chuột)
        private void tbPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btLogin.PerformClick(); // Tự bấm nút Login
            }
        }
    }
}