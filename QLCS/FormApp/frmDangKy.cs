using QLCS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace QLCS.FormApp
{
    public partial class frmDangKy : Form
    {
        QLCSDbContext db = new QLCSDbContext();
        public frmDangKy()
        {
            InitializeComponent();
        }

        private string TaoMaTaiKhoan()
        {
            var danhSach = db.TaiKhoan.ToList();

            if (danhSach.Count == 0)
                return "TK0001";

            // Lấy số lớn nhất từ các ID hiện có
            int soLonNhat = danhSach
                .Select(tk => {
                    string soStr = tk.TaiKhoanId.Replace("TK", "");
                    return int.TryParse(soStr, out int so) ? so : 0;
                })
                .Max();

            return "TK" + (soLonNhat + 1).ToString("D4");
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // Validate đầu vào
            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            if (matKhau.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // Kiểm tra tên đăng nhập đã tồn tại chưa
            bool daToTai = db.TaiKhoan.Any(tk => tk.TenDangNhap == ten);
            if (daToTai)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            // Tạo ID tự động
            string newId = TaoMaTaiKhoan();

            // Tạo tài khoản mới
            // Mặc định VaiTro = "User", TrangThai = 0 (chờ admin duyệt)
            var taiKhoanMoi = new TaiKhoan
            {
                TaiKhoanId = newId,
                TenDangNhap = ten,
                MatKhau = matKhau,
                VaiTro = "User",
                TrangThai = "0"   // 0 = chờ duyệt, 1 = đã duyệt
            };

            db.TaiKhoan.Add(taiKhoanMoi);
            db.SaveChanges();

            MessageBox.Show("Đăng ký thành công!\nVui lòng chờ Admin duyệt tài khoản trước khi đăng nhập.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
         private void btnHuy_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            checkBox1.Checked = false;
            txtTenDangNhap.Focus();
        }


        private void linkDangNhap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void checkbox1_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}
