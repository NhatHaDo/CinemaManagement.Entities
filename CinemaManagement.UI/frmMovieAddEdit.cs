using CinemaManagement.BLL.Services;
using CinemaManagement.BLL.DTOs;
using System;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmMovieAddEdit : Form
    {
        private readonly IMovieService _movieService;
        private int? _movieId;
        private bool _isEditMode;

        // Constructor cho ADD
        public frmMovieAddEdit(IMovieService movieService)
        {
            InitializeComponent();
            _movieService = movieService;
            _isEditMode = false;
        }

        // Constructor cho EDIT
        public frmMovieAddEdit(IMovieService movieService, int movieId) : this(movieService)
        {
            _movieId = movieId;
            _isEditMode = true;
        }

        private async void frmMovieAddEdit_Load(object sender, EventArgs e)
        {
            if (_isEditMode && _movieId.HasValue)
            {
                // Chế độ EDIT - Load dữ liệu phim
                lblTitle.Text = "SỬA THÔNG TIN PHIM";
                await LoadMovieData(_movieId.Value);
            }
            else
            {
                // Chế độ ADD
                lblTitle.Text = "THÊM PHIM MỚI";
                dtpReleaseDate.Value = DateTime.Now;
            }
        }

        private async System.Threading.Tasks.Task LoadMovieData(int movieId)
        {
            try
            {
                var movie = await _movieService.GetMovieByIdAsync(movieId);

                if (movie == null)
                {
                    MessageBox.Show("Không tìm thấy phim!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Fill dữ liệu vào form
                txtMovieName.Text = movie.MovieName;
                txtGenre.Text = movie.Genre;
                txtDirector.Text = movie.Director;
                nudDuration.Value = movie.Duration;
                dtpReleaseDate.Value = movie.ReleaseDate ?? DateTime.Now;
                rtbDescription.Text = movie.Description;
                chkIsActive.Checked = movie.IsActive;

                if (!string.IsNullOrEmpty(movie.Email))
                    txtEmail.Text = movie.Email;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu phim:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (!ValidateInput())
                return;

            try
            {
                // Disable controls
                SetControlsEnabled(false);
                btnSave.Text = "Đang lưu...";

                // Tạo DTO
                var movieDto = new MovieDTO
                {
                    MovieName = txtMovieName.Text.Trim(),
                    Genre = txtGenre.Text.Trim(),
                    Director = txtDirector.Text.Trim(),
                    Duration = (int)nudDuration.Value,
                    ReleaseDate = dtpReleaseDate.Value,
                    Description = rtbDescription.Text.Trim(),
                    IsActive = chkIsActive.Checked,
                    Email = txtEmail.Text.Trim()
                };

                if (_isEditMode && _movieId.HasValue)
                {
                    // UPDATE
                    movieDto.MovieID = _movieId.Value;
                    await _movieService.UpdateMovieAsync(movieDto);

                    MessageBox.Show("Cập nhật phim thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // INSERT
                    await _movieService.AddMovieAsync(movieDto);

                    MessageBox.Show("Thêm phim mới thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu phim:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                SetControlsEnabled(true);
                btnSave.Text = "💾 Lưu";
            }
        }

        private bool ValidateInput()
        {
            // Tên phim
            if (string.IsNullOrWhiteSpace(txtMovieName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phim!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMovieName.Focus();
                return false;
            }

            // Thể loại
            if (string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Vui lòng nhập thể loại!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGenre.Focus();
                return false;
            }

            // Đạo diễn
            if (string.IsNullOrWhiteSpace(txtDirector.Text))
            {
                MessageBox.Show("Vui lòng nhập đạo diễn!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDirector.Focus();
                return false;
            }

            // Thời lượng
            if (nudDuration.Value < 1)
            {
                MessageBox.Show("Thời lượng phim phải lớn hơn 0!",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudDuration.Focus();
                return false;
            }

            // Email (nếu có)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Email không hợp lệ!",
                        "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtMovieName.Enabled = enabled;
            txtGenre.Enabled = enabled;
            txtDirector.Enabled = enabled;
            nudDuration.Enabled = enabled;
            dtpReleaseDate.Enabled = enabled;
            txtEmail.Enabled = enabled;
            rtbDescription.Enabled = enabled;
            chkIsActive.Enabled = enabled;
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

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }
    }
}