using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmMovieManagement : Form
    {
        private readonly IMovieService _movieService;
        private bool _isLoading = false;
        public frmMovieManagement(IMovieService movieService)
        {
            InitializeComponent();
            _movieService = movieService;
        }

        private async void frmMovieManagement_Load(object sender, EventArgs e)
        {
            try
            {
                SetupDataGridView(); // Thiết lập UI (không đụng DB)

                // Phải đợi (await) xong Genres rồi mới LoadMovies
                await LoadGenres();
                await LoadMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message);
            }
        }

        private void SetupDataGridView()
        {
            dgvMovies.AutoGenerateColumns = false;
            dgvMovies.Columns.Clear();

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MovieID",
                HeaderText = "ID",
                Name = "MovieID",
                Width = 50,
                Visible = false
            });

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MovieName",
                HeaderText = "Tên phim",
                Name = "MovieName",
                Width = 200
            });

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Genre",
                HeaderText = "Thể loại",
                Name = "Genre",
                Width = 120
            });

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Director",
                HeaderText = "Đạo diễn",
                Name = "Director",
                Width = 150
            });

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DurationDisplay",
                HeaderText = "Thời lượng",
                Name = "DurationDisplay",
                Width = 100
            });

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReleaseDate",
                HeaderText = "Ngày phát hành",
                Name = "ReleaseDate",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvMovies.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsActive",
                HeaderText = "Đang chiếu",
                Name = "IsActive",
                Width = 100
            });
        }

        private async System.Threading.Tasks.Task LoadGenres()
        {
            try
            {
                // Clear items cũ
                cboGenre.Items.Clear();

                // Thêm option "Tất cả"
                cboGenre.Items.Add("(Tất cả thể loại)");

                // Lấy danh sách thể loại từ service
                var genres = await _movieService.GetAllGenresAsync();

                foreach (var genre in genres)
                {
                    cboGenre.Items.Add(genre);
                }

                // Chọn item đầu tiên
                if (cboGenre.Items.Count > 0)
                    cboGenre.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thể loại:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async System.Threading.Tasks.Task LoadMovies()
        {
            if (_isLoading) return; // Nếu đang bận thì không làm gì cả
            _isLoading = true;      // Khóa chốt
            try
            {
                var movies = await _movieService.GetActiveMoviesAsync();
                dgvMovies.DataSource = movies.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải phim: {ex.Message}");
            }
            finally { _isLoading = false; } // Mở chốt sau khi xong
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (_isLoading) return;

            try
            {
                _isLoading = true;
                btnSearch.Enabled = false; // Khóa nút tìm kiếm

                string searchText = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                {
                    _isLoading = false; // Nhả cờ tạm để LoadMovies chạy được
                    await LoadMovies();
                    return;
                }

                var movies = await _movieService.SearchMoviesAsync(searchText);
                dgvMovies.DataSource = movies.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}");
            }
            finally
            {
                _isLoading = false;
                btnSearch.Enabled = true; // Mở lại nút
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear search
                txtSearch.Clear();

                // Reset ComboBox
                if (cboGenre != null && cboGenre.Items.Count > 0)
                {
                    cboGenre.SelectedIndex = 0;
                }

                // Reload genres (để cập nhật thể loại mới)
                await LoadGenres();

                // Reload movies
                await LoadMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi làm mới:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var frmAddEdit = new frmMovieAddEdit(_movieService);

            if (frmAddEdit.ShowDialog() == DialogResult.OK)
            {
                await LoadMovies();
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phim cần sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var movieId = Convert.ToInt32(dgvMovies.CurrentRow.Cells["MovieID"].Value);
            var frmAddEdit = new frmMovieAddEdit(_movieService, movieId);

            if (frmAddEdit.ShowDialog() == DialogResult.OK)
            {
                await LoadMovies();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phim cần xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa phim này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    var movieId = Convert.ToInt32(dgvMovies.CurrentRow.Cells["MovieID"].Value);
                    await _movieService.DeleteMovieAsync(movieId);

                    MessageBox.Show("Xóa phim thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await LoadMovies();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phim:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phim để xem chi tiết!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var movie = (MovieDTO)dgvMovies.CurrentRow.DataBoundItem;

            MessageBox.Show(
                $"Tên phim: {movie.MovieName}\n" +
                $"Thể loại: {movie.Genre}\n" +
                $"Đạo diễn: {movie.Director}\n" +
                $"Thời lượng: {movie.DurationDisplay}\n" +
                $"Mô tả: {movie.Description}\n" +
                $"Ngày phát hành: {movie.ReleaseDate:dd/MM/yyyy}\n" +
                $"Trạng thái: {(movie.IsActive ? "Đang chiếu" : "Ngừng chiếu")}",
                "Chi tiết phim",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnSearch_Click(sender, e);
            }
        }

        private async void cboGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboGenre.SelectedIndex <= 0) // "(Tất cả thể loại)" hoặc không chọn gì
                {
                    await LoadMovies();
                    return;
                }

                string selectedGenre = cboGenre.SelectedItem.ToString();
                var movies = await _movieService.GetMoviesByGenreAsync(selectedGenre);
                dgvMovies.DataSource = movies.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc theo thể loại:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}