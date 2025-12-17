namespace AutoService.UI
{
    partial class AddOrdersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelClient = new Label();
            comboClient = new ComboBox();
            labelCar = new Label();
            comboCar = new ComboBox();
            btnAddService = new Button();
            btnAddPart = new Button();
            gridParts = new DataGridView();
            gridServices = new DataGridView();
            labelSum = new Label();
            labelTotal = new Label();
            textNotes = new TextBox();
            labelNotes = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)gridParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridServices).BeginInit();
            SuspendLayout();
            // 
            // labelClient
            // 
            labelClient.AutoSize = true;
            labelClient.Location = new Point(12, 9);
            labelClient.Name = "labelClient";
            labelClient.Size = new Size(42, 15);
            labelClient.TabIndex = 0;
            labelClient.Text = "Клієнт";
            // 
            // comboClient
            // 
            comboClient.FormattingEnabled = true;
            comboClient.Location = new Point(12, 27);
            comboClient.Name = "comboClient";
            comboClient.Size = new Size(200, 23);
            comboClient.TabIndex = 1;
            comboClient.DropDownStyle = ComboBoxStyle.DropDownList;
            comboClient.SelectedIndexChanged += comboClient_SelectedIndexChanged;
            // 
            // labelCar
            // 
            labelCar.AutoSize = true;
            labelCar.Location = new Point(250, 9);
            labelCar.Name = "labelCar";
            labelCar.Size = new Size(33, 15);
            labelCar.TabIndex = 2;
            labelCar.Text = "Авто";
            // 
            // comboCar
            // 
            comboCar.FormattingEnabled = true;
            comboCar.Location = new Point(250, 27);
            comboCar.Name = "comboCar";
            comboCar.Size = new Size(200, 23);
            comboCar.TabIndex = 3;
            comboCar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCar.SelectedIndexChanged += comboCar_SelectedIndexChanged;
            // 
            // btnAddService
            // 
            btnAddService.Location = new Point(12, 70);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(121, 23);
            btnAddService.TabIndex = 4;
            btnAddService.Text = "Додати послугу";
            btnAddService.UseVisualStyleBackColor = true;
            btnAddService.Click += btnAddService_Click;
            // 
            // btnAddPart
            // 
            btnAddPart.Location = new Point(413, 70);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(135, 23);
            btnAddPart.TabIndex = 5;
            btnAddPart.Text = "Додати Запчастину";
            btnAddPart.UseVisualStyleBackColor = true;
            btnAddPart.Click += btnAddPart_Click;
            // 
            // gridParts
            // 
            gridParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridParts.Location = new Point(413, 99);
            gridParts.Name = "gridParts";
            gridParts.Size = new Size(351, 150);
            gridParts.TabIndex = 6;
            gridParts.CellContentClick += gridParts_CellContentClick;
            // 
            // gridServices
            // 
            gridServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridServices.Location = new Point(12, 99);
            gridServices.Name = "gridServices";
            gridServices.Size = new Size(314, 150);
            gridServices.TabIndex = 7;
            gridServices.CellContentClick += gridServices_CellContentClick;
            // 
            // labelSum
            // 
            labelSum.AutoSize = true;
            labelSum.Location = new Point(34, 280);
            labelSum.Name = "labelSum";
            labelSum.Size = new Size(36, 15);
            labelSum.TabIndex = 8;
            labelSum.Text = "Сума";
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Location = new Point(74, 280);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(35, 15);
            labelTotal.TabIndex = 9;
            labelTotal.Text = "0 грн";
            // 
            // textNotes
            // 
            textNotes.Location = new Point(423, 312);
            textNotes.Multiline = true;
            textNotes.Name = "textNotes";
            textNotes.Size = new Size(365, 91);
            textNotes.TabIndex = 10;
            // 
            // labelNotes
            // 
            labelNotes.AutoSize = true;
            labelNotes.Location = new Point(423, 294);
            labelNotes.Name = "labelNotes";
            labelNotes.Size = new Size(60, 15);
            labelNotes.TabIndex = 11;
            labelNotes.Text = "Примітки";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(34, 341);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 12;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(164, 341);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddOrdersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 420);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(labelNotes);
            Controls.Add(textNotes);
            Controls.Add(labelTotal);
            Controls.Add(labelSum);
            Controls.Add(gridServices);
            Controls.Add(gridParts);
            Controls.Add(btnAddPart);
            Controls.Add(btnAddService);
            Controls.Add(comboCar);
            Controls.Add(labelCar);
            Controls.Add(comboClient);
            Controls.Add(labelClient);
            Name = "AddOrdersForm";
            Text = "Нове Замовлення";
            Load += AddOrdersForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridServices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelClient;
        private ComboBox comboClient;
        private Label labelCar;
        private ComboBox comboCar;
        private Button btnAddService;
        private Button btnAddPart;
        private DataGridView gridParts;
        private DataGridView gridServices;
        private Label labelSum;
        private Label labelTotal;
        private TextBox textNotes;
        private Label labelNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}