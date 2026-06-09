namespace AgroGrandong.Forms
{
    partial class FormLogin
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
            labelTitle = new Label();
            labelUsername = new Label();
            textBoxUsername = new TextBox();
            labelPassword = new Label();
            textBoxPassword = new TextBox();
            buttonLogin = new Button();
            panelMain = new Panel();
            labelSubtitle = new Label();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitle.ForeColor = Color.FromArgb(0, 122, 204);
            labelTitle.Location = new Point(80, 30);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(209, 37);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "AgroGrandong";
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelUsername.Location = new Point(50, 120);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(71, 19);
            labelUsername.TabIndex = 2;
            labelUsername.Text = "Username";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxUsername.Location = new Point(50, 145);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(260, 25);
            textBoxUsername.TabIndex = 0;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelPassword.Location = new Point(50, 185);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(67, 19);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Password";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxPassword.Location = new Point(50, 210);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '●';
            textBoxPassword.Size = new Size(260, 25);
            textBoxPassword.TabIndex = 1;
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = Color.FromArgb(0, 122, 204);
            buttonLogin.Cursor = Cursors.Hand;
            buttonLogin.FlatAppearance.BorderSize = 0;
            buttonLogin.FlatStyle = FlatStyle.Flat;
            buttonLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLogin.ForeColor = Color.White;
            buttonLogin.Location = new Point(50, 260);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(260, 40);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "LOGIN";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // buttonRegister
            // 
            buttonRegister = new Button();
            buttonRegister.BackColor = Color.FromArgb(40, 167, 69);
            buttonRegister.Cursor = Cursors.Hand;
            buttonRegister.FlatAppearance.BorderSize = 0;
            buttonRegister.FlatStyle = FlatStyle.Flat;
            buttonRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonRegister.ForeColor = Color.White;
            buttonRegister.Location = new Point(50, 310);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(260, 30);
            buttonRegister.TabIndex = 3;
            buttonRegister.Text = "Belum punya akun? DAFTAR";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(labelTitle);
            panelMain.Controls.Add(buttonLogin);
            panelMain.Controls.Add(buttonRegister);
            panelMain.Controls.Add(labelSubtitle);
            panelMain.Controls.Add(textBoxPassword);
            panelMain.Controls.Add(labelUsername);
            panelMain.Controls.Add(labelPassword);
            panelMain.Controls.Add(textBoxUsername);
            panelMain.Location = new Point(40, 30);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(360, 370);
            panelMain.TabIndex = 7;
            panelMain.Paint += panelMain_Paint;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelSubtitle.ForeColor = Color.Gray;
            labelSubtitle.Location = new Point(35, 70);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(285, 19);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Sistem Penjadwalan Mesin Giling Padi Keliling";
            // 
            // FormLogin
            // 
            AcceptButton = buttonLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(440, 440);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - AgroGrandong";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Button buttonLogin;
        private System.Windows.Forms.Button buttonRegister;
        private System.Windows.Forms.Panel panelMain;
    }
}
