namespace AutoService.UI
{
    partial class DataGridViewForm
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
            pnlTop = new Panel();
            btnExport = new Button();
            btnRefresh = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            cmbTableSelect = new ComboBox();
            lblTable = new Label();
            dataGridView1 = new DataGridView();
            pnlBottom = new Panel();
            lblTotalPages = new Label();
            label1 = new Label();
            txtPage = new TextBox();
            btnLastPage = new Button();
            btnNextPage = new Button();
            btnPreviousPage = new Button();
            btnFirstPage = new Button();
            lblStatus = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnExport);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(cmbTableSelect);
            pnlTop.Controls.Add(lblTable);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(10);
            pnlTop.Size = new Size(1200, 60);
            pnlTop.TabIndex = 0;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(925, 17);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(80, 26);
            btnExport.TabIndex = 5;
            btnExport.Text = "Експорт";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += BtnExport_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(845, 17);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(74, 26);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Оновити";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(765, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(74, 26);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(545, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Пошук...";
            txtSearch.Size = new Size(214, 23);
            txtSearch.TabIndex = 2;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // cmbTableSelect
            // 
            cmbTableSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTableSelect.FormattingEnabled = true;
            cmbTableSelect.Location = new Point(255, 17);
            cmbTableSelect.Name = "cmbTableSelect";
            cmbTableSelect.Size = new Size(200, 23);
            cmbTableSelect.TabIndex = 1;
            cmbTableSelect.SelectedIndexChanged += CmbTableSelect_SelectedIndexChanged;
            // 
            // lblTable
            // 
            lblTable.AutoSize = true;
            lblTable.Location = new Point(10, 20);
            lblTable.Name = "lblTable";
            lblTable.Size = new Size(60, 15);
            lblTable.TabIndex = 0;
            lblTable.Text = "Таблиця:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 60);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1200, 340);
            dataGridView1.TabIndex = 1;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(lblTotalPages);
            pnlBottom.Controls.Add(label1);
            pnlBottom.Controls.Add(txtPage);
            pnlBottom.Controls.Add(btnLastPage);
            pnlBottom.Controls.Add(btnNextPage);
            pnlBottom.Controls.Add(btnPreviousPage);
            pnlBottom.Controls.Add(btnFirstPage);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 400);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(10);
            pnlBottom.Size = new Size(1200, 50);
            pnlBottom.TabIndex = 2;
            // 
            // lblTotalPages
            // 
            lblTotalPages.AutoSize = true;
            lblTotalPages.Location = new Point(700, 18);
            lblTotalPages.Name = "lblTotalPages";
            lblTotalPages.Size = new Size(13, 15);
            lblTotalPages.TabIndex = 7;
            lblTotalPages.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(680, 18);
            label1.Name = "label1";
            label1.Size = new Size(19, 15);
            label1.TabIndex = 6;
            label1.Text = " з ";
            // 
            // txtPage
            // 
            txtPage.Location = new Point(640, 15);
            txtPage.Name = "txtPage";
            txtPage.Size = new Size(35, 23);
            txtPage.TabIndex = 5;
            txtPage.Text = "1";
            txtPage.TextAlign = HorizontalAlignment.Center;
            // 
            // btnLastPage
            // 
            btnLastPage.Location = new Point(590, 15);
            btnLastPage.Name = "btnLastPage";
            btnLastPage.Size = new Size(44, 23);
            btnLastPage.TabIndex = 4;
            btnLastPage.Text = ">>|";
            btnLastPage.UseVisualStyleBackColor = true;
            btnLastPage.Click += BtnLastPage_Click;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(540, 15);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(44, 23);
            btnNextPage.TabIndex = 3;
            btnNextPage.Text = ">";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += BtnNextPage_Click;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new Point(490, 15);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(44, 23);
            btnPreviousPage.TabIndex = 2;
            btnPreviousPage.Text = "<";
            btnPreviousPage.UseVisualStyleBackColor = true;
            btnPreviousPage.Click += BtnPreviousPage_Click;
            // 
            // btnFirstPage
            // 
            btnFirstPage.Location = new Point(440, 15);
            btnFirstPage.Name = "btnFirstPage";
            btnFirstPage.Size = new Size(44, 23);
            btnFirstPage.TabIndex = 1;
            btnFirstPage.Text = "|<";
            btnFirstPage.UseVisualStyleBackColor = true;
            btnFirstPage.Click += BtnFirstPage_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(96, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Завантажено: 0";
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.DoWork += BackgroundWorker1_DoWork;
            backgroundWorker1.RunWorkerCompleted += BackgroundWorker1_RunWorkerCompleted;
            // 
            // DataGridViewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 450);
            Controls.Add(dataGridView1);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Name = "DataGridViewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Перегляд даних";
            Load += DataGridViewForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnExport;
        private Button btnRefresh;
        private Button btnSearch;
        private TextBox txtSearch;
        private ComboBox cmbTableSelect;
        private Label lblTable;
        private DataGridView dataGridView1;
        private Panel pnlBottom;
        private Label lblTotalPages;
        private Label label1;
        private TextBox txtPage;
        private Button btnLastPage;
        private Button btnNextPage;
        private Button btnPreviousPage;
        private Button btnFirstPage;
        private Label lblStatus;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
