using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoService.UI
{
    public partial class MainForm : Form
    {
        private ToolTip _qrToolTip;

        public MainForm()
        {
            InitializeComponent();
        }

        private void NewClient_Click(object sender, EventArgs e)
        {
            ClientForm clientForm = new ClientForm();
            clientForm.ShowDialog();
        }

        private void NewOrder_Click(object sender, EventArgs e)
        {
            AddOrdersForm orderForm = new AddOrdersForm();
            orderForm.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {

        }
        private void RenameTabPages()
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void замовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void показатиВТаблиціToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewForm form = new DataGridViewForm();
            form.ShowDialog();
        }

        private void проПрограмуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Більший QR у правому нижньому куті
            PictureBox smallQR = new PictureBox
            {
                Size = new Size(200, 200),
                Location = new Point(this.ClientSize.Width - 220, this.ClientSize.Height - 220),
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // Генеруємо QR з вищою якістю
            string qrData = "https://github.com/Usernamik/qrcode/tree/main";
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.H))
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
                smallQR.Image = qrCode.GetGraphic(20);
            }

            // Подія кліку
            smallQR.Click += (s, e) => ShowAboutInfo();

            // Підказка
            _qrToolTip = new ToolTip();
            _qrToolTip.SetToolTip(smallQR, "Скануйте QR для інформації про автосервіс");

            this.Controls.Add(smallQR);
            smallQR.BringToFront();
        }

        private void ShowAboutInfo()
        {
            Form aboutForm = new Form();
            aboutForm.ShowDialog();
        }
    }
}


