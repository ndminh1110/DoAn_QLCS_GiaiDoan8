using ClosedXML.Excel;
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
    public partial class frmCaSi : Form
    {
        bool Them = false;

        public frmCaSi()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dataGridView1.DataSource = ctx.CaSi.ToList();
        }

        void ClearForm()
        {
            txtMaCS.Clear();
            txtTenCS.Clear();
            txtSDT.Clear();
            txtDChi.Clear();
            cboGTinh.SelectedIndex = 0;
            dtpNgSinh.Value = DateTime.Now;
            txtCatXe.Clear();
        }

        string AutoMaCS()
        {
            using var ctx = new QLCSDbContext();

            // Lấy tất cả số hiện có: cs0001 → 1, cs0002 → 2...
            var dsSo = ctx.CaSi
                .Select(t => t.CaSiId)
                .ToList()
                .Where(id => id.StartsWith("CS") && id.Length == 6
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

            return "CS" + soMoi.ToString("D4");
        }

        private void frmCaSi_Load(object sender, EventArgs e)
        {
            txtMaCS.Enabled = false;
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                txtMaCS.Text    = row.Cells["CaSiId"].Value.ToString();
                txtTenCS.Text   = row.Cells["TenCS"].Value.ToString();
                dtpNgSinh.Value = Convert.ToDateTime(row.Cells["NgSinh"].Value);
                cboGTinh.Text   = row.Cells["GTinh"].Value?.ToString();
                txtSDT.Text     = row.Cells["SDT"].Value.ToString();
                txtDChi.Text    = row.Cells["DChi"].Value.ToString();
                txtCatXe.Text   = row.Cells["CatXe"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaCS.Enabled = false;
            txtMaCS.Text = AutoMaCS();
            txtTenCS.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaCS.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa tác giả [{txtMaCS.Text}] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                var cs = ctx.CaSi.Find(txtMaCS.Text);
                if (cs != null)
                {
                    ctx.CaSi.Remove(cs);
                    ctx.SaveChanges();
                    ctx.Dispose();
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaCS.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa từ danh sách!");
                return;
            }

            Them = false;
            txtMaCS.Enabled = false; // không cho sửa khóa chính
            txtTenCS.Focus();
            MessageBox.Show("Bạn có thể chỉnh sửa thông tin, sau đó nhấn Lưu.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaCS.Text.Trim() == "" || txtTenCS.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên tác giả!");
                return;
            }

            if (txtSDT.Text.Trim() != "")
            {
                using var ctxCheck = new QLCSDbContext();
                var trung = ctxCheck.CaSi
                    .Where(t => t.SDT == txtSDT.Text.Trim()
                             && t.CaSiId != txtMaCS.Text.Trim()) // loại trừ chính nó khi sửa
                    .FirstOrDefault();

                if (trung != null)
                {
                    MessageBox.Show($"Số điện thoại [{txtSDT.Text.Trim()}] đã được dùng bởi tác giả [{trung.TenCS}]!");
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
                    var exists = ctx.CaSi.Find(txtMaCS.Text.Trim());
                    if (exists != null)
                    {
                        // Sinh mã mới nếu bị trùng
                        txtMaCS.Text = AutoMaCS();
                    }

                    CaSi cs = new CaSi()
                    {
                        CaSiId = txtMaCS.Text.Trim(),
                        TenCS    = txtTenCS.Text.Trim(),
                        SDT      = txtSDT.Text.Trim(),
                        DChi     = txtDChi.Text.Trim(),
                        NgSinh   = dtpNgSinh.Value,
                        GTinh    = cboGTinh.Text,
                        CatXe    = int.TryParse(txtCatXe.Text.Trim(), out int catXeThem) ? catXeThem : 0
                    };
                    ctx.CaSi.Add(cs);
                }
                else
                {
                    var cs = ctx.CaSi.Find(txtMaCS.Text.Trim());
                    if (cs != null)
                    {
                        cs.TenCS  = txtTenCS.Text.Trim();
                        cs.SDT    = txtSDT.Text.Trim();
                        cs.DChi   = txtDChi.Text.Trim();
                        cs.NgSinh = dtpNgSinh.Value;
                        cs.GTinh  = cboGTinh.Text;
                        cs.CatXe   = int.TryParse(txtCatXe.Text.Trim(), out int catXeThem) ? catXeThem : 0;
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
                txtMaCS.Enabled = false;
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Them = false;
            txtMaCS.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTenCS.Text.Trim();

            using var ctx = new QLCSDbContext();

            var ketQua = ctx.CaSi
                .Where(t => string.IsNullOrEmpty(keyword) || t.TenCS.Contains(keyword))
                .ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy ca sĩ nào có tên: " + keyword,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = ctx.CaSi.ToList(); // load lại toàn bộ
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
                            string id = r["CaSiId"].ToString();
                            if (ctx.CaSi.Find(id) != null) continue; // bỏ qua nếu đã tồn tại

                            CaSi cs = new CaSi()
                            {
                                CaSiId = id,
                                TenCS    = r["TenCS"].ToString(),
                                SDT      = r["SDT"].ToString(),
                                DChi     = r["DChi"].ToString(),
                                NgSinh   = DateTime.TryParse(r["NgSinh"].ToString(), out DateTime ns) ? ns : DateTime.Now,
                                GTinh    = r["GTinh"].ToString(),
                                CatXe    = int.TryParse(r["CatXe"].ToString(), out int catXe) ? catXe : 0
                            };
                            ctx.CaSi.Add(cs);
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
            saveFileDialog.FileName = "CaSi_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[]
                    {
                new DataColumn("CaSiId", typeof(string)),
                new DataColumn("TenCS",    typeof(string)),
                new DataColumn("NgSinh",   typeof(string)),
                new DataColumn("GTinh",    typeof(string)),
                new DataColumn("SDT",      typeof(string)),
                new DataColumn("DChi",     typeof(string)),
                new DataColumn("CatXe",     typeof(int))
                    });

                    using var ctx = new QLCSDbContext();
                    var dsCaSi = ctx.CaSi.ToList();
                    if (dsCaSi != null)
                    {
                        foreach (var cs in dsCaSi)
                            table.Rows.Add(cs.CaSiId, cs.TenCS,
                                cs.NgSinh.HasValue ? cs.NgSinh.Value.ToShortDateString() : "", cs.GTinh, cs.SDT, cs.DChi);
                    }

                    using (IXLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "CaSi");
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
