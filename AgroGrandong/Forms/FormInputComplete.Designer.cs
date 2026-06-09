namespace AgroGrandong.Forms
{
    partial class FormInputComplete
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtWeight;
        private TextBox txtPrice;
        private Label lblHint;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtWeight = new TextBox();
            txtPrice = new TextBox();
            lblHint = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            var lblW = new Label { Text = "Berat Aktual (kg):", Location = new System.Drawing.Point(20, 23), AutoSize = true };
            txtWeight.Location = new System.Drawing.Point(160, 20);
            txtWeight.Size = new System.Drawing.Size(150, 25);
            txtWeight.TextChanged += txtWeight_TextChanged;
            // 
            var lblP = new Label { Text = "Total Harga (Rp):", Location = new System.Drawing.Point(20, 58), AutoSize = true };
            txtPrice.Location = new System.Drawing.Point(160, 55);
            txtPrice.Size = new System.Drawing.Size(150, 25);
            txtPrice.ReadOnly = true;
            txtPrice.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.ForeColor = System.Drawing.Color.Gray;
            lblHint.Location = new System.Drawing.Point(20, 90);
            lblHint.Name = "lblHint";
            lblHint.Size = new System.Drawing.Size(200, 15);
            lblHint.Text = "* Otomatis: berat x harga/kg";
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(20, 130);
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
            btnCancel.Location = new System.Drawing.Point(150, 130);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormInputComplete
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(340, 185);
            Controls.Add(lblW);
            Controls.Add(txtWeight);
            Controls.Add(lblP);
            Controls.Add(txtPrice);
            Controls.Add(lblHint);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormInputComplete";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Selesaikan Booking";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
