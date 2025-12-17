namespace AutoService.UI
{
    partial class ClientForm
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
            dataGridViewClients = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            grpEditor = new GroupBox();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtVehicle = new TextBox();
            lblVehicle = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).BeginInit();
            grpEditor.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewClients
            // 
            dataGridViewClients.AllowUserToAddRows = false;
            dataGridViewClients.AllowUserToDeleteRows = false;
            dataGridViewClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClients.Location = new Point(12, 42);
            dataGridViewClients.MultiSelect = false;
            dataGridViewClients.Name = "dataGridViewClients";
            dataGridViewClients.ReadOnly = true;
            dataGridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClients.Size = new Size(560, 360);
            dataGridViewClients.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(66, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 15);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(49, 15);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Пошук:";
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(578, 42);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 27);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Location = new Point(578, 75);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 27);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Редагувати";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(578, 108);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 27);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // grpEditor
            // 
            grpEditor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpEditor.Controls.Add(txtAddress);
            grpEditor.Controls.Add(lblAddress);
            grpEditor.Controls.Add(txtVehicle);
            grpEditor.Controls.Add(lblVehicle);
            grpEditor.Controls.Add(txtEmail);
            grpEditor.Controls.Add(lblEmail);
            grpEditor.Controls.Add(txtPhone);
            grpEditor.Controls.Add(lblPhone);
            grpEditor.Controls.Add(txtFullName);
            grpEditor.Controls.Add(lblFullName);
            grpEditor.Controls.Add(btnSave);
            grpEditor.Controls.Add(btnCancel);
            grpEditor.Location = new Point(578, 141);
            grpEditor.Name = "grpEditor";
            grpEditor.Size = new Size(319, 290);
            grpEditor.TabIndex = 6;
            grpEditor.TabStop = false;
            // 
            // txtVehicle
            // 
            txtVehicle.Location = new Point(12, 195);
            txtVehicle.Multiline = true;
            txtVehicle.Name = "txtVehicle";
            txtVehicle.PlaceholderText = "Марка, модель, номер (напр. Toyota Camry AA1234AA)";
            txtVehicle.Size = new Size(306, 27);
            txtVehicle.TabIndex = 11;
            // 
            // lblVehicle
            // 
            lblVehicle.AutoSize = true;
            lblVehicle.Location = new Point(12, 177);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(65, 15);
            lblVehicle.TabIndex = 10;
            lblVehicle.Text = "Транспорт:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(12, 152);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(306, 27);
            txtAddress.TabIndex = 9;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(12, 134);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(49, 15);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Адреса:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 107);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(306, 23);
            txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 89);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(12, 66);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(306, 23);
            txtPhone.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(12, 48);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(58, 15);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Телефон:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(12, 27);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(306, 23);
            txtFullName.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(12, 9);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(72, 15);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "ПІБ / Назва:";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(151, 226);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 27);
            btnSave.TabIndex = 10;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(232, 226);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 27);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 480);
            Controls.Add(grpEditor);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dataGridViewClients);
            MinimumSize = new Size(700, 420);
            Name = "ClientForm";
            Text = "Клієнти";
            Load += ClientForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).EndInit();
            grpEditor.ResumeLayout(false);
            grpEditor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewClients;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
