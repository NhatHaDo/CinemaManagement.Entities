namespace CinemaManagement.UI
{
    partial class frmShowtimeAddEdit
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
            lblTitle = new Label();
            grpShowtimeInfo = new GroupBox();
            lblInfo = new Label();
            cboStatus = new ComboBox();
            label6 = new Label();
            nudPrice = new NumericUpDown();
            label5 = new Label();
            dtpShowTime = new DateTimePicker();
            label4 = new Label();
            dtpShowDate = new DateTimePicker();
            label3 = new Label();
            cboRoom = new ComboBox();
            label2 = new Label();
            cboMovie = new ComboBox();
            label1 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            grpShowtimeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DodgerBlue;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÊM LỊCH CHIẾU";
            // 
            // grpShowtimeInfo
            // 
            grpShowtimeInfo.Controls.Add(lblInfo);
            grpShowtimeInfo.Controls.Add(cboStatus);
            grpShowtimeInfo.Controls.Add(label6);
            grpShowtimeInfo.Controls.Add(nudPrice);
            grpShowtimeInfo.Controls.Add(label5);
            grpShowtimeInfo.Controls.Add(dtpShowTime);
            grpShowtimeInfo.Controls.Add(label4);
            grpShowtimeInfo.Controls.Add(dtpShowDate);
            grpShowtimeInfo.Controls.Add(label3);
            grpShowtimeInfo.Controls.Add(cboRoom);
            grpShowtimeInfo.Controls.Add(label2);
            grpShowtimeInfo.Controls.Add(cboMovie);
            grpShowtimeInfo.Controls.Add(label1);
            grpShowtimeInfo.Location = new Point(20, 60);
            grpShowtimeInfo.Name = "grpShowtimeInfo";
            grpShowtimeInfo.Size = new Size(440, 380);
            grpShowtimeInfo.TabIndex = 1;
            grpShowtimeInfo.TabStop = false;
            grpShowtimeInfo.Text = "Thông tin lịch chiếu";
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Location = new Point(20, 280);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(400, 60);
            lblInfo.TabIndex = 12;
            lblInfo.Text = "(*) Thông tin bắt buộc\n       Khoảng cách tối thiểu giữa 2 suất: 30 phút";
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Available", "Full", "Cancelled" });
            cboStatus.Location = new Point(140, 227);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 28);
            cboStatus.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 230);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 10;
            label6.Text = "Trạng thái: *";
            // 
            // nudPrice
            // 
            nudPrice.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            nudPrice.Location = new Point(140, 187);
            nudPrice.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(150, 27);
            nudPrice.TabIndex = 9;
            nudPrice.Tag = "";
            nudPrice.ThousandsSeparator = true;
            nudPrice.Value = new decimal(new int[] { 75000, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 190);
            label5.Name = "label5";
            label5.Size = new Size(108, 20);
            label5.TabIndex = 8;
            label5.Text = "Giá vé (VNĐ): *";
            // 
            // dtpShowTime
            // 
            dtpShowTime.Format = DateTimePickerFormat.Time;
            dtpShowTime.Location = new Point(140, 147);
            dtpShowTime.Name = "dtpShowTime";
            dtpShowTime.ShowUpDown = true;
            dtpShowTime.Size = new Size(150, 27);
            dtpShowTime.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 150);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 6;
            label4.Text = "Giờ chiếu: *";
            // 
            // dtpShowDate
            // 
            dtpShowDate.Format = DateTimePickerFormat.Short;
            dtpShowDate.Location = new Point(140, 107);
            dtpShowDate.Name = "dtpShowDate";
            dtpShowDate.Size = new Size(200, 27);
            dtpShowDate.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 4;
            label3.Text = "Ngày chiếu: *";
            // 
            // cboRoom
            // 
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(140, 67);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(280, 28);
            cboRoom.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 70);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 2;
            label2.Text = "Phòng chiếu: *";
            // 
            // cboMovie
            // 
            cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMovie.FormattingEnabled = true;
            cboMovie.Location = new Point(140, 27);
            cboMovie.Name = "cboMovie";
            cboMovie.Size = new Size(280, 28);
            cboMovie.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Phim: *";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Green;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(190, 446);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 45);
            btnSave.TabIndex = 13;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(350, 9);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 45);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmShowtimeAddEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 503);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(grpShowtimeInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmShowtimeAddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm/Sửa Lịch Chiếu";
            Load += frmShowtimeAddEdit_Load;
            grpShowtimeInfo.ResumeLayout(false);
            grpShowtimeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpShowtimeInfo;
        private Label label1;
        private NumericUpDown nudPrice;
        private Label label5;
        private DateTimePicker dtpShowTime;
        private Label label4;
        private DateTimePicker dtpShowDate;
        private Label label3;
        private ComboBox cboRoom;
        private Label label2;
        private ComboBox cboMovie;
        private Label lblInfo;
        private ComboBox cboStatus;
        private Label label6;
        private Button btnSave;
        private Button btnCancel;
    }
}