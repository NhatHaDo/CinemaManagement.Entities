using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        public frmMain(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị thông tin user
            if (UserSession.IsLoggedIn)
            {
                this.Text = $"Hệ thống quản lý rạp chiếu phim - {UserSession.CurrentUser.FullName}";
                lblUserInfo.Text = $"Người dùng: {UserSession.CurrentUser.FullName} | Quyền: {UserSession.CurrentUser.RoleName}";
                lblStatus.Text = $"Đăng nhập lúc: {DateTime.Now:dd/MM/yyyy HH:mm}";
            }
            else
            {
                MessageBox.Show("Vui lòng đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }

        private void frmMain_Load_1(object sender, EventArgs e)
        {

        }

        private void quảnLýToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                UserSession.Logout();
                this.Close();

                // Mở lại form login
                var frmLogin = _serviceProvider.GetRequiredService<frmLogin>();
                frmLogin.ShowDialog();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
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

        private void mnuMovies_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmMovieManagement>();
        }

        private void mnuRooms_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmShowtimeManagement>();
        }

        private void mnuShowtimes_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmShowtimeManagement>();
        }

        private void mnuTicketSale_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmTicketSale>();
        }

        private void mnuReports_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmReportRevenue>();
        }

        private void mnuTickets_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmTicketManagement>();
        }
        private void OpenChildForm<T>() where T : Form
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is T)
                {
                    frm.Activate();
                    return;
                }
            }

            var form = _serviceProvider.GetRequiredService<T>();
            form.MdiParent = this;
            form.Show();

        }
    }
}