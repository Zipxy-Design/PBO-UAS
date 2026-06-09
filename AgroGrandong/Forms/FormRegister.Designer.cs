namespace AgroGrandong.Forms
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button btnRegister;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            txtFullName = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            btnRegister = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            var lblTitle = new Label
            {
                Text = "Daftar Akun Konsumen",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 122, 204),
                Location = new System.Drawing.Point(120, 15),
                AutoSize = true
            };
            // 
            var lblUser = new Label { Text = "Username:", Location = new System.Drawing.Point(20, 58), AutoSize = true };
            txtUsername.Location = new System.Drawing.Point(170, 55);
            txtUsername.Size = new System.Drawing.Size(250, 25);
            // 
            var lblPass = new Label { Text = "Password:", Location = new System.Drawing.Point(20, 93), AutoSize = true };
            txtPassword.Location = new System.Drawing.Point(170, 90);
            txtPassword.Size = new System.Drawing.Size(250, 25);
            txtPassword.PasswordChar = '\u25CF';
            // 
            var lblConf = new Label { Text = "Konfirmasi Password:", Location = new System.Drawing.Point(20, 128), AutoSize = true };
            txtConfirm.Location = new System.Drawing.Point(170, 125);
            txtConfirm.Size = new System.Drawing.Size(250, 25);
            txtConfirm.PasswordChar = '\u25CF';
            // 
            var lblName = new Label { Text = "Nama Lengkap:", Location = new System.Drawing.Point(20, 163), AutoSize = true };
            txtFullName.Location = new System.Drawing.Point(170, 160);
            txtFullName.Size = new System.Drawing.Size(250, 25);
            // 
            var lblPhone = new Label { Text = "Nomor HP:", Location = new System.Drawing.Point(20, 198), AutoSize = true };
            txtPhone.Location = new System.Drawing.Point(170, 195);
            txtPhone.Size = new System.Drawing.Size(250, 25);
            // 
            var lblAddr = new Label { Text = "Alamat:", Location = new System.Drawing.Point(20, 233), AutoSize = true };
            txtAddress.Location = new System.Drawing.Point(170, 230);
            txtAddress.Size = new System.Drawing.Size(250, 60);
            txtAddress.Multiline = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnRegister.ForeColor = System.Drawing.Color.White;
            btnRegister.Location = new System.Drawing.Point(170, 305);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new System.Drawing.Size(250, 40);
            btnRegister.Text = "DAFTAR";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = System.Drawing.Color.Gray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnBack.ForeColor = System.Drawing.Color.White;
            btnBack.Location = new System.Drawing.Point(20, 305);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(130, 40);
            btnBack.Text = "Kembali";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(450, 365);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(lblConf);
            Controls.Add(txtConfirm);
            Controls.Add(lblName);
            Controls.Add(txtFullName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblAddr);
            Controls.Add(txtAddress);
            Controls.Add(btnRegister);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Daftar Akun Konsumen - AgroGrandong";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
