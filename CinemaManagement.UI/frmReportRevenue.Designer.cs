namespace CinemaManagement.UI
{
    partial class frmReportRevenue
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabDashboard = new TabPage();
            dgvDashboardRevenue = new DataGridView();
            pnlRevenueMonth = new Panel();
            lblRevenueMonth = new Label();
            lblRevenueMonthTitle = new Label();
            pnlTicketsMonth = new Panel();
            lblTicketsMonth = new Label();
            lblTicketsMonthTitle = new Label();
            pnlRevenueToday = new Panel();
            lblRevenueToday = new Label();
            lblRevenueTodayTitle = new Label();
            pnlTicketsToday = new Panel();
            lblTicketsToday = new Label();
            lblTicketsTodayTitle = new Label();
            pnlTotalShowtimes = new Panel();
            lblTotalShowtimes = new Label();
            lblTotalShowtimesTitle = new Label();
            pnlTotalMovies = new Panel();
            lblTotalMovies = new Label();
            lblTotalMoviesTitle = new Label();
            tabRevenue = new TabPage();
            lblRevenueSummary = new Label();
            dgvRevenue = new DataGridView();
            grpDateRange = new GroupBox();
            btnLoadRevenue = new Button();
            dtpRevenueTo = new DateTimePicker();
            label2 = new Label();
            dtpRevenueFrom = new DateTimePicker();
            label1 = new Label();
            tabTopMovies = new TabPage();
            dgvTopMovies = new DataGridView();
            grpTopMovies = new GroupBox();
            btnLoadTopMovies = new Button();
            cboTimeRange = new ComboBox();
            label4 = new Label();
            cboTopCount = new ComboBox();
            label3 = new Label();
            tabControl.SuspendLayout();
            tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDashboardRevenue).BeginInit();
            pnlRevenueMonth.SuspendLayout();
            pnlTicketsMonth.SuspendLayout();
            pnlRevenueToday.SuspendLayout();
            pnlTicketsToday.SuspendLayout();
            pnlTotalShowtimes.SuspendLayout();
            pnlTotalMovies.SuspendLayout();
            tabRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            grpDateRange.SuspendLayout();
            tabTopMovies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopMovies).BeginInit();
            grpTopMovies.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabDashboard);
            tabControl.Controls.Add(tabRevenue);
            tabControl.Controls.Add(tabTopMovies);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1330, 808);
            tabControl.TabIndex = 0;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(dgvDashboardRevenue);
            tabDashboard.Controls.Add(pnlRevenueMonth);
            tabDashboard.Controls.Add(pnlTicketsMonth);
            tabDashboard.Controls.Add(pnlRevenueToday);
            tabDashboard.Controls.Add(pnlTicketsToday);
            tabDashboard.Controls.Add(pnlTotalShowtimes);
            tabDashboard.Controls.Add(pnlTotalMovies);
            tabDashboard.Location = new Point(4, 32);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Padding = new Padding(3);
            tabDashboard.Size = new Size(1322, 772);
            tabDashboard.TabIndex = 0;
            tabDashboard.Text = "Dashboard";
            tabDashboard.UseVisualStyleBackColor = true;
            // 
            // dgvDashboardRevenue
            // 
            dgvDashboardRevenue.AllowUserToAddRows = false;
            dgvDashboardRevenue.AllowUserToDeleteRows = false;
            dgvDashboardRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDashboardRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDashboardRevenue.Location = new Point(20, 300);
            dgvDashboardRevenue.Name = "dgvDashboardRevenue";
            dgvDashboardRevenue.ReadOnly = true;
            dgvDashboardRevenue.RowHeadersVisible = false;
            dgvDashboardRevenue.RowHeadersWidth = 51;
            dgvDashboardRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDashboardRevenue.Size = new Size(1090, 370);
            dgvDashboardRevenue.TabIndex = 6;
            // 
            // pnlRevenueMonth
            // 
            pnlRevenueMonth.BackColor = Color.Crimson;
            pnlRevenueMonth.BorderStyle = BorderStyle.FixedSingle;
            pnlRevenueMonth.Controls.Add(lblRevenueMonth);
            pnlRevenueMonth.Controls.Add(lblRevenueMonthTitle);
            pnlRevenueMonth.Location = new Point(760, 160);
            pnlRevenueMonth.Name = "pnlRevenueMonth";
            pnlRevenueMonth.Size = new Size(350, 120);
            pnlRevenueMonth.TabIndex = 5;
            // 
            // lblRevenueMonth
            // 
            lblRevenueMonth.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueMonth.ForeColor = Color.White;
            lblRevenueMonth.Location = new Point(20, 60);
            lblRevenueMonth.Name = "lblRevenueMonth";
            lblRevenueMonth.Size = new Size(310, 40);
            lblRevenueMonth.TabIndex = 1;
            lblRevenueMonth.Text = "0 VNĐ";
            // 
            // lblRevenueMonthTitle
            // 
            lblRevenueMonthTitle.AutoSize = true;
            lblRevenueMonthTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueMonthTitle.ForeColor = Color.White;
            lblRevenueMonthTitle.Location = new Point(20, 20);
            lblRevenueMonthTitle.Name = "lblRevenueMonthTitle";
            lblRevenueMonthTitle.Size = new Size(257, 28);
            lblRevenueMonthTitle.TabIndex = 0;
            lblRevenueMonthTitle.Text = "DOANH THU THÁNG NÀY";
            // 
            // pnlTicketsMonth
            // 
            pnlTicketsMonth.BackColor = Color.Teal;
            pnlTicketsMonth.BorderStyle = BorderStyle.FixedSingle;
            pnlTicketsMonth.Controls.Add(lblTicketsMonth);
            pnlTicketsMonth.Controls.Add(lblTicketsMonthTitle);
            pnlTicketsMonth.Location = new Point(390, 160);
            pnlTicketsMonth.Name = "pnlTicketsMonth";
            pnlTicketsMonth.Size = new Size(350, 120);
            pnlTicketsMonth.TabIndex = 4;
            // 
            // lblTicketsMonth
            // 
            lblTicketsMonth.AutoSize = true;
            lblTicketsMonth.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketsMonth.ForeColor = Color.White;
            lblTicketsMonth.Location = new Point(20, 60);
            lblTicketsMonth.Name = "lblTicketsMonth";
            lblTicketsMonth.Size = new Size(54, 62);
            lblTicketsMonth.TabIndex = 1;
            lblTicketsMonth.Text = "0";
            // 
            // lblTicketsMonthTitle
            // 
            lblTicketsMonthTitle.AutoSize = true;
            lblTicketsMonthTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketsMonthTitle.ForeColor = Color.White;
            lblTicketsMonthTitle.Location = new Point(20, 20);
            lblTicketsMonthTitle.Name = "lblTicketsMonthTitle";
            lblTicketsMonthTitle.Size = new Size(208, 28);
            lblTicketsMonthTitle.TabIndex = 0;
            lblTicketsMonthTitle.Text = "VÉ BÁN THÁNG NÀY";
            // 
            // pnlRevenueToday
            // 
            pnlRevenueToday.BackColor = Color.Purple;
            pnlRevenueToday.BorderStyle = BorderStyle.FixedSingle;
            pnlRevenueToday.Controls.Add(lblRevenueToday);
            pnlRevenueToday.Controls.Add(lblRevenueTodayTitle);
            pnlRevenueToday.Location = new Point(20, 160);
            pnlRevenueToday.Name = "pnlRevenueToday";
            pnlRevenueToday.Size = new Size(350, 120);
            pnlRevenueToday.TabIndex = 3;
            // 
            // lblRevenueToday
            // 
            lblRevenueToday.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueToday.ForeColor = Color.White;
            lblRevenueToday.Location = new Point(20, 60);
            lblRevenueToday.Name = "lblRevenueToday";
            lblRevenueToday.Size = new Size(310, 40);
            lblRevenueToday.TabIndex = 1;
            lblRevenueToday.Text = "0 VNĐ";
            // 
            // lblRevenueTodayTitle
            // 
            lblRevenueTodayTitle.AutoSize = true;
            lblRevenueTodayTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueTodayTitle.ForeColor = Color.White;
            lblRevenueTodayTitle.Location = new Point(20, 20);
            lblRevenueTodayTitle.Name = "lblRevenueTodayTitle";
            lblRevenueTodayTitle.Size = new Size(235, 28);
            lblRevenueTodayTitle.TabIndex = 0;
            lblRevenueTodayTitle.Text = "DOANH THU HÔM NAY";
            // 
            // pnlTicketsToday
            // 
            pnlTicketsToday.BackColor = Color.Orange;
            pnlTicketsToday.BorderStyle = BorderStyle.FixedSingle;
            pnlTicketsToday.Controls.Add(lblTicketsToday);
            pnlTicketsToday.Controls.Add(lblTicketsTodayTitle);
            pnlTicketsToday.Location = new Point(760, 20);
            pnlTicketsToday.Name = "pnlTicketsToday";
            pnlTicketsToday.Size = new Size(350, 120);
            pnlTicketsToday.TabIndex = 2;
            // 
            // lblTicketsToday
            // 
            lblTicketsToday.AutoSize = true;
            lblTicketsToday.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketsToday.ForeColor = Color.White;
            lblTicketsToday.Location = new Point(20, 60);
            lblTicketsToday.Name = "lblTicketsToday";
            lblTicketsToday.Size = new Size(54, 62);
            lblTicketsToday.TabIndex = 1;
            lblTicketsToday.Text = "0";
            // 
            // lblTicketsTodayTitle
            // 
            lblTicketsTodayTitle.AutoSize = true;
            lblTicketsTodayTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketsTodayTitle.ForeColor = Color.White;
            lblTicketsTodayTitle.Location = new Point(20, 20);
            lblTicketsTodayTitle.Name = "lblTicketsTodayTitle";
            lblTicketsTodayTitle.Size = new Size(186, 28);
            lblTicketsTodayTitle.TabIndex = 0;
            lblTicketsTodayTitle.Text = "VÉ BÁN HÔM NAY";
            // 
            // pnlTotalShowtimes
            // 
            pnlTotalShowtimes.BackColor = Color.Green;
            pnlTotalShowtimes.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalShowtimes.Controls.Add(lblTotalShowtimes);
            pnlTotalShowtimes.Controls.Add(lblTotalShowtimesTitle);
            pnlTotalShowtimes.Location = new Point(390, 20);
            pnlTotalShowtimes.Name = "pnlTotalShowtimes";
            pnlTotalShowtimes.Size = new Size(350, 120);
            pnlTotalShowtimes.TabIndex = 1;
            // 
            // lblTotalShowtimes
            // 
            lblTotalShowtimes.AutoSize = true;
            lblTotalShowtimes.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalShowtimes.ForeColor = Color.White;
            lblTotalShowtimes.Location = new Point(20, 60);
            lblTotalShowtimes.Name = "lblTotalShowtimes";
            lblTotalShowtimes.Size = new Size(54, 62);
            lblTotalShowtimes.TabIndex = 1;
            lblTotalShowtimes.Text = "0";
            // 
            // lblTotalShowtimesTitle
            // 
            lblTotalShowtimesTitle.AutoSize = true;
            lblTotalShowtimesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalShowtimesTitle.ForeColor = Color.White;
            lblTotalShowtimesTitle.Location = new Point(20, 20);
            lblTotalShowtimesTitle.Name = "lblTotalShowtimesTitle";
            lblTotalShowtimesTitle.Size = new Size(228, 28);
            lblTotalShowtimesTitle.TabIndex = 0;
            lblTotalShowtimesTitle.Text = "SUẤT CHIẾU HÔM NAY";
            // 
            // pnlTotalMovies
            // 
            pnlTotalMovies.BackColor = Color.DodgerBlue;
            pnlTotalMovies.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalMovies.Controls.Add(lblTotalMovies);
            pnlTotalMovies.Controls.Add(lblTotalMoviesTitle);
            pnlTotalMovies.Location = new Point(20, 20);
            pnlTotalMovies.Name = "pnlTotalMovies";
            pnlTotalMovies.Size = new Size(350, 120);
            pnlTotalMovies.TabIndex = 0;
            // 
            // lblTotalMovies
            // 
            lblTotalMovies.AutoSize = true;
            lblTotalMovies.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMovies.ForeColor = Color.White;
            lblTotalMovies.Location = new Point(20, 60);
            lblTotalMovies.Name = "lblTotalMovies";
            lblTotalMovies.Size = new Size(54, 62);
            lblTotalMovies.TabIndex = 1;
            lblTotalMovies.Text = "0";
            // 
            // lblTotalMoviesTitle
            // 
            lblTotalMoviesTitle.AutoSize = true;
            lblTotalMoviesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMoviesTitle.ForeColor = Color.White;
            lblTotalMoviesTitle.Location = new Point(20, 20);
            lblTotalMoviesTitle.Name = "lblTotalMoviesTitle";
            lblTotalMoviesTitle.Size = new Size(159, 28);
            lblTotalMoviesTitle.TabIndex = 0;
            lblTotalMoviesTitle.Text = "TỔNG SỐ PHIM";
            // 
            // tabRevenue
            // 
            tabRevenue.Controls.Add(lblRevenueSummary);
            tabRevenue.Controls.Add(dgvRevenue);
            tabRevenue.Controls.Add(grpDateRange);
            tabRevenue.Location = new Point(4, 32);
            tabRevenue.Name = "tabRevenue";
            tabRevenue.Padding = new Padding(3);
            tabRevenue.Size = new Size(1322, 772);
            tabRevenue.TabIndex = 1;
            tabRevenue.Text = "Doanh thu";
            tabRevenue.UseVisualStyleBackColor = true;
            // 
            // lblRevenueSummary
            // 
            lblRevenueSummary.AutoSize = true;
            lblRevenueSummary.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueSummary.ForeColor = Color.Red;
            lblRevenueSummary.Location = new Point(20, 620);
            lblRevenueSummary.Name = "lblRevenueSummary";
            lblRevenueSummary.Size = new Size(267, 31);
            lblRevenueSummary.TabIndex = 2;
            lblRevenueSummary.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // dgvRevenue
            // 
            dgvRevenue.AllowUserToAddRows = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRevenue.Location = new Point(20, 110);
            dgvRevenue.Name = "dgvRevenue";
            dgvRevenue.ReadOnly = true;
            dgvRevenue.RowHeadersVisible = false;
            dgvRevenue.RowHeadersWidth = 51;
            dgvRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRevenue.Size = new Size(1090, 500);
            dgvRevenue.TabIndex = 1;
            // 
            // grpDateRange
            // 
            grpDateRange.Controls.Add(btnLoadRevenue);
            grpDateRange.Controls.Add(dtpRevenueTo);
            grpDateRange.Controls.Add(label2);
            grpDateRange.Controls.Add(dtpRevenueFrom);
            grpDateRange.Controls.Add(label1);
            grpDateRange.Location = new Point(20, 20);
            grpDateRange.Name = "grpDateRange";
            grpDateRange.Size = new Size(1090, 80);
            grpDateRange.TabIndex = 0;
            grpDateRange.TabStop = false;
            grpDateRange.Text = "Chọn khoảng thời gian";
            // 
            // btnLoadRevenue
            // 
            btnLoadRevenue.BackColor = Color.DodgerBlue;
            btnLoadRevenue.FlatStyle = FlatStyle.Flat;
            btnLoadRevenue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadRevenue.ForeColor = Color.White;
            btnLoadRevenue.Location = new Point(550, 28);
            btnLoadRevenue.Name = "btnLoadRevenue";
            btnLoadRevenue.Size = new Size(150, 35);
            btnLoadRevenue.TabIndex = 4;
            btnLoadRevenue.Text = "Xem báo cáo";
            btnLoadRevenue.UseVisualStyleBackColor = false;
            btnLoadRevenue.Click += btnLoadRevenue_Click;
            // 
            // dtpRevenueTo
            // 
            dtpRevenueTo.Format = DateTimePickerFormat.Short;
            dtpRevenueTo.Location = new Point(360, 32);
            dtpRevenueTo.Name = "dtpRevenueTo";
            dtpRevenueTo.Size = new Size(150, 30);
            dtpRevenueTo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(280, 35);
            label2.Name = "label2";
            label2.Size = new Size(87, 23);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày:";
            // 
            // dtpRevenueFrom
            // 
            dtpRevenueFrom.Format = DateTimePickerFormat.Short;
            dtpRevenueFrom.Location = new Point(90, 32);
            dtpRevenueFrom.Name = "dtpRevenueFrom";
            dtpRevenueFrom.Size = new Size(150, 30);
            dtpRevenueFrom.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 35);
            label1.Name = "label1";
            label1.Size = new Size(75, 23);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // tabTopMovies
            // 
            tabTopMovies.Controls.Add(dgvTopMovies);
            tabTopMovies.Controls.Add(grpTopMovies);
            tabTopMovies.Location = new Point(4, 32);
            tabTopMovies.Name = "tabTopMovies";
            tabTopMovies.Padding = new Padding(3);
            tabTopMovies.Size = new Size(1322, 772);
            tabTopMovies.TabIndex = 2;
            tabTopMovies.Text = "Top phim";
            tabTopMovies.UseVisualStyleBackColor = true;
            // 
            // dgvTopMovies
            // 
            dgvTopMovies.AllowUserToAddRows = false;
            dgvTopMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopMovies.Location = new Point(20, 110);
            dgvTopMovies.Name = "dgvTopMovies";
            dgvTopMovies.ReadOnly = true;
            dgvTopMovies.RowHeadersVisible = false;
            dgvTopMovies.RowHeadersWidth = 51;
            dgvTopMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopMovies.Size = new Size(1090, 560);
            dgvTopMovies.TabIndex = 1;
            // 
            // grpTopMovies
            // 
            grpTopMovies.Controls.Add(btnLoadTopMovies);
            grpTopMovies.Controls.Add(cboTimeRange);
            grpTopMovies.Controls.Add(label4);
            grpTopMovies.Controls.Add(cboTopCount);
            grpTopMovies.Controls.Add(label3);
            grpTopMovies.Location = new Point(20, 20);
            grpTopMovies.Name = "grpTopMovies";
            grpTopMovies.Size = new Size(1090, 80);
            grpTopMovies.TabIndex = 0;
            grpTopMovies.TabStop = false;
            grpTopMovies.Text = "Tùy chọn";
            // 
            // btnLoadTopMovies
            // 
            btnLoadTopMovies.BackColor = Color.Orange;
            btnLoadTopMovies.FlatStyle = FlatStyle.Flat;
            btnLoadTopMovies.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadTopMovies.ForeColor = Color.White;
            btnLoadTopMovies.Location = new Point(600, 28);
            btnLoadTopMovies.Name = "btnLoadTopMovies";
            btnLoadTopMovies.Size = new Size(120, 35);
            btnLoadTopMovies.TabIndex = 4;
            btnLoadTopMovies.Text = "Xem";
            btnLoadTopMovies.UseVisualStyleBackColor = false;
            btnLoadTopMovies.Click += btnLoadTopMovies_Click;
            // 
            // cboTimeRange
            // 
            cboTimeRange.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTimeRange.FormattingEnabled = true;
            cboTimeRange.Items.AddRange(new object[] { "Hôm nay", "7 ngày qua", "Tháng này", "Năm nay", "Tất cả" });
            cboTimeRange.Location = new Point(382, 32);
            cboTimeRange.Name = "cboTimeRange";
            cboTimeRange.Size = new Size(200, 31);
            cboTimeRange.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(230, 35);
            label4.Name = "label4";
            label4.Size = new Size(146, 23);
            label4.TabIndex = 2;
            label4.Text = "Khoảng thời gian:";
            // 
            // cboTopCount
            // 
            cboTopCount.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTopCount.FormattingEnabled = true;
            cboTopCount.Items.AddRange(new object[] { "5", "10", "20" });
            cboTopCount.Location = new Point(100, 32);
            cboTopCount.Name = "cboTopCount";
            cboTopCount.Size = new Size(100, 31);
            cboTopCount.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 35);
            label3.Name = "label3";
            label3.Size = new Size(79, 23);
            label3.TabIndex = 0;
            label3.Text = "Xem top:";
            // 
            // frmReportRevenue
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1330, 808);
            Controls.Add(tabControl);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmReportRevenue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo Doanh thu";
            Load += frmReportRevenue_Load;
            tabControl.ResumeLayout(false);
            tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDashboardRevenue).EndInit();
            pnlRevenueMonth.ResumeLayout(false);
            pnlRevenueMonth.PerformLayout();
            pnlTicketsMonth.ResumeLayout(false);
            pnlTicketsMonth.PerformLayout();
            pnlRevenueToday.ResumeLayout(false);
            pnlRevenueToday.PerformLayout();
            pnlTicketsToday.ResumeLayout(false);
            pnlTicketsToday.PerformLayout();
            pnlTotalShowtimes.ResumeLayout(false);
            pnlTotalShowtimes.PerformLayout();
            pnlTotalMovies.ResumeLayout(false);
            pnlTotalMovies.PerformLayout();
            tabRevenue.ResumeLayout(false);
            tabRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            grpDateRange.ResumeLayout(false);
            grpDateRange.PerformLayout();
            tabTopMovies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopMovies).EndInit();
            grpTopMovies.ResumeLayout(false);
            grpTopMovies.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabDashboard;
        private Panel pnlTotalMovies;
        private TabPage tabRevenue;
        private TabPage tabTopMovies;
        private Panel pnlTicketsToday;
        private Panel pnlTotalShowtimes;
        private Label lblTotalShowtimes;
        private Label lblTotalShowtimesTitle;
        private Label lblTotalMovies;
        private Label lblTotalMoviesTitle;
        private Panel pnlTicketsMonth;
        private Panel pnlRevenueToday;
        private Label lblRevenueToday;
        private Label lblRevenueTodayTitle;
        private Label lblTicketsToday;
        private Label lblTicketsTodayTitle;
        private Panel pnlRevenueMonth;
        private Label lblRevenueMonthTitle;
        private Label lblTicketsMonth;
        private Label lblTicketsMonthTitle;
        private Label lblRevenueMonth;
        private DataGridView dgvDashboardRevenue;
        private GroupBox grpDateRange;
        private DateTimePicker dtpRevenueTo;
        private Label label2;
        private DateTimePicker dtpRevenueFrom;
        private Label label1;
        private Label lblRevenueSummary;
        private DataGridView dgvRevenue;
        private Button btnLoadRevenue;
        private GroupBox grpTopMovies;
        private Button btnLoadTopMovies;
        private ComboBox cboTimeRange;
        private Label label4;
        private ComboBox cboTopCount;
        private Label label3;
        private DataGridView dgvTopMovies;
    }
}