namespace QLCS.FormApp
{
    partial class frmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            mnuCS = new ToolStripMenuItem();
            mnuBH = new ToolStripMenuItem();
            mnuAlbum = new ToolStripMenuItem();
            mnuShow = new ToolStripMenuItem();
            báoCáoVàThốngKêToolStripMenuItem = new ToolStripMenuItem();
            mnuDT = new ToolStripMenuItem();
            doanhThuCaSiToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            duyệtStaffToolStripMenuItem = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem = new ToolStripMenuItem();
            mnuDN = new ToolStripMenuItem();
            mnuDX = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, báoCáoVàThốngKêToolStripMenuItem, toolStripMenuItem1, trợGiúpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuCS, mnuBH, mnuAlbum, mnuShow });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(85, 24);
            hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // mnuCS
            // 
            mnuCS.Name = "mnuCS";
            mnuCS.Size = new Size(215, 26);
            mnuCS.Text = "Quản lý &Ca sĩ";
            mnuCS.Click += mnuCS_Click;
            // 
            // mnuBH
            // 
            mnuBH.Name = "mnuBH";
            mnuBH.Size = new Size(215, 26);
            mnuBH.Text = "Quản lý &Bài hát";
            mnuBH.Click += mnuBH_Click;
            // 
            // mnuAlbum
            // 
            mnuAlbum.Name = "mnuAlbum";
            mnuAlbum.Size = new Size(215, 26);
            mnuAlbum.Text = "Quản lý &Album";
            mnuAlbum.Click += mnuAlbum_Click;
            // 
            // mnuShow
            // 
            mnuShow.Name = "mnuShow";
            mnuShow.Size = new Size(215, 26);
            mnuShow.Text = "Quản lý &Show diễn";
            mnuShow.Click += mnuShow_Click;
            // 
            // báoCáoVàThốngKêToolStripMenuItem
            // 
            báoCáoVàThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuDT, doanhThuCaSiToolStripMenuItem });
            báoCáoVàThốngKêToolStripMenuItem.Name = "báoCáoVàThốngKêToolStripMenuItem";
            báoCáoVàThốngKêToolStripMenuItem.Size = new Size(161, 24);
            báoCáoVàThốngKêToolStripMenuItem.Text = "&Báo cáo và &Thống kê";
            // 
            // mnuDT
            // 
            mnuDT.Name = "mnuDT";
            mnuDT.Size = new Size(226, 26);
            mnuDT.Text = "Thống kê &Doanh thu";
            mnuDT.Click += mnuDT_Click;
            // 
            // doanhThuCaSiToolStripMenuItem
            // 
            doanhThuCaSiToolStripMenuItem.Name = "doanhThuCaSiToolStripMenuItem";
            doanhThuCaSiToolStripMenuItem.Size = new Size(226, 26);
            doanhThuCaSiToolStripMenuItem.Text = "DoanhThuCaSi";
            doanhThuCaSiToolStripMenuItem.Click += doanhThuCaSiToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { duyệtStaffToolStripMenuItem, mnuNhanVien });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(111, 24);
            toolStripMenuItem1.Text = "quyền &Admin";
            // 
            // duyệtStaffToolStripMenuItem
            // 
            duyệtStaffToolStripMenuItem.Name = "duyệtStaffToolStripMenuItem";
            duyệtStaffToolStripMenuItem.Size = new Size(177, 26);
            duyệtStaffToolStripMenuItem.Text = "Duyệt &Staff";
            duyệtStaffToolStripMenuItem.Click += duyệtStaffToolStripMenuItem_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(177, 26);
            mnuNhanVien.Text = "Quản lý &Staff";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // trợGiúpToolStripMenuItem
            // 
            trợGiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuDN, mnuDX, mnuThoat });
            trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            trợGiúpToolStripMenuItem.Size = new Size(78, 24);
            trợGiúpToolStripMenuItem.Text = "&Trợ giúp";
            // 
            // mnuDN
            // 
            mnuDN.Name = "mnuDN";
            mnuDN.Size = new Size(168, 26);
            mnuDN.Text = "Đăng &Nhập";
            mnuDN.Click += mnuDN_Click;
            // 
            // mnuDX
            // 
            mnuDX.Name = "mnuDX";
            mnuDX.Size = new Size(168, 26);
            mnuDX.Text = "Đăng &Xuất";
            mnuDX.Click += mnuDX_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(168, 26);
            mnuThoat.Text = "&Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip1.Location = new Point(0, 424);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(118, 20);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(622, 20);
            toolStripStatusLabel1.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(45, 20);
            lblLienKet.Text = "@dm";
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmTrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang chủ";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem mnuCS;
        private ToolStripMenuItem mnuBH;
        private ToolStripMenuItem mnuAlbum;
        private ToolStripMenuItem mnuShow;
        private ToolStripMenuItem báoCáoVàThốngKêToolStripMenuItem;
        private ToolStripMenuItem mnuDT;
        private ToolStripMenuItem trợGiúpToolStripMenuItem;
        private ToolStripMenuItem mnuDN;
        private ToolStripMenuItem mnuDX;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem duyệtStaffToolStripMenuItem;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem doanhThuCaSiToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblLienKet;
    }
}