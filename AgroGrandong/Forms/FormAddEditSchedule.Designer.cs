namespace AgroGrandong.Forms
{
    partial class FormAddEditSchedule
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtLocation;
        private TextBox txtAddress;
        private TextBox txtCapacity;
        private TextBox txtPrice;
        private TextBox txtNotes;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;
        private Label lblLoc;
        private Label lblAddr;
        private Label lblDate;
        private Label lblStart;
        private Label lblEnd;
        private Label lblCap;
        private Label lblPrice;
        private Label lblStatus;
        private Label lblNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtLocation = new TextBox();
            txtAddress = new TextBox();
            txtCapacity = new TextBox();
            txtPrice = new TextBox();
            txtNotes = new TextBox();
            dtpDate = new DateTimePicker();
            dtpStartTime = new DateTimePicker();
            dtpEndTime = new DateTimePicker();
            cmbStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblLoc = new Label();
            lblAddr = new Label();
            lblDate = new Label();
            lblStart = new Label();
            lblEnd = new Label();
            lblCap = new Label();
            lblPrice = new Label();
            lblStatus = new Label();
            lblNotes = new Label();
            SuspendLayout();
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Location = new System.Drawing.Point(20, 23);
            lblLoc.Name = "lblLoc";
            lblLoc.Text = "Lokasi:";
            // 
            // txtLocation
            // 
            txtLocation.Location = new System.Drawing.Point(140, 20);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new System.Drawing.Size(290, 25);
            // 
            // lblAddr
            // 
            lblAddr.AutoSize = true;
            lblAddr.Location = new System.Drawing.Point(20, 58);
            lblAddr.Name = "lblAddr";
            lblAddr.Text = "Alamat:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new System.Drawing.Point(140, 55);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new System.Drawing.Size(290, 50);
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new System.Drawing.Point(20, 118);
            lblDate.Name = "lblDate";
            lblDate.Text = "Tanggal:";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(140, 115);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(200, 25);
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new System.Drawing.Point(20, 153);
            lblStart.Name = "lblStart";
            lblStart.Text = "Waktu Mulai:";
            // 
            // dtpStartTime
            // 
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new System.Drawing.Point(140, 150);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new System.Drawing.Size(140, 25);
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new System.Drawing.Point(20, 188);
            lblEnd.Name = "lblEnd";
            lblEnd.Text = "Waktu Selesai:";
            // 
            // dtpEndTime
            // 
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new System.Drawing.Point(140, 185);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new System.Drawing.Size(140, 25);
            // 
            // lblCap
            // 
            lblCap.AutoSize = true;
            lblCap.Location = new System.Drawing.Point(20, 223);
            lblCap.Name = "lblCap";
            lblCap.Text = "Kapasitas:";
            // 
            // txtCapacity
            // 
            txtCapacity.Location = new System.Drawing.Point(140, 220);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new System.Drawing.Size(100, 25);
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new System.Drawing.Point(20, 258);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Harga/Kg:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new System.Drawing.Point(140, 255);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(150, 25);
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(20, 293);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "available", "full", "cancelled", "completed" });
            cmbStatus.Location = new System.Drawing.Point(140, 290);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(150, 25);
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new System.Drawing.Point(20, 328);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Keterangan:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new System.Drawing.Point(140, 325);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new System.Drawing.Size(290, 50);
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(140, 390);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(120, 35);
            btnSave.Text = "Simpan";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = System.Drawing.Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(270, 390);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormAddEditSchedule
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 445);
            Controls.Add(lblLoc);
            Controls.Add(txtLocation);
            Controls.Add(lblAddr);
            Controls.Add(txtAddress);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblStart);
            Controls.Add(dtpStartTime);
            Controls.Add(lblEnd);
            Controls.Add(dtpEndTime);
            Controls.Add(lblCap);
            Controls.Add(txtCapacity);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAddEditSchedule";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tambah Jadwal";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
