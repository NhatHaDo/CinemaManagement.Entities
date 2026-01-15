namespace CinemaManagement.UI
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            quảnLýToolStripMenuItem = new ToolStripMenuItem();
            mnuMovies = new ToolStripMenuItem();
            mnuRooms = new ToolStripMenuItem();
            mnuShowtimes = new ToolStripMenuItem();
            mnuTickets = new ToolStripMenuItem();
            bánVéToolStripMenuItem = new ToolStripMenuItem();
            mnuTicketSale = new ToolStripMenuItem();
            báoCáoToolStripMenuItem1 = new ToolStripMenuItem();
            mnuReports = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblUserInfo = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, quảnLýToolStripMenuItem, bánVéToolStripMenuItem, báoCáoToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(742, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(85, 24);
            hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(160, 26);
            mnuLogout.Text = "Đăng xuất";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(160, 26);
            mnuExit.Text = "Thoát";
            mnuExit.Click += mnuExit_Click;
            // 
            // quảnLýToolStripMenuItem
            // 
            quảnLýToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuMovies, mnuRooms, mnuShowtimes, mnuTickets });
            quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            quảnLýToolStripMenuItem.Size = new Size(73, 24);
            quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // mnuMovies
            // 
            mnuMovies.Name = "mnuMovies";
            mnuMovies.Size = new Size(227, 26);
            mnuMovies.Text = "Quản lý Phim";
            mnuMovies.Click += mnuMovies_Click;
            // 
            // mnuRooms
            // 
            mnuRooms.Name = "mnuRooms";
            mnuRooms.Size = new Size(227, 26);
            mnuRooms.Text = "Quản lý Phòng chiếu";
            mnuRooms.Click += mnuRooms_Click;
            // 
            // mnuShowtimes
            // 
            mnuShowtimes.Name = "mnuShowtimes";
            mnuShowtimes.Size = new Size(227, 26);
            mnuShowtimes.Text = "Quản lý Lịch chiếu";
            mnuShowtimes.Click += mnuShowtimes_Click;
            // 
            // mnuTickets
            // 
            mnuTickets.Name = "mnuTickets";
            mnuTickets.Size = new Size(227, 26);
            mnuTickets.Text = "Quản lý Vé đã bán";
            mnuTickets.Click += mnuTickets_Click;
            // 
            // bánVéToolStripMenuItem
            // 
            bánVéToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuTicketSale });
            bánVéToolStripMenuItem.Name = "bánVéToolStripMenuItem";
            bánVéToolStripMenuItem.Size = new Size(67, 24);
            bánVéToolStripMenuItem.Text = "Bán vé";
            // 
            // mnuTicketSale
            // 
            mnuTicketSale.Name = "mnuTicketSale";
            mnuTicketSale.Size = new Size(136, 26);
            mnuTicketSale.Text = "Bán vé";
            mnuTicketSale.Click += mnuTicketSale_Click;
            // 
            // báoCáoToolStripMenuItem1
            // 
            báoCáoToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mnuReports });
            báoCáoToolStripMenuItem1.Name = "báoCáoToolStripMenuItem1";
            báoCáoToolStripMenuItem1.Size = new Size(77, 24);
            báoCáoToolStripMenuItem1.Text = "Báo cáo";
            // 
            // mnuReports
            // 
            mnuReports.Name = "mnuReports";
            mnuReports.Size = new Size(217, 26);
            mnuReports.Text = "Báo cáo doanh thu";
            mnuReports.Click += mnuReports_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblUserInfo });
            statusStrip1.Location = new Point(0, 335);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(742, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(363, 20);
            lblStatus.Spring = true;
            lblStatus.Text = "toolStripStatusLabel1";
            // 
            // lblUserInfo
            // 
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(363, 20);
            lblUserInfo.Spring = true;
            lblUserInfo.Text = "toolStripStatusLabel2";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 361);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý rạp chiếu phim";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem quảnLýToolStripMenuItem;
        private ToolStripMenuItem mnuMovies;
        private ToolStripMenuItem mnuRooms;
        private ToolStripMenuItem mnuShowtimes;
        private ToolStripMenuItem bánVéToolStripMenuItem;
        private ToolStripMenuItem mnuTicketSale;
        private ToolStripMenuItem báoCáoToolStripMenuItem1;
        private ToolStripMenuItem mnuReports;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblUserInfo;
        private ToolStripMenuItem mnuTickets;
    }
}