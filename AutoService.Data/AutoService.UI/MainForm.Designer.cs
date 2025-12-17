namespace AutoService.UI
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            mainMenuStrip = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            вийтиToolStripMenuItem = new ToolStripMenuItem();
            показатиВТаблиціToolStripMenuItem = new ToolStripMenuItem();
            клієнтиToolStripMenuItem = new ToolStripMenuItem();
            автоToolStripMenuItem = new ToolStripMenuItem();
            замовленняToolStripMenuItem = new ToolStripMenuItem();
            складToolStripMenuItem = new ToolStripMenuItem();
            фінансиToolStripMenuItem = new ToolStripMenuItem();
            звітиToolStripMenuItem = new ToolStripMenuItem();
            персоналToolStripMenuItem = new ToolStripMenuItem();
            налаштуванняToolStripMenuItem = new ToolStripMenuItem();
            проПрограмуToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            groupBox1 = new GroupBox();
            dashboardTab = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            quickAccessList = new ListBox();
            mainMenuStrip.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            dashboardTab.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, показатиВТаблиціToolStripMenuItem, налаштуванняToolStripMenuItem, проПрограмуToolStripMenuItem });
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Name = "mainMenuStrip";
            mainMenuStrip.Size = new Size(800, 24);
            mainMenuStrip.TabIndex = 0;
            mainMenuStrip.Text = "menuStrip1";
            mainMenuStrip.ItemClicked += menuStrip1_ItemClicked;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { вийтиToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // вийтиToolStripMenuItem
            // 
            вийтиToolStripMenuItem.Name = "вийтиToolStripMenuItem";
            вийтиToolStripMenuItem.Size = new Size(107, 22);
            вийтиToolStripMenuItem.Text = "Вийти";
            // 
            // показатиВТаблиціToolStripMenuItem
            // 
            показатиВТаблиціToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { клієнтиToolStripMenuItem, автоToolStripMenuItem, замовленняToolStripMenuItem, складToolStripMenuItem, фінансиToolStripMenuItem, звітиToolStripMenuItem, персоналToolStripMenuItem });
            показатиВТаблиціToolStripMenuItem.Name = "показатиВТаблиціToolStripMenuItem";
            показатиВТаблиціToolStripMenuItem.Size = new Size(124, 20);
            показатиВТаблиціToolStripMenuItem.Text = "Показати в таблиці";
            показатиВТаблиціToolStripMenuItem.Click += показатиВТаблиціToolStripMenuItem_Click;
            // 
            // клієнтиToolStripMenuItem
            // 
            клієнтиToolStripMenuItem.Name = "клієнтиToolStripMenuItem";
            клієнтиToolStripMenuItem.Size = new Size(142, 22);
            клієнтиToolStripMenuItem.Text = "Клієнти";
            // 
            // автоToolStripMenuItem
            // 
            автоToolStripMenuItem.Name = "автоToolStripMenuItem";
            автоToolStripMenuItem.Size = new Size(142, 22);
            автоToolStripMenuItem.Text = "Авто";
            // 
            // замовленняToolStripMenuItem
            // 
            замовленняToolStripMenuItem.Name = "замовленняToolStripMenuItem";
            замовленняToolStripMenuItem.Size = new Size(142, 22);
            замовленняToolStripMenuItem.Text = "Замовлення";
            // 
            // складToolStripMenuItem
            // 
            складToolStripMenuItem.Name = "складToolStripMenuItem";
            складToolStripMenuItem.Size = new Size(142, 22);
            складToolStripMenuItem.Text = "Склад";
            // 
            // фінансиToolStripMenuItem
            // 
            фінансиToolStripMenuItem.Name = "фінансиToolStripMenuItem";
            фінансиToolStripMenuItem.Size = new Size(142, 22);
            фінансиToolStripMenuItem.Text = "Фінанси";
            // 
            // звітиToolStripMenuItem
            // 
            звітиToolStripMenuItem.Name = "звітиToolStripMenuItem";
            звітиToolStripMenuItem.Size = new Size(142, 22);
            звітиToolStripMenuItem.Text = "Звіти";
            // 
            // персоналToolStripMenuItem
            // 
            персоналToolStripMenuItem.Name = "персоналToolStripMenuItem";
            персоналToolStripMenuItem.Size = new Size(142, 22);
            персоналToolStripMenuItem.Text = "Персонал ";
            // 
            // налаштуванняToolStripMenuItem
            // 
            налаштуванняToolStripMenuItem.Name = "налаштуванняToolStripMenuItem";
            налаштуванняToolStripMenuItem.Size = new Size(101, 20);
            налаштуванняToolStripMenuItem.Text = "Налаштування";
            // 
            // проПрограмуToolStripMenuItem
            // 
            проПрограмуToolStripMenuItem.Name = "проПрограмуToolStripMenuItem";
            проПрограмуToolStripMenuItem.Size = new Size(99, 20);
            проПрограмуToolStripMenuItem.Text = "Про програму";
            проПрограмуToolStripMenuItem.Click += проПрограмуToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton2 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButton1.ForeColor = SystemColors.Desktop;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(95, 22);
            toolStripButton1.Text = "Новий клієнт +";
            toolStripButton1.Click += NewClient_Click;
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(119, 22);
            toolStripButton2.Text = "Нове замовлення +";
            toolStripButton2.Click += NewOrder_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dashboardTab);
            groupBox1.Controls.Add(quickAccessList);
            groupBox1.Location = new Point(0, 52);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(211, 321);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Швидкий Доступ";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // dashboardTab
            // 
            dashboardTab.Controls.Add(tabPage1);
            dashboardTab.Controls.Add(tabPage2);
            dashboardTab.Controls.Add(tabPage3);
            dashboardTab.Dock = DockStyle.Fill;
            dashboardTab.Location = new Point(3, 19);
            dashboardTab.Name = "dashboardTab";
            dashboardTab.SelectedIndex = 0;
            dashboardTab.Size = new Size(205, 299);
            dashboardTab.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(197, 271);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Панель керування";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(197, 271);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Клієнти";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(197, 271);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Замовлення";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // quickAccessList
            // 
            quickAccessList.Dock = DockStyle.Fill;
            quickAccessList.Font = new Font("Segoe UI", 10F);
            quickAccessList.FormattingEnabled = true;
            quickAccessList.Location = new Point(3, 19);
            quickAccessList.Name = "quickAccessList";
            quickAccessList.Size = new Size(205, 299);
            quickAccessList.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(toolStrip1);
            Controls.Add(mainMenuStrip);
            MainMenuStrip = mainMenuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AutoServicePRO";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            dashboardTab.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private GroupBox groupBox1;
        private ListBox quickAccessList;
        private TabControl dashboardTab;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private ToolStripMenuItem показатиВТаблиціToolStripMenuItem;
        private ToolStripMenuItem клієнтиToolStripMenuItem;
        private ToolStripMenuItem автоToolStripMenuItem;
        private ToolStripMenuItem замовленняToolStripMenuItem;
        private ToolStripMenuItem складToolStripMenuItem;
        private ToolStripMenuItem фінансиToolStripMenuItem;
        private ToolStripMenuItem звітиToolStripMenuItem;
        private ToolStripMenuItem персоналToolStripMenuItem;
        private ToolStripMenuItem налаштуванняToolStripMenuItem;
        private ToolStripMenuItem проПрограмуToolStripMenuItem;
        private ToolStripMenuItem вийтиToolStripMenuItem;
    }
}