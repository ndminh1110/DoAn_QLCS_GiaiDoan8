using QLCS.Data;
using QLCS.Reports;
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
    public partial class frmTrangChu : Form
    {
        QLCSDbContext context = new QLCSDbContext();

        frmThongKeDoanhThu ThongKe = null;
        frmDoanhThuCaSi DoanhThuCaSi = null;

        frmTacGia DoanhThuTacGia = null;
        frmCaSi CaSi = null;
        frmBaiHat BaiHat = null;
        frmAlbum Album = null;
        frmShow Show = null;

        frmDangNhap DangNhap = null;

        private string _vaiTro;
        private string TenDangNhap = "";   // Lưu tên nhân viên đang đăng nhập
        private bool daDangNhap = false;        // Trạng thái đăng nhập

        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            QuyenChuaDangNhap();
        }

        // ==================== PHÂN QUYỀN ====================

        public void QuyenAdmin()
        {
            duyệtStaffToolStripMenuItem.Enabled = true;
            mnuNhanVien.Enabled = true;
            // Bật toàn bộ menu cho Admin
            mnuCS.Enabled = true;
            mnuBH.Enabled = true;
            mnuAlbum.Enabled = true;
            mnuShow.Enabled = true;
            mnuDT.Enabled = true;

            mnuDN.Text = "Đăng xuất";
            daDangNhap = true;

            // Hiển thị tên nhân viên lên StatusBar (nếu có)
            lblTrangThai.Text = "Xin chào: " + TenDangNhap;
        }

        public void QuyenUser()
        {
            duyệtStaffToolStripMenuItem.Enabled = false;
            mnuNhanVien.Enabled = false;
            // Bật các menu cơ bản cho User
            mnuCS.Enabled = true;
            mnuBH.Enabled = true;
            mnuAlbum.Enabled = true;
            mnuShow.Enabled = true;
            mnuDT.Enabled = true;

            mnuDN.Text = "Đăng xuất";
            daDangNhap = true;

            lblTrangThai.Text = "Xin chào: " + TenDangNhap;
        }

        public void QuyenChuaDangNhap()
        {
            // Khi chưa đăng nhập: khóa toàn bộ chức năng
            duyệtStaffToolStripMenuItem.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuCS.Enabled = false;
            mnuBH.Enabled = false;
            mnuAlbum.Enabled = false;
            mnuShow.Enabled = false;
            mnuDT.Enabled = false;

            mnuDN.Text = "Đăng nhập";
            daDangNhap = false;

            lblTrangThai.Text = "Chưa đăng nhập";
        }


        private void ThaoTacDangNhap()
        {
        LamLai:
            if (DangNhap == null || DangNhap.IsDisposed)
                DangNhap = new frmDangNhap();

            if (DangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = DangNhap.TenDangNhap;
                string vaiTro = DangNhap.VaiTro;

                //tenDangNhap = tenDangNhap;
                _vaiTro = vaiTro;

                // Phân quyền theo VaiTro
                if (vaiTro == "Admin")
                    QuyenAdmin();
                else
                    QuyenUser();

                MessageBox.Show($"Xin chào {tenDangNhap}!\nVai trò: {vaiTro}",
                    "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DangXuat()
        {
            var ketQua = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                TenDangNhap = "";
                _vaiTro = "";

                // Đóng tất cả form con đang mở
                foreach (Form f in this.MdiChildren)
                    f.Close();

                QuyenChuaDangNhap();

                MessageBox.Show("Đăng xuất thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void mnuDN_Click(object sender, EventArgs e)
        {
            if (!daDangNhap)
                ThaoTacDangNhap();
            else
                DangXuat();
        }

        private void mnuDX_Click(object sender, EventArgs e)
        {
            DangXuat();
        }


        private void mnuCS_Click(object sender, EventArgs e)
        {
            CaSi = new frmCaSi();
            CaSi.MdiParent = this;
            CaSi.Show();

            statusStrip1.BringToFront();
        }

        private void mnuBH_Click(object sender, EventArgs e)
        {
            frmBaiHat f = new frmBaiHat();
            f.Show();

            statusStrip1.BringToFront();
        }

        private void mnuAlbum_Click(object sender, EventArgs e)
        {
            frmAlbum f = new frmAlbum();
            f.Show();

            statusStrip1.BringToFront();
        }

        private void mnuShow_Click(object sender, EventArgs e)
        {
            frmShow f = new frmShow();
            f.Show();

            statusStrip1.BringToFront();
        }

        private void mnuDT_Click(object sender, EventArgs e)
        {
            ThongKe = new frmThongKeDoanhThu();
            ThongKe.MdiParent = this;
            ThongKe.Show();

            statusStrip1.BringToFront();
        }

        private void doanhThuCaSiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoanhThuCaSi f = new frmDoanhThuCaSi();
            f.Show();

            statusStrip1.BringToFront();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void duyệtStaffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDuyetStaff f = new frmDuyetStaff();
            f.Show();

            statusStrip1.BringToFront();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {

            statusStrip1.BringToFront();
        }
    }
}