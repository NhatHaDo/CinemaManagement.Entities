namespace CinemaManagement.UI
{
    partial class frmTicketSale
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
            grpSelectShowtime = new GroupBox();
            cboShowtime = new ComboBox();
            lblShowtimeInfo = new Label();
            btnLoadSeats = new Button();
            label2 = new Label();
            cboMovie = new ComboBox();
            label1 = new Label();
            pnlSeats = new Panel();
            lblScreen = new Label();
            grpBookingInfo = new GroupBox();
            btnCancel = new Button();
            btnCheckout = new Button();
            lblTotalAmount = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtPhoneNumber = new TextBox();
            label4 = new Label();
            txtCustomerName = new TextBox();
            label3 = new Label();
            lblSelectedSeats = new Label();
            pnlLegend = new Panel();
            grpSelectShowtime.SuspendLayout();
            pnlSeats.SuspendLayout();
            grpBookingInfo.SuspendLayout();
            SuspendLayout();
            // 
            // grpSelectShowtime
            // 
            grpSelectShowtime.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSelectShowtime.Controls.Add(cboShowtime);
            grpSelectShowtime.Controls.Add(lblShowtimeInfo);
            grpSelectShowtime.Controls.Add(btnLoadSeats);
            grpSelectShowtime.Controls.Add(label2);
            grpSelectShowtime.Controls.Add(cboMovie);
            grpSelectShowtime.Controls.Add(label1);
            grpSelectShowtime.Location = new Point(12, 12);
            grpSelectShowtime.Name = "grpSelectShowtime";
            grpSelectShowtime.Size = new Size(1060, 100);
            grpSelectShowtime.TabIndex = 0;
            grpSelectShowtime.TabStop = false;
            grpSelectShowtime.Text = "Chọn suất chiếu";
            // 
            // cboShowtime
            // 
            cboShowtime.DropDownStyle = ComboBoxStyle.DropDownList;
            cboShowtime.FormattingEnabled = true;
            cboShowtime.Location = new Point(480, 27);
            cboShowtime.Name = "cboShowtime";
            cboShowtime.Size = new Size(300, 28);
            cboShowtime.TabIndex = 3;
            // 
            // lblShowtimeInfo
            // 
            lblShowtimeInfo.AutoSize = true;
            lblShowtimeInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblShowtimeInfo.ForeColor = Color.Gray;
            lblShowtimeInfo.Location = new Point(6, 58);
            lblShowtimeInfo.Name = "lblShowtimeInfo";
            lblShowtimeInfo.Size = new Size(237, 20);
            lblShowtimeInfo.TabIndex = 5;
            lblShowtimeInfo.Text = "(Chọn suất chiếu để xem sơ đồ ghế)";
            // 
            // btnLoadSeats
            // 
            btnLoadSeats.BackColor = Color.DodgerBlue;
            btnLoadSeats.FlatStyle = FlatStyle.Flat;
            btnLoadSeats.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadSeats.ForeColor = Color.White;
            btnLoadSeats.Location = new Point(807, 27);
            btnLoadSeats.Name = "btnLoadSeats";
            btnLoadSeats.Size = new Size(150, 35);
            btnLoadSeats.TabIndex = 4;
            btnLoadSeats.Text = "Xem sơ đồ ghế";
            btnLoadSeats.UseVisualStyleBackColor = false;
            btnLoadSeats.Click += btnLoadSeats_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(400, 30);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 2;
            label2.Text = "Suất chiếu:";
            // 
            // cboMovie
            // 
            cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMovie.FormattingEnabled = true;
            cboMovie.Location = new Point(80, 27);
            cboMovie.Name = "cboMovie";
            cboMovie.Size = new Size(300, 28);
            cboMovie.TabIndex = 1;
            cboMovie.SelectedIndexChanged += cboMovie_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Phim:";
            // 
            // pnlSeats
            // 
            pnlSeats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSeats.AutoScroll = true;
            pnlSeats.BackColor = Color.White;
            pnlSeats.BorderStyle = BorderStyle.FixedSingle;
            pnlSeats.Controls.Add(lblScreen);
            pnlSeats.Location = new Point(12, 120);
            pnlSeats.Name = "pnlSeats";
            pnlSeats.Size = new Size(640, 520);
            pnlSeats.TabIndex = 6;
            // 
            // lblScreen
            // 
            lblScreen.AutoSize = true;
            lblScreen.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScreen.ForeColor = Color.Red;
            lblScreen.Location = new Point(200, 10);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(137, 31);
            lblScreen.TabIndex = 0;
            lblScreen.Text = "MÀN HÌNH";
            // 
            // grpBookingInfo
            // 
            grpBookingInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpBookingInfo.Controls.Add(btnCancel);
            grpBookingInfo.Controls.Add(btnCheckout);
            grpBookingInfo.Controls.Add(lblTotalAmount);
            grpBookingInfo.Controls.Add(txtEmail);
            grpBookingInfo.Controls.Add(label5);
            grpBookingInfo.Controls.Add(txtPhoneNumber);
            grpBookingInfo.Controls.Add(label4);
            grpBookingInfo.Controls.Add(txtCustomerName);
            grpBookingInfo.Controls.Add(label3);
            grpBookingInfo.Controls.Add(lblSelectedSeats);
            grpBookingInfo.Location = new Point(660, 120);
            grpBookingInfo.Name = "grpBookingInfo";
            grpBookingInfo.Size = new Size(412, 520);
            grpBookingInfo.TabIndex = 1;
            grpBookingInfo.TabStop = false;
            grpBookingInfo.Text = "Thông tin đặt vé ";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(20, 440);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(370, 40);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.Green;
            btnCheckout.Enabled = false;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(20, 380);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(370, 50);
            btnCheckout.TabIndex = 8;
            btnCheckout.Text = "Thanh toán";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAmount.ForeColor = Color.IndianRed;
            lblTotalAmount.Location = new Point(20, 320);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(245, 38);
            lblTotalAmount.TabIndex = 7;
            lblTotalAmount.Text = "Tổng tiền: 0 VNĐ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 265);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(370, 27);
            txtEmail.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 240);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 5;
            label5.Text = "Email:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(20, 200);
            txtPhoneNumber.MaxLength = 15;
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(370, 27);
            txtPhoneNumber.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 175);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 3;
            label4.Text = "Số điện thoại:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(20, 135);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(370, 27);
            txtCustomerName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 1;
            label3.Text = "Tên khách hàng: *";
            // 
            // lblSelectedSeats
            // 
            lblSelectedSeats.BackColor = Color.LightYellow;
            lblSelectedSeats.BorderStyle = BorderStyle.FixedSingle;
            lblSelectedSeats.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedSeats.Location = new Point(20, 30);
            lblSelectedSeats.Name = "lblSelectedSeats";
            lblSelectedSeats.Size = new Size(370, 60);
            lblSelectedSeats.TabIndex = 0;
            lblSelectedSeats.Text = "Ghế đã chọn: (chưa chọn)";
            // 
            // pnlLegend
            // 
            pnlLegend.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlLegend.BorderStyle = BorderStyle.FixedSingle;
            pnlLegend.Location = new Point(12, 646);
            pnlLegend.Name = "pnlLegend";
            pnlLegend.Size = new Size(640, 50);
            pnlLegend.TabIndex = 1;
            // 
            // frmTicketSale
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 703);
            Controls.Add(pnlLegend);
            Controls.Add(grpBookingInfo);
            Controls.Add(pnlSeats);
            Controls.Add(grpSelectShowtime);
            MinimumSize = new Size(1000, 700);
            Name = "frmTicketSale";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bán Vé";
            Load += frmTicketSale_Load;
            grpSelectShowtime.ResumeLayout(false);
            grpSelectShowtime.PerformLayout();
            pnlSeats.ResumeLayout(false);
            pnlSeats.PerformLayout();
            grpBookingInfo.ResumeLayout(false);
            grpBookingInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpSelectShowtime;
        private Label label1;
        private ComboBox cboShowtime;
        private Label label2;
        private ComboBox cboMovie;
        private Button btnLoadSeats;
        private Label lblScreen;
        private Label lblShowtimeInfo;
        private Panel pnlSeats;
        private GroupBox grpBookingInfo;
        private Label lblSelectedSeats;
        private Button btnCheckout;
        private Label lblTotalAmount;
        private TextBox txtEmail;
        private Label label5;
        private TextBox txtPhoneNumber;
        private Label label4;
        private TextBox txtCustomerName;
        private Label label3;
        private Button btnCancel;
        private Panel pnlLegend;
    }
}