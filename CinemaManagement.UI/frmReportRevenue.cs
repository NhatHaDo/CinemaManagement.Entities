using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using System.IO;
using System.Drawing;

namespace CinemaManagement.UI
{
    public partial class frmReportRevenue : Form
    {
        private readonly IReportService _reportService;

        public frmReportRevenue(IReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        }

        private async void frmReportRevenue_Load(object sender, EventArgs e)
        {
            try
            {
                dtpRevenueFrom.Value = DateTime.Today.AddDays(-30);
                dtpRevenueTo.Value = DateTime.Today;

                if (cboTopCount.Items.Count > 0)
                    cboTopCount.SelectedIndex = 0;

                if (cboTimeRange.Items.Count > 0)
                    cboTimeRange.SelectedIndex = 2;

                await LoadDashboard();
                await LoadRevenue();
                await LoadTopMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi");
            }
        }

        // DASHBOARD 
        private async System.Threading.Tasks.Task LoadDashboard()
        {
            try
            {
                var dashboard = await _reportService.GetDashboardDataAsync();
                if (dashboard == null) return;

                lblTotalMovies.Text = dashboard.TotalMovies.ToString();
                lblTotalShowtimes.Text = dashboard.TotalShowtimes.ToString();
                lblTicketsToday.Text = dashboard.TotalTicketsToday.ToString();
                lblRevenueToday.Text = dashboard.RevenueTodayDisplay;
                lblTicketsMonth.Text = dashboard.TotalTicketsThisMonth.ToString();
                lblRevenueMonth.Text = dashboard.RevenueThisMonthDisplay;

                var fromDate = DateTime.Today.AddDays(-6);
                var toDate = DateTime.Today;

                var revenue = await _reportService.GetRevenueByDateRangeAsync(fromDate, toDate);
                if (revenue == null) return;

                var revenueList = revenue.ToList();

                var dashboardData = Enumerable.Range(0, 7)
                    .Select(i =>
                    {
                        var date = fromDate.AddDays(i);
                        var r = revenueList.FirstOrDefault(x => x.Date.Date == date.Date);
                        return new
                        {
                            Ngày = date.ToString("dd/MM/yyyy"),
                            SốVé = r?.TotalTickets ?? 0,
                            DoanhThu = r?.TotalRevenue ?? 0m
                        };
                    }).ToList();

                dgvDashboardRevenue.DataSource = dashboardData;
                dgvDashboardRevenue.AllowUserToAddRows = false;

                if (dgvDashboardRevenue.Columns.Count >= 3)
                {
                    dgvDashboardRevenue.Columns[0].Width = 150;

                    dgvDashboardRevenue.Columns[1].HeaderText = "Số vé";
                    dgvDashboardRevenue.Columns[1].Width = 100;
                    dgvDashboardRevenue.Columns[1].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    dgvDashboardRevenue.Columns[2].HeaderText = "Doanh thu (VNĐ)";
                    dgvDashboardRevenue.Columns[2].DefaultCellStyle.Format = "N0";
                    dgvDashboardRevenue.Columns[2].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                decimal maxRevenue = 0;
                DataGridViewRow maxRow = null;

                foreach (DataGridViewRow row in dgvDashboardRevenue.Rows)
                {
                    if (row?.Cells == null || row.Cells.Count < 3)
                        continue;

                    if (decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal rev))
                    {
                        if (rev > maxRevenue)
                        {
                            maxRevenue = rev;
                            maxRow = row;
                        }
                    }
                }

                if (maxRow != null)
                    maxRow.DefaultCellStyle.BackColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi dashboard:\n{ex.Message}", "Lỗi");
            }
        }

        //  REVENUE 
        private async System.Threading.Tasks.Task LoadRevenue()
        {
            try
            {
                var fromDate = dtpRevenueFrom.Value.Date;
                var toDate = dtpRevenueTo.Value.Date;

                if (fromDate > toDate)
                {
                    MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc!");
                    return;
                }

                var revenue = await _reportService.GetRevenueByDateRangeAsync(fromDate, toDate);

                var list = revenue == null
                    ? new List<RevenueReportDTO>()
                    : revenue.ToList();

                dgvRevenue.DataSource = list;
                dgvRevenue.AllowUserToAddRows = false;

                if (dgvRevenue.Columns.Contains("Date"))
                    dgvRevenue.Columns["Date"].Visible = false;

                if (dgvRevenue.Columns.Contains("DateDisplay"))
                    dgvRevenue.Columns["DateDisplay"].HeaderText = "Ngày";

                if (dgvRevenue.Columns.Contains("TotalTickets"))
                {
                    dgvRevenue.Columns["TotalTickets"].HeaderText = "Số vé";
                    dgvRevenue.Columns["TotalTickets"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvRevenue.Columns.Contains("TotalRevenue"))
                {
                    dgvRevenue.Columns["TotalRevenue"].HeaderText = "Doanh thu (VNĐ)";
                    dgvRevenue.Columns["TotalRevenue"].DefaultCellStyle.Format = "N0";
                    dgvRevenue.Columns["TotalRevenue"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                lblRevenueSummary.Text = list.Any()
                    ? $"Tổng: {list.Sum(x => x.TotalTickets)} vé - {list.Sum(x => x.TotalRevenue):N0} VNĐ"
                    : "Không có dữ liệu";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private async void btnLoadRevenue_Click(object sender, EventArgs e)
        {
            await LoadRevenue();
        }

        //TOP MOVIES
        private async System.Threading.Tasks.Task LoadTopMovies()
        {
            try
            {
                if (cboTopCount.SelectedItem == null || cboTimeRange.SelectedIndex < 0)
                    return;

                if (!int.TryParse(cboTopCount.SelectedItem.ToString(), out int top))
                    return;

                DateTime? from = null, to = null;

                switch (cboTimeRange.SelectedIndex)
                {
                    case 0:
                        from = DateTime.Today;
                        to = DateTime.Today.AddDays(1);
                        break;
                    case 1:
                        from = DateTime.Today.AddDays(-6);
                        to = DateTime.Today.AddDays(1);
                        break;
                    case 2:
                        from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        to = from.Value.AddMonths(1).AddDays(-1);
                        break;
                    case 3:
                        from = new DateTime(DateTime.Today.Year, 1, 1);
                        to = new DateTime(DateTime.Today.Year, 12, 31);
                        break;
                }

                var movies = await _reportService.GetTopMoviesAsync(top, from, to);
                var list = movies?.ToList() ?? new List<TopMovieDTO>();

                dgvTopMovies.DataSource = list;
                dgvTopMovies.AllowUserToAddRows = false;

                if (dgvTopMovies.Columns.Contains("MovieName"))
                    dgvTopMovies.Columns["MovieName"].HeaderText = "Tên phim";

                if (dgvTopMovies.Columns.Contains("TotalTickets"))
                {
                    dgvTopMovies.Columns["TotalTickets"].HeaderText = "Số vé";
                    dgvTopMovies.Columns["TotalTickets"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvTopMovies.Columns.Contains("TotalRevenue"))
                {
                    dgvTopMovies.Columns["TotalRevenue"].HeaderText = "Doanh thu (VNĐ)";
                    dgvTopMovies.Columns["TotalRevenue"].DefaultCellStyle.Format = "N0";
                    dgvTopMovies.Columns["TotalRevenue"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                for (int i = 0; i < Math.Min(3, dgvTopMovies.Rows.Count); i++)
                {
                    dgvTopMovies.Rows[i].DefaultCellStyle.BackColor =
                        i == 0 ? Color.Gold :
                        i == 1 ? Color.Silver :
                                 Color.LightYellow;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi Top Movies:\n{ex.Message}", "Lỗi");
            }
        }

        private async void btnLoadTopMovies_Click(object sender, EventArgs e)
        {
            await LoadTopMovies();
        }
    }
}
