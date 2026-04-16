using QLCS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmDuyetStaff : Form
    {
        QLCSDbContext db = new QLCSDbContext();

        public frmDuyetStaff()
        {
            InitializeComponent();
        }

        private void frmDuyetStaff_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        // Load danh sách tài khoản chờ duyệt (TrangThai = "0")
        private void TaiDuLieu()
        {
            var danhSach = db.TaiKhoan
                .Where(tk => tk.TrangThai == "0")
                .Select(tk => new
                {
                    tk.TaiKhoanId,
                    tk.TenDangNhap,
                    tk.VaiTro,
                    TrangThai = "Chờ duyệt"
                })
                .ToList();

            dataGridView1.DataSource = danhSach;

            // Đặt tên cột cho đẹp
            dataGridView1.Columns["TaiKhoanId"].HeaderText = "Mã tài khoản";
            dataGridView1.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dataGridView1.Columns["VaiTro"].HeaderText = "Vai trò";
            dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";

            // Căn chỉnh
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        // Nút Duyệt
        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần duyệt!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = dataGridView1.SelectedRows[0].Cells["TaiKhoanId"].Value.ToString();
            string ten = dataGridView1.SelectedRows[0].Cells["TenDangNhap"].Value.ToString();

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn duyệt tài khoản '{ten}' không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var taiKhoan = db.TaiKhoan.FirstOrDefault(tk => tk.TaiKhoanId == id);
                if (taiKhoan != null)
                {
                    taiKhoan.TrangThai = "1"; // Đã duyệt
                    db.SaveChanges();

                    MessageBox.Show($"Đã duyệt tài khoản '{ten}' thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TaiDuLieu(); // Refresh lại danh sách
                }
            }
        }

        // Nút Tải lại
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}