using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmTicketManagement : Form
    {
        private readonly ITicketService _ticketService;
        private readonly IShowtimeService _showtimeService;

        public frmTicketManagement(
            ITicketService ticketService,
            IShowtimeService showtimeService)
        {
            InitializeComponent();
            _ticketService = ticketService;
            _showtimeService = showtimeService;
        }

        private async void frmTicketManagement_Load(object sender, EventArgs e)
        {
            // Set default date range (7 days)
            dtpFromDate.Value = DateTime.Today.AddDays(-7);
            dtpToDate.Value = DateTime.Today;

            await LoadTickets();
        }

        private async System.Threading.Tasks.Task LoadTickets()
        {
            try
            {
                var fromDate = dtpFromDate.Value.Date;
                var toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);

                var tickets = await _ticketService.GetTicketsByDateRangeAsync(fromDate, toDate);
                var ticketList = tickets.OrderByDescending(t => t.BookingDate).ToList();

                dgvTickets.DataSource = ticketList;
                ConfigureDataGridView();
                UpdateStatistics(ticketList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách vé:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dgvTickets.Columns["TicketID"].HeaderText = "Mã vé";
            dgvTickets.Columns["TicketID"].Width = 80;

            dgvTickets.Columns["CustomerName"].HeaderText = "Khách hàng";
            dgvTickets.Columns["CustomerName"].Width = 150;

            dgvTickets.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
            dgvTickets.Columns["PhoneNumber"].Width = 120;

            dgvTickets.Columns["MovieName"].HeaderText = "Phim";
            dgvTickets.Columns["MovieName"].Width = 200;

            dgvTickets.Columns["RoomName"].HeaderText = "Phòng";
            dgvTickets.Columns["RoomName"].Width = 80;

            dgvTickets.Columns["ShowDate"].HeaderText = "Ngày chiếu";
            dgvTickets.Columns["ShowDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvTickets.Columns["ShowDate"].Width = 100;

            dgvTickets.Columns["ShowTime"].HeaderText = "Giờ chiếu";
            dgvTickets.Columns["ShowTime"].DefaultCellStyle.Format = @"hh\:mm";
            dgvTickets.Columns["ShowTime"].Width = 80;

            dgvTickets.Columns["TotalAmount"].HeaderText = "Tổng tiền";
            dgvTickets.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
            dgvTickets.Columns["TotalAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTickets.Columns["TotalAmount"].Width = 100;

            dgvTickets.Columns["BookingDate"].HeaderText = "Ngày đặt";
            dgvTickets.Columns["BookingDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvTickets.Columns["BookingDate"].Width = 140;

            dgvTickets.Columns["Status"].HeaderText = "Trạng thái";
            dgvTickets.Columns["Status"].Width = 100;

            // Hide columns
            if (dgvTickets.Columns["ShowtimeID"] != null)
                dgvTickets.Columns["ShowtimeID"].Visible = false;

            if (dgvTickets.Columns["Email"] != null)
                dgvTickets.Columns["Email"].Visible = false;

            // Color status
            foreach (DataGridViewRow row in dgvTickets.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "Cancelled")
                {
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.Red;
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvTickets.Font, System.Drawing.FontStyle.Strikeout);
                }
            }
        }

        private void UpdateStatistics(List<TicketDTO> tickets)
        {
            var activeTickets = tickets.Where(t => t.Status == "Confirmed").ToList();

            lblTotal.Text = $"Tổng số vé: {activeTickets.Count}";

            decimal totalRevenue = activeTickets.Sum(t => t.TotalAmount);
            lblTotalRevenue.Text = $"Tổng doanh thu: {totalRevenue:N0} VNĐ";
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadTickets();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today.AddDays(-7);
            dtpToDate.Value = DateTime.Today;
            txtCustomerName.Clear();

            await LoadTickets();
        }

        private async void btnViewDetail_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn vé cần xem chi tiết!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketID"].Value);
                var ticket = await _ticketService.GetTicketByIdAsync(ticketId);

                if (ticket == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin vé!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Show ticket details
                ShowTicketDetails(ticket);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem chi tiết vé:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTicketDetails(TicketDTO ticket)
        {
            string details = "CHI TIẾT VÉ\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"Mã vé: {ticket.TicketID}\n" +
                $"Khách hàng: {ticket.CustomerName}\n" +
                $"Số điện thoại: {ticket.PhoneNumber}\n" +
                $"Email: {ticket.Email}\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"Phim: {ticket.MovieName}\n" +
                $"Phòng: {ticket.RoomName}\n" +
                $"Ngày chiếu: {ticket.ShowDate:dd/MM/yyyy}\n" +
                $"Giờ chiếu: {ticket.ShowTime:hh\\:mm}\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"Tổng tiền: {ticket.TotalAmount:N0} VNĐ\n" +
                $"Ngày đặt: {ticket.BookingDate:dd/MM/yyyy HH:mm}\n" +
                $"Trạng thái: {ticket.Status}\n";

            MessageBox.Show(details, "Chi tiết vé",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn vé cần hủy!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketID"].Value);
                string customerName = dgvTickets.CurrentRow.Cells["CustomerName"].Value.ToString();
                string status = dgvTickets.CurrentRow.Cells["Status"].Value.ToString();

                if (status == "Cancelled")
                {
                    MessageBox.Show("Vé này đã bị hủy trước đó!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Bạn có chắc muốn hủy vé này?\n\n" +
                    $"Mã vé: {ticketId}\n" +
                    $"Khách hàng: {customerName}",
                    "Xác nhận hủy vé",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    bool success = await _ticketService.CancelTicketAsync(ticketId);

                    if (success)
                    {
                        MessageBox.Show("Hủy vé thành công!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await LoadTickets();
                    }
                    else
                    {
                        MessageBox.Show("Không thể hủy vé! Vui lòng thử lại.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hủy vé:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                await LoadTickets();
                return;
            }

            try
            {
                var allTickets = await _ticketService.GetTicketsByDateRangeAsync(
                    dtpFromDate.Value.Date,
                    dtpToDate.Value.Date.AddDays(1).AddSeconds(-1)
                );

                var filtered = allTickets
                    .Where(t => t.CustomerName.ToLower().Contains(txtCustomerName.Text.ToLower()))
                    .OrderByDescending(t => t.BookingDate)
                    .ToList();

                dgvTickets.DataSource = filtered;
                ConfigureDataGridView();
                UpdateStatistics(filtered);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}