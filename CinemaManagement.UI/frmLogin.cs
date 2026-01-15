using CinemaManagement.BLL.DTOs;
using CinemaManagement.BLL.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmLogin : Form
    {
        private readonly IUserService _userService;

        // Constructor với Dependency Injection
        public frmLogin(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        // Event: Khi form load
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Set focus vào textbox username
            txtUsername.Focus();

            // Clear message
            if (lblMessage != null)
                lblMessage.Text = "";
        }

        // Event: Click nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear message cũ
                if (lblMessage != null)
                    lblMessage.Text = "";

                // Validation: Kiểm tra username
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    if (lblMessage != null)
                    {
                        lblMessage.Text = "⚠ Vui lòng nhập tên đăng nhập";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    txtUsername.Focus();
                    return;
                }

                // Validation: Kiểm tra password
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    if (lblMessage != null)
                    {
                        lblMessage.Text = "⚠ Vui lòng nhập mật khẩu";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    txtPassword.Focus();
                    return;
                }

                // Disable controls khi đang xử lý
                SetControlsEnabled(false);
                btnLogin.Text = "Đang đăng nhập...";

                if (lblMessage != null)
                {
                    lblMessage.Text = "⏳ Đang xử lý...";
                    lblMessage.ForeColor = System.Drawing.Color.Blue;
                }

                // Tạo DTO để login
                var loginDto = new LoginDTO
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };

                // Gọi service login (async)
                var result = await _userService.LoginAsync(loginDto);

                // Xử lý kết quả
                if (result.Success)
                {
                    // Đăng nhập thành công
                    if (lblMessage != null)
                    {
                        lblMessage.Text = "✓ Đăng nhập thành công!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }

                    // Lưu thông tin user vào session
                    UserSession.CurrentUser = result.User;

                    // Đợi 500ms để user thấy thông báo
                    await System.Threading.Tasks.Task.Delay(500);

                    // Mở form Main
                    var frmMain = Program.ServiceProvider.GetRequiredService<frmMain>();
                    this.Hide();
                    frmMain.ShowDialog();

                    // Đóng form login
                    this.Close();
                }
                else
                {
                    //  Đăng nhập thất bại
                    if (lblMessage != null)
                    {
                        lblMessage.Text = "✗ " + result.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    
                    // Clear password
                    txtPassword.Clear();
                    txtPassword.Focus();

                    // Enable lại controls
                    SetControlsEnabled(true);
                    btnLogin.Text = "Đăng nhập";
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi
                if (lblMessage != null)
                {
                    lblMessage.Text = "✗ Lỗi: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }

                MessageBox.Show(
                    $"Lỗi kết nối đến hệ thống:\n\n" +
                    $"Message: {ex.Message}\n\n" +
                    $"StackTrace:\n{ex.StackTrace}\n\n" +
                    $"InnerException: {ex.InnerException?.Message}",
                    "Lỗi chi tiết",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SetControlsEnabled(true);
                btnLogin.Text = "Đăng nhập";
            }
        }

        // Event: Click nút Thoát
        private void btnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có muốn thoát ứng dụng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Event: Nhấn phím trong txtPassword
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu nhấn Enter → Gọi btnLogin_Click
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // Ngăn tiếng beep
                btnLogin_Click(sender, e);
            }
        }

        // Event: Nhấn phím trong txtUsername
        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu nhấn Enter → Focus vào password
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtPassword.Focus();
            }
        }

        // Helper method: Enable/Disable controls
        private void SetControlsEnabled(bool enabled)
        {
            txtUsername.Enabled = enabled;
            txtPassword.Enabled = enabled;
            btnLogin.Enabled = enabled;
            btnCancel.Enabled = enabled;
        }
    }
}