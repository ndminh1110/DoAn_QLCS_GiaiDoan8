namespace QLCS.FormApp
{
    partial class frmDangNhap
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
            linkDangKy = new LinkLabel();
            cboChucVu = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            btnHuy = new Button();
            btnOK = new Button();
            chkHienMK = new CheckBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // linkDangKy
            // 
            linkDangKy.AutoSize = true;
            linkDangKy.Location = new Point(196, 319);
            linkDangKy.Name = "linkDangKy";
            linkDangKy.Size = new Size(54, 20);
            linkDangKy.TabIndex = 42;
            linkDangKy.TabStop = true;
            linkDangKy.Text = "tại đây";
            linkDangKy.LinkClicked += linkDangKy_LinkClicked;
            // 
            // cboChucVu
            // 
            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Items.AddRange(new object[] { "" });
            cboChucVu.Location = new Point(99, 23);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(184, 28);
            cboChucVu.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 319);
            label4.Name = "label4";
            label4.Size = new Size(156, 20);
            label4.TabIndex = 43;
            label4.Text = "đăng kí tài khoản staff";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 73);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 40;
            label3.Text = "Tên";
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(169, 192);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(99, 37);
            btnHuy.TabIndex = 39;
            btnHuy.Text = "huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(46, 192);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(104, 37);
            btnOK.TabIndex = 38;
            btnOK.Text = "đăng nhập";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // chkHienMK
            // 
            chkHienMK.AutoSize = true;
            chkHienMK.Location = new Point(159, 143);
            chkHienMK.Name = "chkHienMK";
            chkHienMK.Size = new Size(124, 24);
            chkHienMK.TabIndex = 37;
            chkHienMK.Text = "hiện mật khẩu";
            chkHienMK.UseVisualStyleBackColor = true;
            chkHienMK.CheckedChanged += chkHienMK_CheckedChanged;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(99, 110);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(184, 27);
            txtMatKhau.TabIndex = 36;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(99, 66);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(184, 27);
            txtTenDangNhap.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 117);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 34;
            label2.Text = "Mật khẩu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 23);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 33;
            label1.Text = "Chức vụ";
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(302, 364);
            Controls.Add(linkDangKy);
            Controls.Add(cboChucVu);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnHuy);
            Controls.Add(btnOK);
            Controls.Add(chkHienMK);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDangNhap";
            Text = "frmDangNhap";
            Load += frmDangNhap_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkDangKy;
        private ComboBox cboChucVu;
        private Label label4;
        private Label label3;
        private Button btnHuy;
        private Button btnOK;
        public CheckBox chkHienMK;
        internal TextBox txtMatKhau;
        internal TextBox txtTenDangNhap;
        private Label label2;
        private Label label1;
    }
}