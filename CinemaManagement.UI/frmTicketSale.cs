using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmTicketSale : Form
    {
        private readonly IShowtimeService _showtimeService;
        private readonly IMovieService _movieService;
        private readonly ITicketService _ticketService;

        private ShowtimeDTO _selectedShowtime;
        private List<Button> _seatButtons = new List<Button>();
        private List<int> _selectedSeatIds = new List<int>();

        private const int SEAT_SIZE = 50;
        private const int SEAT_SPACING = 10;
        private const int ROWS = 6;
        private const int COLS = 10;

        public frmTicketSale(
            IShowtimeService showtimeService,
            IMovieService movieService,
            ITicketService ticketService)
        {
            InitializeComponent();
            _showtimeService = showtimeService;
            _movieService = movieService;
            _ticketService = ticketService;
        }

        private async void frmTicketSale_Load(object sender, EventArgs e)
        {
            await LoadMovies();
        }

        private async System.Threading.Tasks.Task LoadMovies()
        {
            try
            {
                cboMovie.Items.Clear();

                var movies = await _movieService.GetActiveMoviesAsync();

                foreach (var movie in movies)
                {
                    cboMovie.Items.Add(new ComboBoxItem
                    {
                        Text = movie.MovieName,
                        Value = movie.MovieID
                    });
                }

                if (cboMovie.Items.Count > 0)
                    cboMovie.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phim:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void cboMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMovie.SelectedIndex < 0)
                return;

            try
            {
                cboShowtime.Items.Clear();

                var movieItem = (ComboBoxItem)cboMovie.SelectedItem;
                var showtimes = await _showtimeService.GetShowtimesByMovieAsync(movieItem.Value);

                var availableShowtimes = showtimes
                    .Where(s => s.ShowDate >= DateTime.Today && s.Status == "Available")
                    .OrderBy(s => s.ShowDate)
                    .ThenBy(s => s.ShowTime);

                foreach (var showtime in availableShowtimes)
                {
                    cboShowtime.Items.Add(new ShowtimeComboBoxItem
                    {
                        Text = $"{showtime.ShowDate:dd/MM/yyyy} - {showtime.ShowTime:hh\\:mm} - {showtime.RoomName} - {showtime.PriceDisplay}",
                        Value = showtime.ShowtimeID,
                        Showtime = showtime
                    });
                }

                if (cboShowtime.Items.Count > 0)
                    cboShowtime.SelectedIndex = 0;
                else
                    MessageBox.Show("Không có suất chiếu nào khả dụng cho phim này!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải suất chiếu:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadSeats_Click(object sender, EventArgs e)
        {
            if (cboShowtime.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn suất chiếu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var showtimeItem = (ShowtimeComboBoxItem)cboShowtime.SelectedItem;
            _selectedShowtime = showtimeItem.Showtime;

            lblShowtimeInfo.Text = $"Phim: {_selectedShowtime.MovieName} | " +
                                    $"Phòng: {_selectedShowtime.RoomName} | " +
                                    $"Ngày: {_selectedShowtime.ShowDate:dd/MM/yyyy} | " +
                                    $"Giờ: {_selectedShowtime.ShowTime:hh\\:mm}";

            CreateSeatLayout();
        }

        private void CreateSeatLayout()
        {
            pnlSeats.Controls.Clear();
            _seatButtons.Clear();
            _selectedSeatIds.Clear();

            Label lblScreen = new Label
            {
                Text = "MÀN HÌNH",
                Location = new Point(180, 10),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.DarkGray,
                Size = new Size(280, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlSeats.Controls.Add(lblScreen);

            int startY = 60;
            int seatNumber = 1;

            for (int row = 0; row < ROWS; row++)
            {
                char rowName = (char)('A' + row);

                Label lblRow = new Label
                {
                    Text = rowName.ToString(),
                    Location = new Point(10, startY + row * (SEAT_SIZE + SEAT_SPACING) + 15),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    AutoSize = true,
                    ForeColor = Color.Black
                };
                pnlSeats.Controls.Add(lblRow);

                for (int col = 0; col < COLS; col++)
                {
                    Color seatColor;
                    string seatType;

                    if (row < 4)
                    {
                        seatColor = Color.LightBlue;
                        seatType = "Standard";
                    }
                    else
                    {
                        seatColor = Color.LightCoral;
                        seatType = "VIP";
                    }

                    Button btnSeat = new Button
                    {
                        Name = $"btnSeat_{seatNumber}",
                        Text = $"{rowName}{col + 1}",
                        Location = new Point(
                            50 + col * (SEAT_SIZE + SEAT_SPACING),
                            startY + row * (SEAT_SIZE + SEAT_SPACING)
                        ),
                        Size = new Size(SEAT_SIZE, SEAT_SIZE),
                        Tag = new SeatInfo
                        {
                            SeatID = seatNumber,
                            SeatType = seatType,
                            SeatNumber = $"{rowName}{col + 1}",
                            IsAvailable = true
                        },
                        BackColor = seatColor,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        ForeColor = Color.Black
                    };

                    btnSeat.FlatAppearance.BorderColor = Color.DarkGray;
                    btnSeat.FlatAppearance.BorderSize = 2;
                    btnSeat.Click += BtnSeat_Click;

                    _seatButtons.Add(btnSeat);
                    pnlSeats.Controls.Add(btnSeat);

                    seatNumber++;
                }
            }

            LoadSoldSeats();
            UpdateSelectedSeatsLabel();
            UpdateTotalAmount();
        }

        private async void LoadSoldSeats()
        {
            try
            {
                if (_selectedShowtime == null)
                    return;

                var bookedSeatIds = await _ticketService.GetBookedSeatIdsByShowtimeAsync(_selectedShowtime.ShowtimeID);

                foreach (var seatId in bookedSeatIds)
                {
                    var button = _seatButtons.FirstOrDefault(b =>
                    {
                        if (b.Tag is SeatInfo info)
                            return info.SeatID == seatId;
                        return false;
                    });

                    if (button != null && button.Tag is SeatInfo info)
                    {
                        button.BackColor = Color.Red;
                        button.Enabled = false;
                        info.IsAvailable = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải trạng thái ghế:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn))
                return;

            if (!(btn.Tag is SeatInfo seatInfo))
                return;

            if (btn.BackColor == Color.Red)
            {
                MessageBox.Show("Ghế này đã được đặt!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedSeatIds.Contains(seatInfo.SeatID))
            {
                _selectedSeatIds.Remove(seatInfo.SeatID);
                btn.BackColor = seatInfo.SeatType == "VIP" ? Color.LightCoral : Color.LightBlue;
            }
            else
            {
                _selectedSeatIds.Add(seatInfo.SeatID);
                btn.BackColor = Color.Yellow;
            }

            UpdateSelectedSeatsLabel();
            UpdateTotalAmount();
        }

        private void UpdateSelectedSeatsLabel()
        {
            if (_selectedSeatIds.Count == 0)
            {
                lblSelectedSeats.Text = "Ghế đã chọn:\n(chưa chọn)";
                btnCheckout.Enabled = false;
            }
            else
            {
                var seatNames = new List<string>();
                foreach (var seatId in _selectedSeatIds)
                {
                    var btn = _seatButtons.FirstOrDefault(b =>
                    {
                        if (b.Tag is SeatInfo info)
                            return info.SeatID == seatId;
                        return false;
                    });

                    if (btn != null && btn.Tag is SeatInfo info)
                    {
                        seatNames.Add(info.SeatNumber);
                    }
                }

                lblSelectedSeats.Text = $"Ghế đã chọn:\n{string.Join(", ", seatNames)}\nSố lượng: {_selectedSeatIds.Count} ghế";
                btnCheckout.Enabled = true;
            }
        }

        private void UpdateTotalAmount()
        {
            if (_selectedShowtime == null || _selectedSeatIds.Count == 0)
            {
                lblTotalAmount.Text = "Tổng tiền: 0 VNĐ";
                return;
            }

            decimal total = 0;

            foreach (var seatId in _selectedSeatIds)
            {
                var button = _seatButtons.FirstOrDefault(b =>
                {
                    if (b.Tag is SeatInfo info)
                        return info.SeatID == seatId;
                    return false;
                });

                if (button != null && button.Tag is SeatInfo info)
                {
                    decimal seatPrice = _selectedShowtime.Price;

                    if (info.SeatType == "VIP")
                        seatPrice = _selectedShowtime.Price * 1.5m;
                    else if (info.SeatType == "Sweetbox")
                        seatPrice = _selectedShowtime.Price * 2m;

                    total += seatPrice;
                }
            }

            lblTotalAmount.Text = $"Tổng tiền: {total:N0} VNĐ";
        }

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            // Lấy danh sách tên ghế
            var seatNames = new List<string>();
            decimal totalAmount = 0;

            foreach (var seatId in _selectedSeatIds)
            {
                var btn = _seatButtons.FirstOrDefault(b =>
                {
                    if (b.Tag is SeatInfo info)
                        return info.SeatID == seatId;
                    return false;
                });

                if (btn != null && btn.Tag is SeatInfo info)
                {
                    seatNames.Add(info.SeatNumber);

                    decimal seatPrice = _selectedShowtime.Price;
                    if (info.SeatType == "VIP")
                        seatPrice = _selectedShowtime.Price * 1.5m;
                    else if (info.SeatType == "Sweetbox")
                        seatPrice = _selectedShowtime.Price * 2m;

                    totalAmount += seatPrice;
                }
            }

            string seatList = string.Join(", ", seatNames);

            var result = MessageBox.Show(
                $"Xác nhận thanh toán?\n\n" +
                $"Khách hàng: {txtCustomerName.Text}\n" +
                $"Số ghế: {_selectedSeatIds.Count}\n" +
                $"Ghế: {seatList}\n" +
                $"Tổng tiền: {totalAmount:N0} VNĐ",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    btnCheckout.Enabled = false;
                    btnCheckout.Text = "Đang xử lý...";

                    var ticketDto = new TicketDTO
                    {
                        ShowtimeID = _selectedShowtime.ShowtimeID,
                        CustomerName = txtCustomerName.Text.Trim(),
                        PhoneNumber = txtPhoneNumber.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        TotalAmount = totalAmount,
                        BookingDate = DateTime.Now,
                        Status = "Confirmed"
                    };

                    await _ticketService.CreateTicketAsync(ticketDto, _selectedSeatIds);

                    MessageBox.Show(
                        "Thanh toán thành công!\n\n" +
                        "Phim: " + _selectedShowtime.MovieName + "\n" +
                        "Phòng: " + _selectedShowtime.RoomName + "\n" +
                        "Ngày: " + _selectedShowtime.ShowDate.ToString("dd/MM/yyyy") + "\n" +
                        "Giờ: " + _selectedShowtime.ShowTime.ToString(@"hh\:mm") + "\n" +
                        "Ghế: " + seatList + "\n" +
                        "Tổng tiền: " + totalAmount.ToString("N0") + " VNĐ\n\n" +
                        "Khách hàng: " + txtCustomerName.Text,
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Lỗi khi thanh toán:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    btnCheckout.Enabled = true;
                    btnCheckout.Text = "💳 Thanh toán";
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            if (_selectedSeatIds.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ResetForm()
        {
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();
            _selectedSeatIds.Clear();

            if (_selectedShowtime != null)
            {
                CreateSeatLayout();
            }

            btnCheckout.Enabled = false;
            btnCheckout.Text = "💳 Thanh toán";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Helper classes
        private class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private class ShowtimeComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public ShowtimeDTO Showtime { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private class SeatInfo
        {
            public int SeatID { get; set; }
            public string SeatType { get; set; }
            public string SeatNumber { get; set; }
            public bool IsAvailable { get; set; }
        }
    }
}