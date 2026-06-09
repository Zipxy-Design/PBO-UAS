namespace AgroGrandong.Forms
{
    partial class FormManageSchedule
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridSchedules;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridSchedules = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridSchedules).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(20, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(120, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Tambah";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnEdit.ForeColor = System.Drawing.Color.White;
            btnEdit.Location = new System.Drawing.Point(150, 20);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(120, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(280, 20);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(120, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Hapus";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Location = new System.Drawing.Point(410, 20);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(120, 35);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridSchedules
            // 
            dataGridSchedules.AllowUserToAddRows = false;
            dataGridSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridSchedules.Location = new System.Drawing.Point(20, 70);
            dataGridSchedules.MultiSelect = false;
            dataGridSchedules.Name = "dataGridSchedules";
            dataGridSchedules.ReadOnly = true;
            dataGridSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridSchedules.Size = new System.Drawing.Size(860, 500);
            dataGridSchedules.TabIndex = 4;
            dataGridSchedules.CellClick += dataGridSchedules_CellClick;
            // 
            // FormManageSchedule
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 600);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridSchedules);
            Name = "FormManageSchedule";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kelola Jadwal - AgroGrandong";
            ((System.ComponentModel.ISupportInitialize)dataGridSchedules).EndInit();
            ResumeLayout(false);
        }
    }
}
