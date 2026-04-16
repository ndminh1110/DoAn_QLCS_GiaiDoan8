using Microsoft.Reporting.WinForms;
using QLCS.Data;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLCSDbContext context = new QLCSDbContext();

        QLCSDataset.ThongKeDoanhThuDataTableDataTable doanhThuDataTable =
            new QLCSDataset.ThongKeDoanhThuDataTableDataTable();

        string reportsFolder = Application.StartupPath
            .Replace("bin\\Debug\\net5.0-windows", "Reports");

        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value  = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;

            LoadReport(tuNgay: null, denNgay: null, moTa: "(Tất cả thời gian)");
        }

        private void btnHien_Click(object sender, EventArgs e)
        {
            LoadReport(tuNgay: null, denNgay: null, moTa: "(Tất cả thời gian)");
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadReport(
                tuNgay: dtpTuNgay.Value.Date,
                denNgay: dtpDenNgay.Value.Date,
                moTa: "Từ ngày " + dtpTuNgay.Text + " - Đến ngày: " + dtpDenNgay.Text
            );
        }

        private void LoadReport(DateTime? tuNgay, DateTime? denNgay, string moTa)
        {
            try
            {
                var query = context.Show
                    .Select(r => new
                    {
                        ShowId = r.ShowId.ToString(),
                        TenShow = r.TenShow,
                        NgayDien = r.NgDien, 
                        GiaVe = r.GiaVe,
                        SoLuong = (decimal)r.SoLuong,
                        TongTien = r.GiaVe * r.SoLuong
                    });

                if (tuNgay.HasValue && denNgay.HasValue)
                {
                    DateTime ngayBatDau = tuNgay.Value.Date;
                    DateTime ngayKetThuc = denNgay.Value.Date.AddDays(1);

                    query = query.Where(r =>
                        r.NgayDien >= ngayBatDau &&
                        r.NgayDien < ngayKetThuc);
                }

                var danhSach = query.ToList();

                doanhThuDataTable.Clear();

                foreach (var row in danhSach)
                {
                    doanhThuDataTable.AddThongKeDoanhThuDataTableRow(
                        row.ShowId,
                        row.TenShow,
                        row.NgayDien,
                        row.GiaVe,
                        row.SoLuong,
                        row.TongTien
                    );
                }

                reportViewer.LocalReport.DataSources.Clear();

                // Load .rdlc bằng Stream
                string reportPath = Path.Combine(Application.StartupPath, "Reports", "rptThongKeDoanhThu.rdlc");

                using (FileStream stream = new FileStream(reportPath, FileMode.Open))
                {
                    reportViewer.LocalReport.LoadReportDefinition(stream);
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name  = "ThongKeDoanhThu";
                reportDataSource.Value = doanhThuDataTable;
                reportViewer.LocalReport.DataSources.Add(reportDataSource);

                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", moTa);
                reportViewer.LocalReport.SetParameters(reportParameter);

                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode    = ZoomMode.Percent;
                reportViewer.ZoomPercent = 100;
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += "\n\nChi tiết: " + ex.InnerException.Message;
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}