using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmShowtimeAddEdit : Form
    {
        private readonly IShowtimeService _showtimeService;
        private readonly IMovieService _movieService;
        private readonly IRoomService _roomService;
        private int? _showtimeId;
        private bool _isEditMode;

        // Constructor cho ADD
        public frmShowtimeAddEdit(
            IShowtimeService showtimeService,
            IMovieService movieService,
            IRoomService roomService)
        {
            InitializeComponent();
            _showtimeService = showtimeService;
            _movieService = movieService;
            _roomService = roomService;
            _isEditMode = false;
        }

        // Constructor cho EDIT
        public frmShowtimeAddEdit(
            IShowtimeService showtimeService,
            IMovieService movieService,
            IRoomService roomService,
            int showtimeId) : this(showtimeService, movieService, roomService)
        {
            _showtimeId = showtimeId;
            _isEditMode = true;
        }

        private async void frmShowtimeAddEdit_Load(object sender, EventArgs e)
        {
            // Load data cho ComboBoxes
            await LoadMovies();
            await LoadRooms();
            LoadStatuses();

            if (_isEditMode && _showtimeId.HasValue)
            {
                // Chế độ EDIT - Load dữ liệu lịch chiếu
                lblTitle.Text = "SỬA THÔNG TIN LỊCH CHIẾU";
                await LoadShowtimeData(_showtimeId.Value);
            }
            else
            {
                // Chế độ ADD
                lblTitle.Text = "THÊM LỊCH CHIẾU MỚI";
                dtpShowDate.Value = DateTime.Today;
                dtpShowTime.Value = DateTime.Today.AddHours(10); // Mặc định 10:00
                cboStatus.SelectedIndex = 0; // "Available"
            }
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

        private async System.Threading.Tasks.Task LoadRooms()
        {
            try
            {
                cboRoom.Items.Clear();

                var rooms = await _roomService.GetActiveRoomsAsync();

                foreach (var room in rooms)
                {
                    cboRoom.Items.Add(new ComboBoxItem
                    {
                        Text = room.RoomName,
                        Value = room.RoomID
                    });
                }

                if (cboRoom.Items.Count > 0)
                    cboRoom.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phòng:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatuses()
        {
            cboStatus.Items.Clear();
            cboStatus.Items.Add("Available");
            cboStatus.Items.Add("Full");
            cboStatus.Items.Add("Cancelled");
            cboStatus.SelectedIndex = 0;
        }

        private async System.Threading.Tasks.Task LoadShowtimeData(int showtimeId)
        {
            try
            {
                var showtime = await _showtimeService.GetShowtimeByIdAsync(showtimeId);

                if (showtime == null)
                {
                    MessageBox.Show("Không tìm thấy lịch chiếu!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Chọn phim
                for (int i = 0; i < cboMovie.Items.Count; i++)
                {
                    var item = (ComboBoxItem)cboMovie.Items[i];
                    if (item.Value == showtime.MovieID)
                    {
                        cboMovie.SelectedIndex = i;
                        break;
                    }
                }

                // Chọn phòng
                for (int i = 0; i < cboRoom.Items.Count; i++)
                {
                    var item = (ComboBoxItem)cboRoom.Items[i];
                    if (item.Value == showtime.RoomID)
                    {
                        cboRoom.SelectedIndex = i;
                        break;
                    }
                }

                dtpShowDate.Value = showtime.ShowDate;
                dtpShowTime.Value = DateTime.Today.Add(showtime.ShowTime);
                nudPrice.Value = showtime.Price;

                // Chọn status
                for (int i = 0; i < cboStatus.Items.Count; i++)
                {
                    if (cboStatus.Items[i].ToString() == showtime.Status)
                    {
                        cboStatus.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu lịch chiếu:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                SetControlsEnabled(false);
                btnSave.Text = "Đang lưu...";

                var movieItem = (ComboBoxItem)cboMovie.SelectedItem;
                var roomItem = (ComboBoxItem)cboRoom.SelectedItem;

                var showtimeDto = new ShowtimeDTO
                {
                    MovieID = movieItem.Value,
                    RoomID = roomItem.Value,
                    ShowDate = dtpShowDate.Value.Date,
                    ShowTime = dtpShowTime.Value.TimeOfDay,
                    Price = nudPrice.Value,
                    Status = cboStatus.SelectedItem.ToString()
                };

                if (_isEditMode && _showtimeId.HasValue)
                {
                    // UPDATE
                    showtimeDto.ShowtimeID = _showtimeId.Value;
                    await _showtimeService.UpdateShowtimeAsync(showtimeDto);

                    MessageBox.Show("Cập nhật lịch chiếu thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // INSERT
                    await _showtimeService.AddShowtimeAsync(showtimeDto);

                    MessageBox.Show("Thêm lịch chiếu mới thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu lịch chiếu:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                SetControlsEnabled(true);
                btnSave.Text = "💾 Lưu";
            }
        }

        private bool ValidateInput()
        {
            if (cboMovie.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn phim!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMovie.Focus();
                return false;
            }

            if (cboRoom.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboRoom.Focus();
                return false;
            }

            if (dtpShowDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Ngày chiếu không thể là ngày quá khứ!",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpShowDate.Focus();
                return false;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Giá vé phải lớn hơn 0!",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return false;
            }

            return true;
        }

        private void SetControlsEnabled(bool enabled)
        {
            cboMovie.Enabled = enabled;
            cboRoom.Enabled = enabled;
            dtpShowDate.Enabled = enabled;
            dtpShowTime.Enabled = enabled;
            nudPrice.Enabled = enabled;
            cboStatus.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnCancel.Enabled = enabled;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc muốn hủy? Mọi thay đổi sẽ không được lưu!",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        // Helper class cho ComboBox
        private class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}