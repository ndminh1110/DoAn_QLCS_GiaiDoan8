using QLCS.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

using ClosedXML.Excel;

namespace QLCS.FormApp
{
    public partial class frmTacGia : Form
    {
        bool Them = false;

        public frmTacGia()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dataGridView1.DataSource = ctx.TacGia.ToList();
        }

        void ClearForm()
        {
            txtMaTG.Clear();
            txtTenTG.Clear();
            txtSDT.Clear();
            txtDChi.Clear();
            cboGTinh.SelectedIndex = 0;
            dtpNgSinh.Value = DateTime.Now;
        }

        // Auto tạo mã: lấp đầy mã bị thiếu
        string AutoMaTG()
        {
            using var ctx = new QLCSDbContext();

            // Lấy tất cả số hiện có: TG0001 → 1, TG0002 → 2...
            var dsSo = ctx.TacGia
                .Select(t => t.TacGiaId)
                .ToList()
                .Where(id => id.StartsWith("TG") && id.Length == 6
                             && int.TryParse(id.Substring(2), out _))
                .Select(id => int.Parse(id.Substring(2)))
                .OrderBy(so => so)
                .ToList();

            // Tìm số nhỏ nhất bị thiếu bắt đầu từ 1
            int soMoi = 1;
            foreach (var so in dsSo)
            {
                if (so == soMoi) soMoi++;
                else break;
            }

            return "TG" + soMoi.ToString("D4");
        }

        private void frmTacGia_Load(object sender, EventArgs e)
        {
            txtMaTG.Enabled = false;
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                txtMaTG.Text    = row.Cells["TacGiaId"].Value.ToString();
                txtTenTG.Text   = row.Cells["TenTG"].Value.ToString();
                dtpNgSinh.Value = Convert.ToDateTime(row.Cells["NgSinh"].Value);
                cboGTinh.Text   = row.Cells["GTinh"].Value?.ToString();
                txtSDT.Text     = row.Cells["SDT"].Value.ToString();
                txtDChi.Text    = row.Cells["DChi"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaTG.Enabled = false; // không cho sửa, tự động sinh
            txtMaTG.Text = AutoMaTG(); // hiển thị mã sẽ được dùng
            txtTenTG.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa từ danh sách!");
                return;
            }

            Them = false;
            txtMaTG.Enabled = false; // không cho sửa khóa chính
            txtTenTG.Focus();
            MessageBox.Show("Bạn có thể chỉnh sửa thông tin, sau đó nhấn Lưu.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text.Trim() == "" || txtTenTG.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên tác giả!");
                return;
            }

            if (txtSDT.Text.Trim() != "")
            {
                using var ctxCheck = new QLCSDbContext();
                var trung = ctxCheck.TacGia
                    .Where(t => t.SDT == txtSDT.Text.Trim()
                             && t.TacGiaId != txtMaTG.Text.Trim()) // loại trừ chính nó khi sửa
                    .FirstOrDefault();

                if (trung != null)
                {
                    MessageBox.Show($"Số điện thoại [{txtSDT.Text.Trim()}] đã được dùng bởi tác giả [{trung.TenTG}]!");
                    txtSDT.Focus();
                    return;
                }
            }

            try
            {
                var ctx = new QLCSDbContext();

                if (Them)
                {
                    // Kiểm tra mã đã tồn tại chưa (phòng trường hợp race condition)
                    var exists = ctx.TacGia.Find(txtMaTG.Text.Trim());
                    if (exists != null)
                    {
                        // Sinh mã mới nếu bị trùng
                        txtMaTG.Text = AutoMaTG();
                    }

                    TacGia tg = new TacGia()
                    {
                        TacGiaId = txtMaTG.Text.Trim(),
                        TenTG    = txtTenTG.Text.Trim(),
                        SDT      = txtSDT.Text.Trim(),
                        DChi     = txtDChi.Text.Trim(),
                        NgSinh   = dtpNgSinh.Value,
                        GTinh    = cboGTinh.Text
                    };
                    ctx.TacGia.Add(tg);
                }
                else
                {
                    var tg = ctx.TacGia.Find(txtMaTG.Text.Trim());
                    if (tg != null)
                    {
                        tg.TenTG  = txtTenTG.Text.Trim();
                        tg.SDT    = txtSDT.Text.Trim();
                        tg.DChi   = txtDChi.Text.Trim();
                        tg.NgSinh = dtpNgSinh.Value;
                        tg.GTinh  = cboGTinh.Text;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tác giả cần sửa!");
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
                txtMaTG.Enabled = false;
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
            if (txtMaTG.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa tác giả [{txtMaTG.Text}] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                var tg = ctx.TacGia.Find(txtMaTG.Text);
                if (tg != null)
                {
                    ctx.TacGia.Remove(tg);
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
            txtMaTG.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTenTG.Text.Trim();

            using var ctx = new QLCSDbContext();

            var ketQua = ctx.TacGia
                .Where(t => string.IsNullOrEmpty(keyword) || t.TenTG.Contains(keyword))
                .ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tác giả nào có tên: " + keyword,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = ctx.TacGia.ToList(); // load lại toàn bộ
            }
            else
            {
                dataGridView1.DataSource = ketQua;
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
                            string id = r["TacGiaId"].ToString();
                            if (ctx.TacGia.Find(id) != null) continue; // bỏ qua nếu đã tồn tại

                            TacGia tg = new TacGia()
                            {
                                TacGiaId = id,
                                TenTG    = r["TenTG"].ToString(),
                                SDT      = r["SDT"].ToString(),
                                DChi     = r["DChi"].ToString(),
                                NgSinh   = DateTime.TryParse(r["NgSinh"].ToString(), out DateTime ns) ? ns : DateTime.Now,
                                GTinh    = r["GTinh"].ToString()
                            };
                            ctx.TacGia.Add(tg);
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
            saveFileDialog.FileName = "TacGia_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[]
                    {
                new DataColumn("TacGiaId", typeof(string)),
                new DataColumn("TenTG",    typeof(string)),
                new DataColumn("NgSinh",   typeof(string)),
                new DataColumn("GTinh",    typeof(string)),
                new DataColumn("SDT",      typeof(string)),
                new DataColumn("DChi",     typeof(string))
                    });

                    using var ctx = new QLCSDbContext();
                    var dsTacGia = ctx.TacGia.ToList();
                    if (dsTacGia != null)
                    {
                        foreach (var tg in dsTacGia)
                            table.Rows.Add(tg.TacGiaId, tg.TenTG,
                                tg.NgSinh.HasValue ? tg.NgSinh.Value.ToShortDateString() : "", tg.GTinh, tg.SDT, tg.DChi);
                    }

                    using (IXLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "TacGia");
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