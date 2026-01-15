using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmShowtimeManagement : Form
    {
        private readonly IShowtimeService _showtimeService;
        private readonly IMovieService _movieService;
        private readonly IRoomService _roomService;

        public frmShowtimeManagement(
            IShowtimeService showtimeService,
            IMovieService movieService,
            IRoomService roomService)
        {
            InitializeComponent();
            _showtimeService = showtimeService;
            _movieService = movieService;
            _roomService = roomService;
        }

        private async void frmShowtimeManagement_Load(object sender, EventArgs e)
        {
            // Thiết lập DateTimePicker
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today.AddDays(7);

            // Setup DataGridView
            SetupDataGridView();

            // Load ComboBoxes
            await LoadMovies();
            await LoadRooms();

            // Load showtimes
            await LoadShowtimes();
        }

        private void SetupDataGridView()
        {
            dgvShowtimes.AutoGenerateColumns = false;
            dgvShowtimes.Columns.Clear();

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ShowtimeID",
                HeaderText = "ID",
                Name = "ShowtimeID",
                Width = 50,
                Visible = false
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MovieName",
                HeaderText = "Tên phim",
                Name = "MovieName",
                Width = 200
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RoomName",
                HeaderText = "Phòng",
                Name = "RoomName",
                Width = 100
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ShowDate",
                HeaderText = "Ngày chiếu",
                Name = "ShowDate",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ShowTime",
                HeaderText = "Giờ chiếu",
                Name = "ShowTime",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = @"hh\:mm" }
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PriceDisplay",
                HeaderText = "Giá vé",
                Name = "PriceDisplay",
                Width = 100
            });

            dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Trạng thái",
                Name = "Status",
                Width = 100
            });
        }

        private async System.Threading.Tasks.Task LoadMovies()
        {
            try
            {
                cboMovie.Items.Clear();
                cboMovie.Items.Add("(Tất cả phim)");

                var movies = await _movieService.GetActiveMoviesAsync();

                foreach (var movie in movies)
                {
                    cboMovie.Items.Add(movie.MovieName);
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
                cboRoom.Items.Add("(Tất cả phòng)");

                var rooms = await _roomService.GetActiveRoomsAsync();

                foreach (var room in rooms)
                {
                    cboRoom.Items.Add(room.RoomName);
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

        private async System.Threading.Tasks.Task LoadShowtimes()
        {
            try
            {
                var showtimes = await _showtimeService.GetShowtimesByDateRangeAsync(
                    dtpFromDate.Value,
                    dtpToDate.Value
                );

                dgvShowtimes.DataSource = showtimes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lịch chiếu:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa phương thức btnFilter_Click
        private async void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                var showtimes = await _showtimeService.GetShowtimesByDateRangeAsync(
                    dtpFromDate.Value,
                    dtpToDate.Value
                );

                // Lọc theo phim nếu không chọn "Tất cả"
                if (cboMovie.SelectedIndex > 0)
                {
                    string selectedMovie = cboMovie.SelectedItem.ToString();
                    showtimes = showtimes.Where(s => s.MovieName == selectedMovie);
                }

                // Lọc theo phòng nếu không chọn "Tất cả"
                if (cboRoom.SelectedIndex > 0)
                {
                    string selectedRoom = cboRoom.SelectedItem.ToString();
                    showtimes = showtimes.Where(s => s.RoomName == selectedRoom);
                }

                dgvShowtimes.DataSource = showtimes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc lịch chiếu:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today.AddDays(7);

            if (cboMovie.Items.Count > 0)
                cboMovie.SelectedIndex = 0;

            if (cboRoom.Items.Count > 0)
                cboRoom.SelectedIndex = 0;

            await LoadShowtimes();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
            btnFilter_Click(sender, e);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var frmAddEdit = new frmShowtimeAddEdit(
                _showtimeService,
                _movieService,
                _roomService
            );

            if (frmAddEdit.ShowDialog() == DialogResult.OK)
            {
                await LoadShowtimes();
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn lịch chiếu cần sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var showtimeId = Convert.ToInt32(dgvShowtimes.CurrentRow.Cells["ShowtimeID"].Value);

            var frmAddEdit = new frmShowtimeAddEdit(
                _showtimeService,
                _movieService,
                _roomService,
                showtimeId
            );

            if (frmAddEdit.ShowDialog() == DialogResult.OK)
            {
                await LoadShowtimes();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn lịch chiếu cần xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa lịch chiếu này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    var showtimeId = Convert.ToInt32(dgvShowtimes.CurrentRow.Cells["ShowtimeID"].Value);
                    await _showtimeService.DeleteShowtimeAsync(showtimeId);

                    MessageBox.Show("Xóa lịch chiếu thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await LoadShowtimes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa lịch chiếu:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn lịch chiếu để xem chi tiết!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var showtime = (ShowtimeDTO)dgvShowtimes.CurrentRow.DataBoundItem;

            MessageBox.Show(
                $"Phim: {showtime.MovieName}\n" +
                $"Phòng: {showtime.RoomName}\n" +
                $"Ngày chiếu: {showtime.ShowDate:dd/MM/yyyy}\n" +
                $"Giờ chiếu: {showtime.ShowTime:hh\\:mm}\n" +
                $"Giá vé: {showtime.PriceDisplay}\n" +
                $"Trạng thái: {showtime.Status}",
                "Chi tiết lịch chiếu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}