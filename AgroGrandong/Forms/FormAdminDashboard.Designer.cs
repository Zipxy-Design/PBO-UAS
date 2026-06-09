namespace AgroGrandong.Forms
{
    partial class FormAdminDashboard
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

        private void InitializeComponent()
        {
            panelTop = new Panel();
            labelWelcome = new Label();
            buttonProfile = new Button();
            buttonLogout = new Button();
            panelMenu = new Panel();
            buttonDashboard = new Button();
            buttonJadwal = new Button();
            buttonBooking = new Button();
            buttonUsers = new Button();
            buttonLaporan = new Button();
            panelContent = new Panel();
            labelTotalJadwal = new Label();
            labelTotalBooking = new Label();
            labelTotalKonsumen = new Label();
            panelTop.SuspendLayout();
            panelMenu.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(0, 122, 204);
            panelTop.Controls.Add(labelWelcome);
            panelTop.Controls.Add(buttonProfile);
            panelTop.Controls.Add(buttonLogout);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1000, 60);
            panelTop.TabIndex = 0;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            labelWelcome.ForeColor = Color.White;
            labelWelcome.Location = new Point(20, 17);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(173, 25);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "Dashboard Admin";
            // 
            // buttonProfile
            // 
            buttonProfile.BackColor = Color.FromArgb(255, 193, 7);
            buttonProfile.Cursor = Cursors.Hand;
            buttonProfile.FlatAppearance.BorderSize = 0;
            buttonProfile.FlatStyle = FlatStyle.Flat;
            buttonProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonProfile.ForeColor = Color.White;
            buttonProfile.Location = new Point(760, 15);
            buttonProfile.Name = "buttonProfile";
            buttonProfile.Size = new Size(100, 30);
            buttonProfile.TabIndex = 6;
            buttonProfile.Text = "PROFILE";
            buttonProfile.UseVisualStyleBackColor = false;
            buttonProfile.Click += buttonProfile_Click;
            // 
            // buttonLogout
            // 
            buttonLogout.BackColor = Color.FromArgb(220, 53, 69);
            buttonLogout.Cursor = Cursors.Hand;
            buttonLogout.FlatAppearance.BorderSize = 0;
            buttonLogout.FlatStyle = FlatStyle.Flat;
            buttonLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLogout.ForeColor = Color.White;
            buttonLogout.Location = new Point(880, 15);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(100, 30);
            buttonLogout.TabIndex = 1;
            buttonLogout.Text = "LOGOUT";
            buttonLogout.UseVisualStyleBackColor = false;
            buttonLogout.Click += buttonLogout_Click;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(45, 45, 48);
            panelMenu.Controls.Add(buttonDashboard);
            panelMenu.Controls.Add(buttonJadwal);
            panelMenu.Controls.Add(buttonBooking);
            panelMenu.Controls.Add(buttonUsers);
            panelMenu.Controls.Add(buttonLaporan);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 60);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(200, 540);
            panelMenu.TabIndex = 1;
            // 
            // buttonDashboard
            // 
            buttonDashboard.BackColor = Color.FromArgb(0, 122, 204);
            buttonDashboard.Cursor = Cursors.Hand;
            buttonDashboard.FlatAppearance.BorderSize = 0;
            buttonDashboard.FlatStyle = FlatStyle.Flat;
            buttonDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDashboard.ForeColor = Color.White;
            buttonDashboard.Location = new Point(0, 20);
            buttonDashboard.Name = "buttonDashboard";
            buttonDashboard.Size = new Size(200, 50);
            buttonDashboard.TabIndex = 0;
            buttonDashboard.Text = "Dashboard";
            buttonDashboard.UseVisualStyleBackColor = false;
            buttonDashboard.Click += buttonDashboard_Click;
            // 
            // buttonJadwal
            // 
            buttonJadwal.Cursor = Cursors.Hand;
            buttonJadwal.FlatAppearance.BorderSize = 0;
            buttonJadwal.FlatStyle = FlatStyle.Flat;
            buttonJadwal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonJadwal.ForeColor = Color.White;
            buttonJadwal.Location = new Point(0, 80);
            buttonJadwal.Name = "buttonJadwal";
            buttonJadwal.Size = new Size(200, 50);
            buttonJadwal.TabIndex = 1;
            buttonJadwal.Text = "Kelola Jadwal";
            buttonJadwal.UseVisualStyleBackColor = true;
            buttonJadwal.Click += buttonJadwal_Click;
            // 
            // buttonBooking
            // 
            buttonBooking.Cursor = Cursors.Hand;
            buttonBooking.FlatAppearance.BorderSize = 0;
            buttonBooking.FlatStyle = FlatStyle.Flat;
            buttonBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonBooking.ForeColor = Color.White;
            buttonBooking.Location = new Point(0, 140);
            buttonBooking.Name = "buttonBooking";
            buttonBooking.Size = new Size(200, 50);
            buttonBooking.TabIndex = 2;
            buttonBooking.Text = "Kelola Booking";
            buttonBooking.UseVisualStyleBackColor = true;
            buttonBooking.Click += buttonBooking_Click;
            // 
            // buttonUsers
            // 
            buttonUsers.Cursor = Cursors.Hand;
            buttonUsers.FlatAppearance.BorderSize = 0;
            buttonUsers.FlatStyle = FlatStyle.Flat;
            buttonUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonUsers.ForeColor = Color.White;
            buttonUsers.Location = new Point(0, 200);
            buttonUsers.Name = "buttonUsers";
            buttonUsers.Size = new Size(200, 50);
            buttonUsers.TabIndex = 3;
            buttonUsers.Text = "Kelola Pengguna";
            buttonUsers.UseVisualStyleBackColor = true;
            buttonUsers.Click += buttonUsers_Click;
            // 
            // buttonLaporan
            // 
            buttonLaporan.Cursor = Cursors.Hand;
            buttonLaporan.FlatAppearance.BorderSize = 0;
            buttonLaporan.FlatStyle = FlatStyle.Flat;
            buttonLaporan.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLaporan.ForeColor = Color.White;
            buttonLaporan.Location = new Point(0, 260);
            buttonLaporan.Name = "buttonLaporan";
            buttonLaporan.Size = new Size(200, 50);
            buttonLaporan.TabIndex = 4;
            buttonLaporan.Text = "Laporan";
            buttonLaporan.UseVisualStyleBackColor = true;
            buttonLaporan.Click += buttonLaporan_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(labelTotalJadwal);
            panelContent.Controls.Add(labelTotalBooking);
            panelContent.Controls.Add(labelTotalKonsumen);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(200, 60);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(20);
            panelContent.Size = new Size(800, 540);
            panelContent.TabIndex = 2;
            // 
            // labelTotalJadwal
            // 
            labelTotalJadwal.BackColor = Color.FromArgb(40, 167, 69);
            labelTotalJadwal.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            labelTotalJadwal.ForeColor = Color.White;
            labelTotalJadwal.Location = new Point(30, 30);
            labelTotalJadwal.Name = "labelTotalJadwal";
            labelTotalJadwal.Padding = new Padding(20);
            labelTotalJadwal.Size = new Size(220, 120);
            labelTotalJadwal.TabIndex = 0;
            labelTotalJadwal.Text = "Total Jadwal\r\n0";
            labelTotalJadwal.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // labelTotalBooking
            // 
            labelTotalBooking.BackColor = Color.FromArgb(0, 123, 255);
            labelTotalBooking.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            labelTotalBooking.ForeColor = Color.White;
            labelTotalBooking.Location = new Point(280, 30);
            labelTotalBooking.Name = "labelTotalBooking";
            labelTotalBooking.Padding = new Padding(20);
            labelTotalBooking.Size = new Size(220, 120);
            labelTotalBooking.TabIndex = 1;
            labelTotalBooking.Text = "Total Booking\r\n0";
            labelTotalBooking.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTotalKonsumen
            // 
            labelTotalKonsumen.BackColor = Color.FromArgb(255, 193, 7);
            labelTotalKonsumen.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            labelTotalKonsumen.ForeColor = Color.White;
            labelTotalKonsumen.Location = new Point(530, 30);
            labelTotalKonsumen.Name = "labelTotalKonsumen";
            labelTotalKonsumen.Padding = new Padding(20);
            labelTotalKonsumen.Size = new Size(220, 120);
            labelTotalKonsumen.TabIndex = 2;
            labelTotalKonsumen.Text = "Total Konsumen\r\n0";
            labelTotalKonsumen.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormAdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Controls.Add(panelTop);
            Name = "FormAdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard - AgroGrandong";
            Load += FormAdminDashboard_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMenu.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Button buttonProfile;
        private System.Windows.Forms.Button buttonLogout;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button buttonDashboard;
        private System.Windows.Forms.Button buttonJadwal;
        private System.Windows.Forms.Button buttonBooking;
        private System.Windows.Forms.Button buttonUsers;
        private System.Windows.Forms.Button buttonLaporan;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label labelTotalJadwal;
        private System.Windows.Forms.Label labelTotalBooking;
        private System.Windows.Forms.Label labelTotalKonsumen;
    }
}
