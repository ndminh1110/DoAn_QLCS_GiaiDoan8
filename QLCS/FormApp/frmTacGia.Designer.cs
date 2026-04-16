namespace QLCS.FormApp
{
    partial class frmTacGia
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
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            txtMaTG = new TextBox();
            DT = new Label();
            Ma = new Label();
            txtSDT = new TextBox();
            Ten = new Label();
            txtTenTG = new TextBox();
            btnThoat = new Button();
            btnHuy = new Button();
            Gtinh = new Label();
            NgSinh = new Label();
            DChi = new Label();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            txtDChi = new TextBox();
            btnThem = new Button();
            dtpNgSinh = new DateTimePicker();
            groupBox2 = new GroupBox();
            btnNhap = new Button();
            btnXuat = new Button();
            btnTim = new Button();
            cboGTinh = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(796, 220);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(6, 239);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(808, 252);
            groupBox1.TabIndex = 46;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tác giả";
            // 
            // txtMaTG
            // 
            txtMaTG.Location = new Point(111, 22);
            txtMaTG.Name = "txtMaTG";
            txtMaTG.Size = new Size(194, 27);
            txtMaTG.TabIndex = 37;
            // 
            // DT
            // 
            DT.AutoSize = true;
            DT.Location = new Point(27, 94);
            DT.Name = "DT";
            DT.Size = new Size(78, 20);
            DT.TabIndex = 31;
            DT.Text = "Điện thoại";
            // 
            // Ma
            // 
            Ma.AutoSize = true;
            Ma.Location = new Point(27, 61);
            Ma.Name = "Ma";
            Ma.Size = new Size(81, 20);
            Ma.TabIndex = 34;
            Ma.Text = "Tên tác giả";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(111, 87);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(194, 27);
            txtSDT.TabIndex = 38;
            // 
            // Ten
            // 
            Ten.AutoSize = true;
            Ten.Location = new Point(25, 29);
            Ten.Name = "Ten";
            Ten.Size = new Size(79, 20);
            Ten.TabIndex = 29;
            Ten.Text = "Mã tác giả";
            // 
            // txtTenTG
            // 
            txtTenTG.Location = new Point(111, 54);
            txtTenTG.Name = "txtTenTG";
            txtTenTG.Size = new Size(194, 27);
            txtTenTG.TabIndex = 42;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(571, 172);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 81;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(461, 172);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 80;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // Gtinh
            // 
            Gtinh.AutoSize = true;
            Gtinh.Location = new Point(326, 29);
            Gtinh.Name = "Gtinh";
            Gtinh.Size = new Size(65, 20);
            Gtinh.TabIndex = 33;
            Gtinh.Text = "Giới tính";
            // 
            // NgSinh
            // 
            NgSinh.AutoSize = true;
            NgSinh.Location = new Point(326, 61);
            NgSinh.Name = "NgSinh";
            NgSinh.Size = new Size(74, 20);
            NgSinh.TabIndex = 32;
            NgSinh.Text = "Ngày sinh";
            // 
            // DChi
            // 
            DChi.AutoSize = true;
            DChi.Location = new Point(326, 94);
            DChi.Name = "DChi";
            DChi.Size = new Size(55, 20);
            DChi.TabIndex = 30;
            DChi.Text = "Địa chỉ";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(351, 172);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 79;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(242, 172);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 78;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(133, 172);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 77;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtDChi
            // 
            txtDChi.Location = new Point(406, 91);
            txtDChi.Name = "txtDChi";
            txtDChi.Size = new Size(252, 27);
            txtDChi.TabIndex = 39;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(24, 172);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 76;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dtpNgSinh
            // 
            dtpNgSinh.Location = new Point(406, 56);
            dtpNgSinh.Name = "dtpNgSinh";
            dtpNgSinh.Size = new Size(252, 27);
            dtpNgSinh.TabIndex = 41;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnNhap);
            groupBox2.Controls.Add(btnXuat);
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(cboGTinh);
            groupBox2.Controls.Add(dtpNgSinh);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(txtDChi);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(DChi);
            groupBox2.Controls.Add(NgSinh);
            groupBox2.Controls.Add(Gtinh);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(txtTenTG);
            groupBox2.Controls.Add(Ten);
            groupBox2.Controls.Add(txtSDT);
            groupBox2.Controls.Add(Ma);
            groupBox2.Controls.Add(DT);
            groupBox2.Controls.Add(txtMaTG);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(774, 221);
            groupBox2.TabIndex = 47;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin tác giả";
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(351, 137);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 85;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(461, 137);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 84;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(571, 137);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 83;
            btnTim.Text = "Tìm kiếm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // cboGTinh
            // 
            cboGTinh.FormattingEnabled = true;
            cboGTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGTinh.Location = new Point(507, 21);
            cboGTinh.Name = "cboGTinh";
            cboGTinh.Size = new Size(151, 28);
            cboGTinh.TabIndex = 82;
            // 
            // frmTacGia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 523);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Name = "frmTacGia";
            Text = "frmTacGia";
            Load += frmTacGia_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private TextBox txtMaTG;
        private Label DT;
        private Label Ma;
        private TextBox txtSDT;
        private Label Ten;
        private TextBox txtTenTG;
        private Button btnThoat;
        private Button btnHuy;
        private Label Gtinh;
        private Label NgSinh;
        private Label DChi;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private TextBox txtDChi;
        private Button btnThem;
        private DateTimePicker dtpNgSinh;
        private GroupBox groupBox2;
        private ComboBox cboGTinh;
        private Button btnTim;
        private Button btnNhap;
        private Button btnXuat;
    }
}