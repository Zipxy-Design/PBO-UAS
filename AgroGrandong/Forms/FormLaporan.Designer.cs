namespace AgroGrandong.Forms
{
    partial class FormLaporan
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridLaporan;
        private Button btnRefresh;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridLaporan = new DataGridView();
            btnRefresh = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridLaporan).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(280, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Laporan Booking && Pendapatan";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Location = new System.Drawing.Point(20, 50);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(120, 35);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridLaporan
            // 
            dataGridLaporan.AllowUserToAddRows = false;
            dataGridLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridLaporan.Location = new System.Drawing.Point(20, 100);
            dataGridLaporan.MultiSelect = false;
            dataGridLaporan.Name = "dataGridLaporan";
            dataGridLaporan.ReadOnly = true;
            dataGridLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridLaporan.Size = new System.Drawing.Size(760, 380);
            dataGridLaporan.TabIndex = 2;
            // 
            // FormLaporan
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 500);
            Controls.Add(lblTitle);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridLaporan);
            Name = "FormLaporan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Laporan - AgroGrandong";
            ((System.ComponentModel.ISupportInitialize)dataGridLaporan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
