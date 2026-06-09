namespace AgroGrandong.Forms
{
    partial class FormBookSchedule
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblScheduleInfo;
        private TextBox txtWeight;
        private TextBox txtNotes;
        private Button btnSubmit;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblScheduleInfo = new Label();
            txtWeight = new TextBox();
            txtNotes = new TextBox();
            btnSubmit = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblScheduleInfo
            // 
            lblScheduleInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblScheduleInfo.Location = new System.Drawing.Point(20, 20);
            lblScheduleInfo.Name = "lblScheduleInfo";
            lblScheduleInfo.Size = new System.Drawing.Size(380, 80);
            lblScheduleInfo.Text = "Info Jadwal";
            // 
            var lblWeight = new Label { Text = "Estimasi Berat (kg):", Location = new System.Drawing.Point(20, 113), AutoSize = true };
            txtWeight.Location = new System.Drawing.Point(170, 110);
            txtWeight.Size = new System.Drawing.Size(150, 25);
            // 
            var lblNotes = new Label { Text = "Catatan:", Location = new System.Drawing.Point(20, 148), AutoSize = true };
            txtNotes.Location = new System.Drawing.Point(20, 170);
            txtNotes.Size = new System.Drawing.Size(380, 60);
            txtNotes.Multiline = true;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSubmit.ForeColor = System.Drawing.Color.White;
            btnSubmit.Location = new System.Drawing.Point(20, 245);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new System.Drawing.Size(120, 35);
            btnSubmit.Text = "Booking";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = System.Drawing.Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(150, 245);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormBookSchedule
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 300);
            Controls.Add(lblScheduleInfo);
            Controls.Add(lblWeight);
            Controls.Add(txtWeight);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSubmit);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormBookSchedule";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Booking Jadwal - AgroGrandong";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
