namespace CinemaManagement.UI
{
    partial class frmShowtimeManagement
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
            grpSearch = new GroupBox();
            btnToday = new Button();
            btnRefresh = new Button();
            btnFilter = new Button();
            cboRoom = new ComboBox();
            label4 = new Label();
            cboMovie = new ComboBox();
            label3 = new Label();
            dtpToDate = new DateTimePicker();
            label2 = new Label();
            dtpFromDate = new DateTimePicker();
            label1 = new Label();
            dgvShowtimes = new DataGridView();
            panel1 = new Panel();
            btnView = new Button();
            btnClose = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShowtimes).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // grpSearch
            // 
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSearch.Controls.Add(btnToday);
            grpSearch.Controls.Add(btnRefresh);
            grpSearch.Controls.Add(btnFilter);
            grpSearch.Controls.Add(cboRoom);
            grpSearch.Controls.Add(label4);
            grpSearch.Controls.Add(cboMovie);
            grpSearch.Controls.Add(label3);
            grpSearch.Controls.Add(dtpToDate);
            grpSearch.Controls.Add(label2);
            grpSearch.Controls.Add(dtpFromDate);
            grpSearch.Controls.Add(label1);
            grpSearch.Location = new Point(12, 12);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(960, 120);
            grpSearch.TabIndex = 0;
            grpSearch.TabStop = false;
            grpSearch.Text = "Lọc lịch chiếu";
            // 
            // btnToday
            // 
            btnToday.BackColor = Color.Green;
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.ForeColor = Color.White;
            btnToday.Location = new Point(810, 60);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(100, 30);
            btnToday.TabIndex = 10;
            btnToday.Text = "Hôm nay";
            btnToday.UseVisualStyleBackColor = false;
            btnToday.Click += btnToday_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Gray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(700, 60);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.DodgerBlue;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(590, 60);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 30);
            btnFilter.TabIndex = 8;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // cboRoom
            // 
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(420, 62);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(150, 28);
            cboRoom.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(360, 65);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 6;
            label4.Text = "Phòng:";
            // 
            // cboMovie
            // 
            cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMovie.FormattingEnabled = true;
            cboMovie.Location = new Point(90, 60);
            cboMovie.Name = "cboMovie";
            cboMovie.Size = new Size(250, 28);
            cboMovie.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 65);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 4;
            label3.Text = "Phim:";
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(340, 22);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(150, 27);
            dtpToDate.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(260, 25);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(90, 22);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(150, 27);
            dtpFromDate.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 25);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // dgvShowtimes
            // 
            dgvShowtimes.AllowUserToAddRows = false;
            dgvShowtimes.AllowUserToDeleteRows = false;
            dgvShowtimes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvShowtimes.BackgroundColor = Color.White;
            dgvShowtimes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvShowtimes.Location = new Point(12, 140);
            dgvShowtimes.MultiSelect = false;
            dgvShowtimes.Name = "dgvShowtimes";
            dgvShowtimes.ReadOnly = true;
            dgvShowtimes.RowHeadersWidth = 51;
            dgvShowtimes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShowtimes.Size = new Size(960, 401);
            dgvShowtimes.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnView);
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Location = new Point(722, 140);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 401);
            panel1.TabIndex = 2;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DodgerBlue;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(10, 185);
            btnView.Name = "btnView";
            btnView.Size = new Size(224, 45);
            btnView.TabIndex = 4;
            btnView.Text = "Xem chi tiết";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.Gray;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(10, 351);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(224, 45);
            btnClose.TabIndex = 3;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(10, 130);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(224, 45);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa lịch chiếu";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(10, 75);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(224, 45);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Sửa lịch chiếu";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Green;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(10, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(224, 45);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm lịch chiếu";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // frmShowtimeManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(panel1);
            Controls.Add(dgvShowtimes);
            Controls.Add(grpSearch);
            MinimumSize = new Size(1000, 600);
            Name = "frmShowtimeManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Lịch chiếu";
            Load += frmShowtimeManagement_Load;
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShowtimes).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpSearch;
        private DateTimePicker dtpToDate;
        private Label label2;
        private DateTimePicker dtpFromDate;
        private Label label1;
        private Button btnFilter;
        private ComboBox cboRoom;
        private Label label4;
        private ComboBox cboMovie;
        private Label label3;
        private Button btnToday;
        private Button btnRefresh;
        private DataGridView dgvShowtimes;
        private Panel panel1;
        private Button btnAdd;
        private Button btnView;
        private Button btnClose;
        private Button btnDelete;
        private Button btnEdit;
    }
}