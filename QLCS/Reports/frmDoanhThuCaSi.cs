using Microsoft.Reporting.WinForms;
using QLCS.Data;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.Reports
{
    public partial class frmDoanhThuCaSi : Form
    {
        QLCSDbContext context = new QLCSDbContext();

        QLCSDataset.DoanhThuCaSiDataTable doanhThuCaSiDataTable =
            new QLCSDataset.DoanhThuCaSiDataTable();

        public frmDoanhThuCaSi()
        {
            InitializeComponent();
        }

        private void frmDoanhThuCaSi_Load(object sender, EventArgs e)
        {
            LoadComboBoxCaSi();
        }

        private void LoadComboBoxCaSi()
        {
            var danhSachCaSi = context.CaSi
                .Select(cs => new { cs.CaSiId, cs.TenCS })
                .OrderBy(cs => cs.TenCS)
                .ToList();

            cboCaSi.DataSource    = danhSachCaSi;
            cboCaSi.DisplayMember = "TenCS";
            cboCaSi.ValueMember   = "CaSiId";
            cboCaSi.SelectedIndex = -1;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (cboCaSi.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn ca sĩ!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string caSiId = cboCaSi.SelectedValue.ToString();
            string tenCS = cboCaSi.Text;

            LoadReport(caSiId, tenCS);
        }

        private void LoadReport(string caSiId, string tenCS)
        {
            try
            {
                var result = context.CaSi
                    .Where(cs => cs.CaSiId == caSiId)
                    .Select(cs => new
                    {
                        cs.CaSiId,
                        cs.TenCS,
                        cs.CatXe,
                        SoShow = (decimal)cs.ShowCaSis.Count,
                        TongDoanhThu = cs.CatXe * (decimal)cs.ShowCaSis.Count
                    })
                    .FirstOrDefault();

                doanhThuCaSiDataTable.Clear();

                if (result != null)
                {
                    doanhThuCaSiDataTable.AddDoanhThuCaSiRow(
                        result.CaSiId,
                        result.TenCS,
                        result.SoShow,
                        (decimal)result.CatXe,
                        result.TongDoanhThu
                    );
                }

                reportViewer1.LocalReport.DataSources.Clear();

                string reportsFolder = Application.StartupPath
                        .Replace("bin\\Debug\\net8.0-windows", "Reports");

                string reportPath = Path.Combine(reportsFolder, "rptDoanhThuCaSi.rdlc");

                using (FileStream stream = new FileStream(reportPath, FileMode.Open))
                {
                    reportViewer1.LocalReport.LoadReportDefinition(stream);
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name  = "DoanhThuCaSi";
                reportDataSource.Value = doanhThuCaSiDataTable;
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);

                // Tham số mô tả hiển thị tên ca sĩ từ ComboBox
                ReportParameter moTa = new ReportParameter(
                    "MoTaKetQuaHienThi", "Ca sĩ: " + tenCS);
                reportViewer1.LocalReport.SetParameters(moTa);

                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode    = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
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