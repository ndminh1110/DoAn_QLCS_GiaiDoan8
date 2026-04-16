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

namespace QLCS.FormApp
{
    public partial class frmDangNhap : Form
    {
        QLCSDbContext db = new QLCSDbContext();

        public string TenDangNhap => txtTenDangNhap.Text;
        public string MatKhau => txtMatKhau.Text;
       
        public string VaiTro => cboChucVu.SelectedItem?.ToString();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void linkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDangKy f = new frmDangKy();
            f.ShowDialog();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string chucVu = cboChucVu.SelectedItem?.ToString();
            string ten = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(chucVu))
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChucVu.Focus();
                return;
            }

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

            // Tìm tài khoản trong database
            var taiKhoan = db.TaiKhoan.FirstOrDefault(tk =>
                tk.TenDangNhap == ten &&
                tk.MatKhau == matKhau &&
                tk.VaiTro == chucVu &&
                tk.TrangThai == "1");

            if (taiKhoan == null)
            {
                MessageBox.Show("Tên đăng nhập, mật khẩu hoặc chức vụ không đúng!",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            cboChucVu.SelectedIndex = -1;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            chkHienMK.Checked = false;
            cboChucVu.Focus();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Admin");
            cboChucVu.Items.Add("User");
            cboChucVu.SelectedIndex = -1; // Chưa chọn gì
        }

        private void chkHienMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMK.Checked;
        }
    }
}
