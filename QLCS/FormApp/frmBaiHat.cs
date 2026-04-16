using ClosedXML.Excel;
using QLCS.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmBaiHat : Form
    {
        bool Them = false;

        public frmBaiHat()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dgvBaiHat.DataSource = ctx.Single.ToList();
        }

        void LoadComboBox()
        {
            using var ctx = new QLCSDbContext();
            var dsCaSi = ctx.CaSi.ToList();

            // Ca sĩ chính
            cboCS.DataSource = dsCaSi.ToList();
            cboCS.DisplayMember = "TenCS";
            cboCS.ValueMember = "CaSiId";
            cboCS.SelectedIndex = -1;

            // Ca sĩ hỗ trợ - thêm ô trống đầu tiên
            var dsCaSiHoTro = ctx.CaSi.ToList();
            cboCSHoTro.DataSource = dsCaSiHoTro;
            cboCSHoTro.DisplayMember = "TenCS";
            cboCSHoTro.ValueMember = "CaSiId";
            cboCSHoTro.SelectedIndex = -1;

            // Tác giả
            var dsTacGia = ctx.TacGia.ToList();
            cboTG.DataSource = dsTacGia;
            cboTG.DisplayMember = "TenTG";
            cboTG.ValueMember = "TacGiaId";
            cboTG.SelectedIndex = -1;
        }

        void ClearForm()
        {
            txtMaBH.Clear();
            txtTenBH.Clear();
            dtpNgPhat.Value = DateTime.Now;
            cboCS.SelectedIndex = -1;
            cboCSHoTro.SelectedIndex = -1;
            cboTG.SelectedIndex = -1;
        }

        string AutoMaBH()
        {
            using var ctx = new QLCSDbContext();

            var dsSo = ctx.Single
                .Select(b => b.BaiHatId)
                .ToList()
                .Where(id => id.StartsWith("BH") && id.Length == 6
                             && int.TryParse(id.Substring(2), out _))
                .Select(id => int.Parse(id.Substring(2)))
                .OrderBy(so => so)
                .ToList();

            int soMoi = 1;
            foreach (var so in dsSo)
            {
                if (so == soMoi) soMoi++;
                else break;
            }

            return "BH" + soMoi.ToString("D4");
        }

        private void frmBaiHat_Load(object sender, EventArgs e)
        {
            txtMaBH.Enabled = false;
            LoadComboBox();
            LoadData();
        }

        private void dgvBaiHat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dgvBaiHat.Rows[e.RowIndex];
                txtMaBH.Text    = row.Cells["BaiHatId"].Value?.ToString();
                txtTenBH.Text   = row.Cells["TenBH"].Value?.ToString();
                dtpNgPhat.Value = Convert.ToDateTime(row.Cells["NgPhatHanh"].Value);

                // Dùng cách set Text thay vì SelectedValue để tránh null error
                cboCS.SelectedValue     = row.Cells["CaSiId"].Value?.ToString() ?? "";
                cboTG.SelectedValue     = row.Cells["TacGiaId"].Value?.ToString() ?? "";

                // CaSiHoTroId có thể null → kiểm tra trước
                var hoTroId = row.Cells["CaSiHoTroId"].Value?.ToString();
                if (hoTroId != null)
                    cboCSHoTro.SelectedValue = hoTroId;
                else
                    cboCSHoTro.SelectedIndex = -1; // không chọn gì
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaBH.Enabled = false;
            txtMaBH.Text = AutoMaBH();
            txtTenBH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaBH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn bài hát cần sửa từ danh sách!");
                return;
            }
            Them = false;
            txtMaBH.Enabled = false;
            txtTenBH.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaBH.Text.Trim() == "" || txtTenBH.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên bài hát!");
                return;
            }
            if (cboCS.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Ca sĩ chính!");
                return;
            }
            if (cboTG.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Tác giả!");
                return;
            }

            try
            {
                var ctx = new QLCSDbContext();

                if (Them)
                {
                    var exists = ctx.Single.Find(txtMaBH.Text.Trim());
                    if (exists != null)
                        txtMaBH.Text = AutoMaBH();

                    BaiHat bh = new BaiHat()
                    {
                        BaiHatId     = txtMaBH.Text.Trim(),
                        TenBH        = txtTenBH.Text.Trim(),
                        NgPhatHanh   = dtpNgPhat.Value,
                        CaSiId       = cboCS.SelectedValue.ToString(),
                        TacGiaId     = cboTG.SelectedValue.ToString(),
                        CaSiHoTroId  = cboCSHoTro.SelectedValue?.ToString()
                    };
                    ctx.Single.Add(bh);
                }
                else
                {
                    var bh = ctx.Single.Find(txtMaBH.Text.Trim());
                    if (bh != null)
                    {
                        bh.TenBH       = txtTenBH.Text.Trim();
                        bh.NgPhatHanh  = dtpNgPhat.Value;
                        bh.CaSiId      = cboCS.SelectedValue.ToString();
                        bh.TacGiaId    = cboTG.SelectedValue.ToString();
                        bh.CaSiHoTroId = cboCSHoTro.SelectedValue?.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy bài hát cần sửa!");
                        ctx.Dispose();
                        return;
                    }
                }

                int rows = ctx.SaveChanges();
                ctx.Dispose();

                if (rows > 0)
                    MessageBox.Show("Lưu thành công!");
                else
                    MessageBox.Show("Không có dòng nào được lưu!");

                Them = false;
                txtMaBH.Enabled = false;
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaBH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn bài hát cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa bài hát [{txtTenBH.Text}] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                var bh = ctx.Single.Find(txtMaBH.Text);
                if (bh != null)
                {
                    ctx.Single.Remove(bh);
                    ctx.SaveChanges();
                    ctx.Dispose();
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Them = false;
            txtMaBH.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTenBH.Text.Trim();

            using var ctx = new QLCSDbContext();

            var ketQua = ctx.Single
                .Where(t => string.IsNullOrEmpty(keyword) || t.TenBH.Contains(keyword))
                .ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bài hát nào có tên: " + keyword,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvBaiHat.DataSource = ctx.Single.ToList(); // load lại toàn bộ
            }
            else
            {
                dgvBaiHat.DataSource = ketQua;
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (IXLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                    }

                    if (table.Rows.Count > 0)
                    {
                        using var ctx = new QLCSDbContext();
                        foreach (DataRow r in table.Rows)
                        {
                            string id = r["BaiHatId"].ToString();
                            if (ctx.Single.Find(id) != null) continue;

                            BaiHat bh = new BaiHat()
                            {
                                BaiHatId    = id,
                                TenBH       = r["TenBH"].ToString(),
                                NgPhatHanh  = DateTime.TryParse(r["NgPhatHanh"].ToString(), out DateTime ng) ? ng : DateTime.Now,
                                TacGiaId    = string.IsNullOrEmpty(r["TacGiaId"].ToString()) ? null : r["TacGiaId"].ToString(),
                                CaSiId      = string.IsNullOrEmpty(r["CaSiId"].ToString()) ? null : r["CaSiId"].ToString(),
                                CaSiHoTroId = string.IsNullOrEmpty(r["CaSiHoTroId"].ToString()) ? null : r["CaSiHoTroId"].ToString()
                            };
                            ctx.Single.Add(bh);
                        }
                        ctx.SaveChanges();
                        MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                        MessageBox.Show("Tập tin Excel rỗng.", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "BaiHat_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("BaiHatId",    typeof(string)),
                        new DataColumn("TenBH",       typeof(string)),
                        new DataColumn("NgPhatHanh",  typeof(string)),
                        new DataColumn("TacGiaId",    typeof(string)),
                        new DataColumn("CaSiId",      typeof(string)),
                        new DataColumn("CaSiHoTroId", typeof(string))
                    });

                    using var ctx = new QLCSDbContext();
                    var dsBaiHat = ctx.Single.ToList();
                    if (dsBaiHat != null)
                    {
                        foreach (var bh in dsBaiHat)
                            table.Rows.Add(
                                bh.BaiHatId,
                                bh.TenBH,
                                bh.NgPhatHanh.ToShortDateString(), // không nullable thì dùng thẳng
                                bh.TacGiaId,
                                bh.CaSiId,
                                bh.CaSiHoTroId
                            );
                    }

                    using (IXLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "BaiHat");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}