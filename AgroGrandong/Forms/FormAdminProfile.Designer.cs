namespace AgroGrandong.Forms
{
    partial class FormAdminProfile
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private Button btnSave;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            var lblTitle = new Label
            {
                Text = "Edit Profil Admin",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 122, 204),
                Location = new System.Drawing.Point(110, 15),
                AutoSize = true
            };
            // 
            var lblUser = new Label { Text = "Username:", Location = new System.Drawing.Point(20, 58), AutoSize = true };
            txtUsername.Location = new System.Drawing.Point(150, 55);
            txtUsername.Size = new System.Drawing.Size(240, 25);
            // 
            var lblName = new Label { Text = "Nama Lengkap:", Location = new System.Drawing.Point(20, 93), AutoSize = true };
            txtFullName.Location = new System.Drawing.Point(150, 90);
            txtFullName.Size = new System.Drawing.Size(240, 25);
            // 
            var lblPass = new Label { Text = "Password Baru:", Location = new System.Drawing.Point(20, 128), AutoSize = true };
            txtPassword.Location = new System.Drawing.Point(150, 125);
            txtPassword.Size = new System.Drawing.Size(240, 25);
            txtPassword.PasswordChar = '\u25CF';
            // 
            var lblConf = new Label { Text = "Konfirmasi:", Location = new System.Drawing.Point(20, 163), AutoSize = true };
            txtConfirm.Location = new System.Drawing.Point(150, 160);
            txtConfirm.Size = new System.Drawing.Size(240, 25);
            txtConfirm.PasswordChar = '\u25CF';
            // 
            var lblHint = new Label
            {
                Text = "* Kosongkan password jika tidak ingin mengubah",
                Location = new System.Drawing.Point(20, 195),
                ForeColor = System.Drawing.Color.Gray,
                AutoSize = true
            };
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(150, 225);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(240, 40);
            btnSave.Text = "Simpan";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = System.Drawing.Color.Gray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnBack.ForeColor = System.Drawing.Color.White;
            btnBack.Location = new System.Drawing.Point(20, 225);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(120, 40);
            btnBack.Text = "Kembali";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FormAdminProfile
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 285);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblName);
            Controls.Add(txtFullName);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(lblConf);
            Controls.Add(txtConfirm);
            Controls.Add(lblHint);
            Controls.Add(btnSave);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAdminProfile";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Profil Admin - AgroGrandong";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
