namespace CinemaManagement.UI
{
    partial class frmTicketManagement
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
            groupBox1 = new GroupBox();
            btnRefresh = new Button();
            btnSearch = new Button();
            txtCustomerName = new TextBox();
            label3 = new Label();
            dtpToDate = new DateTimePicker();
            label2 = new Label();
            dtpFromDate = new DateTimePicker();
            label1 = new Label();
            dgvTickets = new DataGridView();
            panel1 = new Panel();
            lblTotalRevenue = new Label();
            lblTotal = new Label();
            btnCancelTicket = new Button();
            btnViewDetail = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(txtCustomerName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpToDate);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpFromDate);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1160, 80);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm vé";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Gray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1010, 25);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DodgerBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(880, 25);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(660, 27);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(200, 27);
            txtCustomerName.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(540, 30);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 3;
            label3.Text = "Tên khách hàng:";
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(361, 26);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(141, 27);
            dtpToDate.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(280, 30);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 1;
            label2.Text = "Đến ngày:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(90, 27);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(147, 27);
            dtpFromDate.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(12, 100);
            dgvTickets.MultiSelect = false;
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.Size = new Size(1160, 450);
            dgvTickets.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblTotalRevenue);
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(btnCancelTicket);
            panel1.Controls.Add(btnViewDetail);
            panel1.Location = new Point(12, 560);
            panel1.Name = "panel1";
            panel1.Size = new Size(1160, 80);
            panel1.TabIndex = 2;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRevenue.ForeColor = Color.Green;
            lblTotalRevenue.Location = new Point(900, 50);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(236, 28);
            lblTotalRevenue.TabIndex = 3;
            lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(900, 25);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(138, 28);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Tổng số vé: 0";
            // 
            // btnCancelTicket
            // 
            btnCancelTicket.BackColor = Color.Red;
            btnCancelTicket.FlatStyle = FlatStyle.Flat;
            btnCancelTicket.ForeColor = Color.White;
            btnCancelTicket.Location = new Point(180, 20);
            btnCancelTicket.Name = "btnCancelTicket";
            btnCancelTicket.Size = new Size(150, 45);
            btnCancelTicket.TabIndex = 1;
            btnCancelTicket.Text = "Hủy vé";
            btnCancelTicket.UseVisualStyleBackColor = false;
            btnCancelTicket.Click += btnCancelTicket_Click;
            // 
            // btnViewDetail
            // 
            btnViewDetail.BackColor = Color.Blue;
            btnViewDetail.FlatStyle = FlatStyle.Flat;
            btnViewDetail.ForeColor = Color.White;
            btnViewDetail.Location = new Point(20, 20);
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new Size(150, 45);
            btnViewDetail.TabIndex = 0;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = false;
            btnViewDetail.Click += btnViewDetail_Click;
            // 
            // frmTicketManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(panel1);
            Controls.Add(dgvTickets);
            Controls.Add(groupBox1);
            Name = "frmTicketManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Vé đã bán";
            Load += frmTicketManagement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private DateTimePicker dtpFromDate;
        private Label label2;
        private Button btnSearch;
        private TextBox txtCustomerName;
        private Label label3;
        private DateTimePicker dtpToDate;
        private Button btnRefresh;
        private DataGridView dgvTickets;
        private Panel panel1;
        private Label lblTotalRevenue;
        private Label lblTotal;
        private Button btnCancelTicket;
        private Button btnViewDetail;
    }
}