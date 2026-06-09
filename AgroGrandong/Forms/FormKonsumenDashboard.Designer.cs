namespace AgroGrandong.Forms
{
    partial class FormKonsumenDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelTop;
        private Label lblWelcome;
        private Button btnLogout;
        private Button btnProfile;
        private Label lblScheduleTitle;
        private DataGridView dataGridSchedules;
        private Button btnBook;
        private Label lblBookingTitle;
        private DataGridView dataGridBookings;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblWelcome = new Label();
            btnLogout = new Button();
            btnProfile = new Button();
            lblScheduleTitle = new Label();
            dataGridSchedules = new DataGridView();
            btnBook = new Button();
            lblBookingTitle = new Label();
            dataGridBookings = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridSchedules).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridBookings).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            panelTop.Controls.Add(lblWelcome);
            panelTop.Controls.Add(btnProfile);
            panelTop.Controls.Add(btnLogout);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(900, 60);
            panelTop.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.White;
            lblWelcome.Location = new System.Drawing.Point(20, 17);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new System.Drawing.Size(173, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Dashboard Konsumen";
            // 
            // btnProfile
            // 
            btnProfile.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnProfile.ForeColor = System.Drawing.Color.White;
            btnProfile.Location = new System.Drawing.Point(640, 15);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new System.Drawing.Size(120, 30);
            btnProfile.TabIndex = 1;
            btnProfile.Text = "PROFILE";
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(770, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(120, 30);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblScheduleTitle
            // 
            lblScheduleTitle.AutoSize = true;
            lblScheduleTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblScheduleTitle.Location = new System.Drawing.Point(20, 75);
            lblScheduleTitle.Name = "lblScheduleTitle";
            lblScheduleTitle.Size = new System.Drawing.Size(120, 20);
            lblScheduleTitle.TabIndex = 3;
            lblScheduleTitle.Text = "Jadwal Tersedia";
            // 
            // dataGridSchedules
            // 
            dataGridSchedules.AllowUserToAddRows = false;
            dataGridSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridSchedules.Location = new System.Drawing.Point(20, 100);
            dataGridSchedules.MultiSelect = false;
            dataGridSchedules.Name = "dataGridSchedules";
            dataGridSchedules.ReadOnly = true;
            dataGridSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridSchedules.Size = new System.Drawing.Size(860, 220);
            dataGridSchedules.TabIndex = 4;
            // 
            // btnBook
            // 
            btnBook.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnBook.ForeColor = System.Drawing.Color.White;
            btnBook.Location = new System.Drawing.Point(20, 330);
            btnBook.Name = "btnBook";
            btnBook.Size = new System.Drawing.Size(150, 35);
            btnBook.TabIndex = 5;
            btnBook.Text = "Booking Jadwal";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // lblBookingTitle
            // 
            lblBookingTitle.AutoSize = true;
            lblBookingTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblBookingTitle.Location = new System.Drawing.Point(20, 380);
            lblBookingTitle.Name = "lblBookingTitle";
            lblBookingTitle.Size = new System.Drawing.Size(100, 20);
            lblBookingTitle.TabIndex = 6;
            lblBookingTitle.Text = "Booking Saya";
            // 
            // dataGridBookings
            // 
            dataGridBookings.AllowUserToAddRows = false;
            dataGridBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridBookings.Location = new System.Drawing.Point(20, 405);
            dataGridBookings.MultiSelect = false;
            dataGridBookings.Name = "dataGridBookings";
            dataGridBookings.ReadOnly = true;
            dataGridBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridBookings.Size = new System.Drawing.Size(860, 250);
            dataGridBookings.TabIndex = 7;
            // 
            // FormKonsumenDashboard
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 680);
            Controls.Add(panelTop);
            Controls.Add(lblScheduleTitle);
            Controls.Add(dataGridSchedules);
            Controls.Add(btnBook);
            Controls.Add(lblBookingTitle);
            Controls.Add(dataGridBookings);
            Name = "FormKonsumenDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard Konsumen - AgroGrandong";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridSchedules).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
