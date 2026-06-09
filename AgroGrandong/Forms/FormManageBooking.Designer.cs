namespace AgroGrandong.Forms
{
    partial class FormManageBooking
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridBookings;
        private Button btnConfirm;
        private Button btnComplete;
        private Button btnCancel;
        private Button btnDeleteBooking;
        private Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridBookings = new DataGridView();
            btnConfirm = new Button();
            btnComplete = new Button();
            btnCancel = new Button();
            btnDeleteBooking = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridBookings).BeginInit();
            SuspendLayout();
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnConfirm.ForeColor = System.Drawing.Color.White;
            btnConfirm.Location = new System.Drawing.Point(20, 20);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new System.Drawing.Size(120, 35);
            btnConfirm.TabIndex = 0;
            btnConfirm.Text = "Terima";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnComplete
            // 
            btnComplete.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnComplete.ForeColor = System.Drawing.Color.White;
            btnComplete.Location = new System.Drawing.Point(150, 20);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new System.Drawing.Size(120, 35);
            btnComplete.TabIndex = 1;
            btnComplete.Text = "Selesai";
            btnComplete.UseVisualStyleBackColor = false;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(280, 20);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Batalkan";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnDeleteBooking
            // 
            btnDeleteBooking.BackColor = System.Drawing.Color.FromArgb(139, 0, 0);
            btnDeleteBooking.FlatStyle = FlatStyle.Flat;
            btnDeleteBooking.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnDeleteBooking.ForeColor = System.Drawing.Color.White;
            btnDeleteBooking.Location = new System.Drawing.Point(410, 20);
            btnDeleteBooking.Name = "btnDeleteBooking";
            btnDeleteBooking.Size = new System.Drawing.Size(120, 35);
            btnDeleteBooking.TabIndex = 3;
            btnDeleteBooking.Text = "Hapus";
            btnDeleteBooking.UseVisualStyleBackColor = false;
            btnDeleteBooking.Click += btnDeleteBooking_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Location = new System.Drawing.Point(540, 20);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(120, 35);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridBookings
            // 
            dataGridBookings.AllowUserToAddRows = false;
            dataGridBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridBookings.Location = new System.Drawing.Point(20, 70);
            dataGridBookings.MultiSelect = false;
            dataGridBookings.Name = "dataGridBookings";
            dataGridBookings.ReadOnly = true;
            dataGridBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridBookings.Size = new System.Drawing.Size(860, 510);
            dataGridBookings.TabIndex = 5;
            dataGridBookings.CellClick += dataGridBookings_CellClick;
            // 
            // FormManageBooking
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 600);
            Controls.Add(btnConfirm);
            Controls.Add(btnComplete);
            Controls.Add(btnCancel);
            Controls.Add(btnDeleteBooking);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridBookings);
            Name = "FormManageBooking";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kelola Booking - AgroGrandong";
            ((System.ComponentModel.ISupportInitialize)dataGridBookings).EndInit();
            ResumeLayout(false);
        }
    }
}
