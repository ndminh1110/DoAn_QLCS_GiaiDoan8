namespace QLCS.FormApp
{
    partial class frmBaiHat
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
            cboCS = new ComboBox();
            txtMaBH = new TextBox();
            cboCSHoTro = new ComboBox();
            Ma = new Label();
            txtTenBH = new TextBox();
            CSHoTro = new Label();
            groupBox1 = new GroupBox();
            dgvBaiHat = new DataGridView();
            btnNhap = new Button();
            btnXuat = new Button();
            cboTG = new ComboBox();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            btnThoat = new Button();
            Ten = new Label();
            NgPhat = new Label();
            CaSi = new Label();
            label5 = new Label();
            TG = new Label();
            BaiHat = new GroupBox();
            btnTim = new Button();
            dtpNgPhat = new DateTimePicker();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaiHat).BeginInit();
            BaiHat.SuspendLayout();
            SuspendLayout();
            // 
            // cboCS
            // 
            cboCS.FormattingEnabled = true;
            cboCS.Location = new Point(94, 84);
            cboCS.Name = "cboCS";
            cboCS.Size = new Size(241, 28);
            cboCS.TabIndex = 84;
            // 
            // txtMaBH
            // 
            txtMaBH.Location = new Point(109, 23);
            txtMaBH.Name = "txtMaBH";
            txtMaBH.Size = new Size(226, 27);
            txtMaBH.TabIndex = 83;
            // 
            // cboCSHoTro
            // 
            cboCSHoTro.FormattingEnabled = true;
            cboCSHoTro.Location = new Point(475, 88);
            cboCSHoTro.Name = "cboCSHoTro";
            cboCSHoTro.Size = new Size(241, 28);
            cboCSHoTro.TabIndex = 80;
            // 
            // Ma
            // 
            Ma.AutoSize = true;
            Ma.Location = new Point(20, 23);
            Ma.Name = "Ma";
            Ma.Size = new Size(80, 20);
            Ma.TabIndex = 82;
            Ma.Text = "Mã bài hát";
            // 
            // txtTenBH
            // 
            txtTenBH.Location = new Point(109, 51);
            txtTenBH.Name = "txtTenBH";
            txtTenBH.Size = new Size(226, 27);
            txtTenBH.TabIndex = 78;
            // 
            // CSHoTro
            // 
            CSHoTro.AutoSize = true;
            CSHoTro.Location = new Point(359, 88);
            CSHoTro.Name = "CSHoTro";
            CSHoTro.Size = new Size(84, 20);
            CSHoTro.TabIndex = 76;
            CSHoTro.Text = "Ca sĩ hỗ trợ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvBaiHat);
            groupBox1.Location = new Point(-4, 184);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(808, 252);
            groupBox1.TabIndex = 85;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bài hát";
            // 
            // dgvBaiHat
            // 
            dgvBaiHat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaiHat.Location = new Point(6, 26);
            dgvBaiHat.Name = "dgvBaiHat";
            dgvBaiHat.RowHeadersWidth = 51;
            dgvBaiHat.Size = new Size(796, 220);
            dgvBaiHat.TabIndex = 0;
            dgvBaiHat.CellClick += dgvBaiHat_CellClick;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(722, 26);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 88;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(722, 61);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 87;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // cboTG
            // 
            cboTG.FormattingEnabled = true;
            cboTG.Location = new Point(475, 51);
            cboTG.Name = "cboTG";
            cboTG.Size = new Size(241, 28);
            cboTG.TabIndex = 85;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(20, 125);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 64;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(129, 125);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 65;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(239, 125);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 66;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(349, 125);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 67;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(459, 125);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 68;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnLuu_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(570, 125);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 69;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Ten
            // 
            Ten.AutoSize = true;
            Ten.Location = new Point(18, 54);
            Ten.Name = "Ten";
            Ten.Size = new Size(82, 20);
            Ten.TabIndex = 71;
            Ten.Text = "Tên bài hát";
            // 
            // NgPhat
            // 
            NgPhat.AutoSize = true;
            NgPhat.Location = new Point(355, 25);
            NgPhat.Name = "NgPhat";
            NgPhat.Size = new Size(114, 20);
            NgPhat.TabIndex = 74;
            NgPhat.Text = "Ngày phát hành";
            // 
            // CaSi
            // 
            CaSi.AutoSize = true;
            CaSi.Location = new Point(20, 95);
            CaSi.Name = "CaSi";
            CaSi.Size = new Size(40, 20);
            CaSi.TabIndex = 73;
            CaSi.Text = "Ca sĩ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(322, 53);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 86;
            // 
            // TG
            // 
            TG.AutoSize = true;
            TG.Location = new Point(355, 60);
            TG.Name = "TG";
            TG.Size = new Size(55, 20);
            TG.TabIndex = 72;
            TG.Text = "Tác giả";
            // 
            // BaiHat
            // 
            BaiHat.Controls.Add(dtpNgPhat);
            BaiHat.Controls.Add(btnXuat);
            BaiHat.Controls.Add(btnNhap);
            BaiHat.Controls.Add(btnTim);
            BaiHat.Controls.Add(cboTG);
            BaiHat.Controls.Add(cboCS);
            BaiHat.Controls.Add(txtMaBH);
            BaiHat.Controls.Add(cboCSHoTro);
            BaiHat.Controls.Add(Ma);
            BaiHat.Controls.Add(btnThem);
            BaiHat.Controls.Add(btnXoa);
            BaiHat.Controls.Add(btnSua);
            BaiHat.Controls.Add(btnLuu);
            BaiHat.Controls.Add(txtTenBH);
            BaiHat.Controls.Add(btnHuy);
            BaiHat.Controls.Add(btnThoat);
            BaiHat.Controls.Add(CSHoTro);
            BaiHat.Controls.Add(Ten);
            BaiHat.Controls.Add(TG);
            BaiHat.Controls.Add(NgPhat);
            BaiHat.Controls.Add(CaSi);
            BaiHat.Location = new Point(-4, 14);
            BaiHat.Name = "BaiHat";
            BaiHat.Size = new Size(808, 164);
            BaiHat.TabIndex = 87;
            BaiHat.TabStop = false;
            BaiHat.Text = "Thông tin bài hát";
            // 
            // btnTim
            // 
            btnTim.Location = new Point(670, 125);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 86;
            btnTim.Text = "Tìm kiếm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // dtpNgPhat
            // 
            dtpNgPhat.CustomFormat = "dd/MM/yyyy";
            dtpNgPhat.Format = DateTimePickerFormat.Custom;
            dtpNgPhat.Location = new Point(542, 18);
            dtpNgPhat.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpNgPhat.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpNgPhat.Name = "dtpNgPhat";
            dtpNgPhat.Size = new Size(174, 27);
            dtpNgPhat.TabIndex = 89;
            // 
            // frmBaiHat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(827, 467);
            Controls.Add(groupBox1);
            Controls.Add(label5);
            Controls.Add(BaiHat);
            Name = "frmBaiHat";
            Text = "frmBaiHat";
            Load += frmBaiHat_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaiHat).EndInit();
            BaiHat.ResumeLayout(false);
            BaiHat.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboCS;
        private TextBox txtMaBH;
        private ComboBox cboCSHoTro;
        private Label Ma;
        private TextBox txtTenBH;
        private Label CSHoTro;
        private GroupBox groupBox1;
        private DataGridView dgvBaiHat;
        private ComboBox cboTG;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThoat;
        private Label Ten;
        private Label NgPhat;
        private Label CaSi;
        private Label label5;
        private Label TG;
        private GroupBox BaiHat;
        private Button btnTim;
        private Button btnNhap;
        private Button btnXuat;
        private DateTimePicker dtpNgPhat;
    }
}