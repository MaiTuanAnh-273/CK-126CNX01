using PetManagementSystem.DAL;
using PetManagementSystem.Helpers;

namespace PetManagementSystem.GUI;

public class frmStatistic : Form
{
    private readonly DataGridView _grid = frmMain.CreateGrid();
    private readonly DataGridView _revenueGrid = frmMain.CreateGrid();

    public frmStatistic()
    {
        Text = "Thống kê doanh thu";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildView();
        LoadStatistics();
    }

    private void BuildView()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 8, 0, 8), WrapContents = false, BackColor = BackColor };
        var csv = frmMain.CreateActionButton("Xuất báo cáo CSV", Color.FromArgb(43, 126, 91), Color.White);
        var backup = frmMain.CreateActionButton("Sao lưu XML", Color.White, Color.FromArgb(55, 75, 88));
        csv.Click += (_, _) => ExportCsv();
        backup.Click += (_, _) => BackupXml();
        toolbar.Controls.Add(csv);
        toolbar.Controls.Add(backup);

        var split = new SplitContainer { Size = new Size(900, 600), Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 300, Panel1MinSize = 140, Panel2MinSize = 120 };
        split.Panel1.Controls.Add(_grid);
        var revenue = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = Color.White };
        revenue.Controls.Add(_revenueGrid);
        revenue.Controls.Add(new Label { Text = "Doanh thu theo tháng", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        split.Panel2.Controls.Add(revenue);
        Controls.Add(split);
        Controls.Add(toolbar);
    }

    private void LoadStatistics()
    {
        var statistics = new StatisticDAL();
        _grid.DataSource = statistics.GetPetStatistics();
        _revenueGrid.DataSource = statistics.GetRevenueByMonth(DateTime.Today.AddYears(-2), DateTime.Today);
        if (_revenueGrid.Columns.Contains("Doanh thu")) _revenueGrid.Columns["Doanh thu"].DefaultCellStyle.Format = "N0";
    }

    private void ExportCsv()
    {
        using var picker = new SaveFileDialog { Title = "Xuất báo cáo thống kê", Filter = "Tệp CSV (*.csv)|*.csv", FileName = $"BaoCaoThuCung_{DateTime.Now:yyyyMMdd}.csv", AddExtension = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            ReportExportHelper.ExportStatisticsCsv(picker.FileName);
            MessageBox.Show(this, "Đã xuất báo cáo CSV thành công.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Không thể xuất báo cáo: {exception.Message}", "Lỗi xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BackupXml()
    {
        using var picker = new FolderBrowserDialog { Description = "Chọn thư mục lưu bản sao lưu XML", UseDescriptionForTitle = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var backup = ReportExportHelper.BackupXmlFiles(picker.SelectedPath);
            MessageBox.Show(this, $"Đã sao lưu XML tại:\n{backup}", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Không thể sao lưu: {exception.Message}", "Lỗi sao lưu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
