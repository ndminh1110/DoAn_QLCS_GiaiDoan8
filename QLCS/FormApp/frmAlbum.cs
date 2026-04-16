using ClosedXML.Excel;
using QLCS.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmAlbum : Form
    {
        bool Them = false;

        public frmAlbum()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dataGridView1.DataSource = ctx.Album.ToList();

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                if (col.Name == "CaSi" || col.Name == "AlbumSingles")
                    col.Visible = false;

            // Xóa cột cũ nếu có rồi tạo lại
            if (dataGridView1.Columns.Contains("DanhSachBaiHat"))
                dataGridView1.Columns.Remove("DanhSachBaiHat");

            dataGridView1.Columns.Add("DanhSachBaiHat", "Bài hát");

            using var ctx2 = new QLCSDbContext();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["AlbumId"].Value == null) continue;
                string albumId = row.Cells["AlbumId"].Value.ToString();
                var tenBaiHat = ctx2.AlbumSingle
                    .Where(a => a.AlbumId == albumId)
                    .Select(a => a.Single.TenBH)
                    .ToList();
                row.Cells["DanhSachBaiHat"].Value = string.Join(", ", tenBaiHat);
            }
        }

        void LoadComboBox()
        {
            using var ctx = new QLCSDbContext();

            // Ca sĩ
            var dsCaSi = ctx.CaSi.ToList();
            cboCS.DataSource = dsCaSi;
            cboCS.DisplayMember = "TenCS";
            cboCS.ValueMember = "CaSiId";
            cboCS.SelectedIndex = -1;
        }

        private void lBH_MouseDown(object sender, MouseEventArgs e)
        {
            int index = lBH.IndexFromPoint(e.Location);
            if (index < 0) return;

            // Toggle chọn/bỏ chọn
            lBH.SetSelected(index, !lBH.GetSelected(index));
        }

        void LoadDanhSachBaiHat(string albumIdHienTai = null)
        {
            using var ctx = new QLCSDbContext();

            // Lấy các BaiHatId đã có trong album khác (không phải album hiện tại)
            var daBiDung = ctx.AlbumSingle
                .Where(a => albumIdHienTai == null || a.AlbumId != albumIdHienTai)
                .Select(a => a.BaiHatId)
                .ToList();

            var dsBaiHat = ctx.Single
                .Where(b => !daBiDung.Contains(b.BaiHatId))
                .ToList();

            lBH.DataSource = dsBaiHat;
            lBH.DisplayMember = "TenBH";
            lBH.ValueMember = "BaiHatId";
        }

        void ClearForm()
        {
            txtMaAlbum.Clear();
            txtTenAlbum.Clear();
            dtpNgLap.Value = DateTime.Now;
            cboCS.SelectedIndex = -1;
            // Bỏ chọn tất cả bài hát
            for (int i = 0; i < lBH.Items.Count; i++)
                lBH.SetSelected(i, false);
        }

        string AutoMaAlbum()
        {
            using var ctx = new QLCSDbContext();

            var dsSo = ctx.Album
                .Select(a => a.AlbumId)
                .ToList()
                .Where(id => id.StartsWith("Album") && id.Length == 9
                             && int.TryParse(id.Substring(5), out _))
                .Select(id => int.Parse(id.Substring(5)))
                .OrderBy(so => so)
                .ToList();

            int soMoi = 1;
            foreach (var so in dsSo)
            {
                if (so == soMoi) soMoi++;
                else break;
            }

            return "Album" + soMoi.ToString("D4");
        }

        private void frmAlbum_Load(object sender, EventArgs e)
        {
            txtMaAlbum.Enabled = false;
            lBH.SelectionMode = SelectionMode.MultiSimple; // cho chọn nhiều
            LoadComboBox();
            LoadDanhSachBaiHat();
            LoadData();
            LoadDanhSachBaiHat();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                string albumId = row.Cells["AlbumId"].Value?.ToString();

                txtMaAlbum.Text  = albumId;
                txtTenAlbum.Text = row.Cells["TenAlbum"].Value?.ToString();
                dtpNgLap.Value   = Convert.ToDateTime(row.Cells["NgPhatHanh"].Value);
                cboCS.SelectedValue = row.Cells["CSId"].Value?.ToString() ?? "";

                LoadDanhSachBaiHat(albumId);

                // Load các bài hát đã chọn của album này
                using var ctx = new QLCSDbContext();
                var dsBaiHatCuaAlbum = ctx.AlbumSingle
                    .Where(a => a.AlbumId == albumId)
                    .Select(a => a.BaiHatId)
                    .ToList();

                for (int i = 0; i < lBH.Items.Count; i++)
                {
                    var bh = (BaiHat)lBH.Items[i];
                    lBH.SetSelected(i, dsBaiHatCuaAlbum.Contains(bh.BaiHatId));
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaAlbum.Enabled = false;
            txtMaAlbum.Text = AutoMaAlbum();
            LoadDanhSachBaiHat(); // load lại danh sách bài hát chưa thuộc album nào
            txtTenAlbum.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaAlbum.Text == "")
            {
                MessageBox.Show("Vui lòng chọn Album cần sửa từ danh sách!");
                return;
            }
            Them = false;
            txtMaAlbum.Enabled = false;
            txtTenAlbum.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaAlbum.Text.Trim() == "" || txtTenAlbum.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên Album!");
                return;
            }
            if (cboCS.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Ca sĩ!");
                return;
            }
            if (lBH.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 bài hát!");
                return;
            }

            try
            {
                var ctx = new QLCSDbContext();
                string maAlbum = txtMaAlbum.Text.Trim();

                if (Them)
                {
                    var exists = ctx.Album.Find(maAlbum);
                    if (exists != null)
                    {
                        maAlbum = AutoMaAlbum();
                        txtMaAlbum.Text = maAlbum;
                    }

                    Album album = new Album()
                    {
                        AlbumId    = maAlbum,
                        TenAlbum   = txtTenAlbum.Text.Trim(),
                        NgPhatHanh = dtpNgLap.Value,
                        CSId       = cboCS.SelectedValue.ToString()
                    };
                    ctx.Album.Add(album);

                    // Thêm các bài hát đã chọn vào AlbumSingle
                    foreach (var item in lBH.SelectedItems)
                    {
                        var bh = (BaiHat)item;
                        ctx.AlbumSingle.Add(new AlbumSingle()
                        {
                            AlbumId  = maAlbum,
                            BaiHatId = bh.BaiHatId
                        });
                    }
                }
                else
                {
                    var album = ctx.Album.Find(maAlbum);
                    if (album == null)
                    {
                        MessageBox.Show("Không tìm thấy Album cần sửa!");
                        ctx.Dispose();
                        return;
                    }

                    album.TenAlbum   = txtTenAlbum.Text.Trim();
                    album.NgPhatHanh = dtpNgLap.Value;
                    album.CSId       = cboCS.SelectedValue.ToString();

                    // Xóa bài hát cũ rồi thêm lại bài hát mới
                    var bhCu = ctx.AlbumSingle.Where(a => a.AlbumId == maAlbum).ToList();
                    ctx.AlbumSingle.RemoveRange(bhCu);

                    foreach (var item in lBH.SelectedItems)
                    {
                        var bh = (BaiHat)item;
                        ctx.AlbumSingle.Add(new AlbumSingle()
                        {
                            AlbumId  = maAlbum,
                            BaiHatId = bh.BaiHatId
                        });
                    }
                }

                int rows = ctx.SaveChanges();
                ctx.Dispose();

                if (rows > 0)
                    MessageBox.Show("Lưu thành công!");
                else
                    MessageBox.Show("Không có dòng nào được lưu!");

                Them = false;
                txtMaAlbum.Enabled = false;
                LoadData();
                LoadDanhSachBaiHat(); // reload lại list
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaAlbum.Text == "")
            {
                MessageBox.Show("Vui lòng chọn Album cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa Album [{txtTenAlbum.Text}] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                string maAlbum = txtMaAlbum.Text;

                // Xóa bài hát liên quan trước
                var bhLienQuan = ctx.AlbumSingle
                    .Where(a => a.AlbumId == maAlbum).ToList();
                ctx.AlbumSingle.RemoveRange(bhLienQuan);

                var album = ctx.Album.Find(maAlbum);
                if (album != null)
                {
                    ctx.Album.Remove(album);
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
            txtMaAlbum.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTenAlbum.Text.Trim();

            using var ctx = new QLCSDbContext();

            var ketQua = ctx.Album
                .Where(t => string.IsNullOrEmpty(keyword) || t.TenAlbum.Contains(keyword))
                .ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy Album nào có tên: " + keyword,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = ctx.Album.ToList(); // load lại toàn bộ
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
                            string id = r["AlbumId"].ToString();
                            if (ctx.Album.Find(id) != null) continue;

                            Album ab = new Album()
                            {
                                AlbumId    = r["AlbumId"].ToString(),
                                TenAlbum   = r["TenAlbum"].ToString(),
                                NgPhatHanh = DateTime.TryParse(r["NgPhatHanh"].ToString(), out DateTime ng) ? ng : DateTime.Now,
                                CSId       = string.IsNullOrEmpty(r["CSId"].ToString()) ? null : r["CSId"].ToString()
                            };
                            ctx.Album.Add(ab);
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
                    MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "Album_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("AlbumId",    typeof(string)),
                        new DataColumn("TenAlbum",   typeof(string)),
                        new DataColumn("NgPhatHanh", typeof(string)),
                        new DataColumn("CSId",       typeof(string))
                    });

                    using var ctx = new QLCSDbContext();
                    var dsAlbum = ctx.Album.ToList();
                    if (dsAlbum != null)
                    {
                        foreach (var ab in dsAlbum)
                            table.Rows.Add(
                                ab.AlbumId,
                                ab.TenAlbum,
                                ab.NgPhatHanh.ToShortDateString(), // không nullable, dùng thẳng
                                ab.CSId ?? ""
                            );
                    }

                    using (IXLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "Album");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}