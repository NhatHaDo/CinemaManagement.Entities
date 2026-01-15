namespace CinemaManagement.UI
{
    partial class frmMovieAddEdit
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
            grpMovieInfo = new GroupBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            rtbDescription = new RichTextBox();
            label7 = new Label();
            txtEmail = new TextBox();
            label6 = new Label();
            dtpReleaseDate = new DateTimePicker();
            label5 = new Label();
            nudDuration = new NumericUpDown();
            label4 = new Label();
            txtDirector = new TextBox();
            label3 = new Label();
            txtGenre = new TextBox();
            label2 = new Label();
            txtMovieName = new TextBox();
            label1 = new Label();
            btnCancel = new Button();
            grpMovieInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DodgerBlue;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÊM PHIM MỚI";
            // 
            // grpMovieInfo
            // 
            grpMovieInfo.Controls.Add(chkIsActive);
            grpMovieInfo.Controls.Add(btnSave);
            grpMovieInfo.Controls.Add(rtbDescription);
            grpMovieInfo.Controls.Add(label7);
            grpMovieInfo.Controls.Add(txtEmail);
            grpMovieInfo.Controls.Add(label6);
            grpMovieInfo.Controls.Add(dtpReleaseDate);
            grpMovieInfo.Controls.Add(label5);
            grpMovieInfo.Controls.Add(nudDuration);
            grpMovieInfo.Controls.Add(label4);
            grpMovieInfo.Controls.Add(txtDirector);
            grpMovieInfo.Controls.Add(label3);
            grpMovieInfo.Controls.Add(txtGenre);
            grpMovieInfo.Controls.Add(label2);
            grpMovieInfo.Controls.Add(txtMovieName);
            grpMovieInfo.Controls.Add(label1);
            grpMovieInfo.Location = new Point(20, 60);
            grpMovieInfo.Name = "grpMovieInfo";
            grpMovieInfo.Size = new Size(540, 450);
            grpMovieInfo.TabIndex = 1;
            grpMovieInfo.TabStop = false;
            grpMovieInfo.Text = "Thông tin phim";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkIsActive.Location = new Point(150, 380);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(119, 27);
            chkIsActive.TabIndex = 14;
            chkIsActive.Text = "Đang chiếu";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.PaleGreen;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 399);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 45);
            btnSave.TabIndex = 15;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(150, 267);
            rtbDescription.MaxLength = 1000;
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(360, 100);
            rtbDescription.TabIndex = 13;
            rtbDescription.Text = "";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 270);
            label7.Name = "label7";
            label7.Size = new Size(51, 20);
            label7.TabIndex = 12;
            label7.Text = "Mô tả:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 227);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(360, 27);
            txtEmail.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 230);
            label6.Name = "label6";
            label6.Size = new Size(107, 20);
            label6.TabIndex = 10;
            label6.Text = "Email (nếu có):";
            // 
            // dtpReleaseDate
            // 
            dtpReleaseDate.Format = DateTimePickerFormat.Short;
            dtpReleaseDate.Location = new Point(150, 187);
            dtpReleaseDate.Name = "dtpReleaseDate";
            dtpReleaseDate.Size = new Size(200, 27);
            dtpReleaseDate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 190);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 8;
            label5.Text = "Ngày phát hành: *";
            // 
            // nudDuration
            // 
            nudDuration.Location = new Point(150, 147);
            nudDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(120, 27);
            nudDuration.TabIndex = 7;
            nudDuration.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 150);
            label4.Name = "label4";
            label4.Size = new Size(130, 20);
            label4.TabIndex = 6;
            label4.Text = "Thời lượng(phút):*";
            // 
            // txtDirector
            // 
            txtDirector.Location = new Point(150, 107);
            txtDirector.MaxLength = 100;
            txtDirector.Name = "txtDirector";
            txtDirector.Size = new Size(360, 27);
            txtDirector.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 4;
            label3.Text = "Đạo diễn: *";
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(150, 67);
            txtGenre.MaxLength = 100;
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(360, 27);
            txtGenre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 70);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Thể loại: *";
            // 
            // txtMovieName
            // 
            txtMovieName.Location = new Point(150, 27);
            txtMovieName.MaxLength = 200;
            txtMovieName.Name = "txtMovieName";
            txtMovieName.Size = new Size(360, 27);
            txtMovieName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên phim: *";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(440, 546);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 45);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmMovieAddEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 603);
            Controls.Add(btnCancel);
            Controls.Add(grpMovieInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMovieAddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm/ Sửa Phim";
            Load += frmMovieAddEdit_Load;
            grpMovieInfo.ResumeLayout(false);
            grpMovieInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpMovieInfo;
        private TextBox txtGenre;
        private Label label2;
        private TextBox txtMovieName;
        private Label label1;
        private NumericUpDown nudDuration;
        private Label label4;
        private TextBox txtDirector;
        private Label label3;
        private Label label7;
        private TextBox txtEmail;
        private Label label6;
        private DateTimePicker dtpReleaseDate;
        private Label label5;
        private CheckBox chkIsActive;
        private RichTextBox rtbDescription;
        private Button btnSave;
        private Button btnCancel;
    }
}