using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace AutoService.UI
{
    public partial class AddOrdersForm : Form
    {
        private decimal _totalAmount = 0;

        public AddOrdersForm()
        {
            InitializeComponent();
        }

        private void AddOrdersForm_Load(object sender, EventArgs e)
        {
            LoadClients();
            SetupGrids();
        }

        private void LoadClients()
        {
            try
            {
                comboClient.DataSource = null;
                using (var db = new AppDbContext())
                {
                    var clients = db.Clients.OrderBy(c => c.FullName).ToList();
                    if (clients.Count > 0)
                    {
                        comboClient.DataSource = new BindingSource(clients, null);
                        comboClient.DisplayMember = "FullName";
                        comboClient.ValueMember = "ClientId";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження клієнтів: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClientCars(int clientId)
        {
            try
            {
                comboCar.DataSource = null;
                using (var db = new AppDbContext())
                {
                    var cars = db.ClientCars.Where(c => c.ClientId == clientId).ToList();
                    if (cars.Count > 0)
                    {
                        comboCar.DataSource = new BindingSource(cars, null);
                        comboCar.DisplayMember = "CarDisplay";
                        comboCar.ValueMember = "ClientCarId";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка Завантаження автомобілів: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGrids()
        {
            SetupGrid(gridServices, "Послуга");
            SetupGrid(gridParts, "Запчастина");
        }

        private void SetupGrid(DataGridView grid, string itemType)
        {
            grid.Columns.Clear();
            grid.Columns.Add("Name", itemType);
            grid.Columns.Add("Quantity", "К-сть");
            grid.Columns.Add("Price", "Ціна (грн)");
            grid.Columns.Add("Total", "Сума (грн)");
            grid.Columns.Add("Id", "ID");

            grid.Columns["Total"].ReadOnly = true;
            grid.Columns["Id"].Visible = false;
            grid.Columns["Quantity"].Width = 50;
            grid.Columns["Price"].Width = 80;
            grid.Columns["Total"].Width = 80;
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var services = db.ServiceCatalogs.Where(s => s.IsActive).ToList();

                    if (services.Count == 0)
                    {
                        MessageBox.Show("Немає доступних послуг", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    using (var selectForm = new SelectServiceForm(services))
                    {
                        if (selectForm.ShowDialog() == DialogResult.OK)
                        {
                            var service = selectForm.SelectedService;
                            int quantity = selectForm.Quantity;
                            decimal price = service.BasePrice;
                            decimal total = quantity * price;

                            gridServices.Rows.Add(
                                service.Name,
                                quantity,
                                price.ToString("F2"),
                                total.ToString("F2"),
                                service.ServiceId
                            );

                            UpdateTotal();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання послуги: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var parts = db.Parts.Where(p => p.QuantityInStock > 0).ToList();

                    if (parts.Count == 0)
                    {
                        MessageBox.Show("Немає запчастин на складі", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    using (var selectForm = new SelectPartForm(parts))
                    {
                        if (selectForm.ShowDialog() == DialogResult.OK)
                        {
                            var part = selectForm.SelectedPart;
                            decimal quantity = selectForm.Quantity;
                            decimal price = part.RetailPrice;
                            decimal total = quantity * price;

                            gridParts.Rows.Add(
                                part.Name,
                                quantity,
                                price.ToString("F2"),
                                total.ToString("F2"),
                                part.PartId
                            );

                            UpdateTotal();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання запчастини: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboClient.SelectedIndex != -1)
            {
                try
                {
                    var selectedItem = comboClient.SelectedItem as Client;
                    if (selectedItem != null)
                    {
                        int clientId = selectedItem.ClientId;
                        LoadClientCars(clientId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comboCar_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void gridServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 || e.ColumnIndex == 1)
            {
                RecalculateRowTotal(gridServices, e.RowIndex);
            }
        }

        private void gridParts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 || e.ColumnIndex == 1)
            {
                RecalculateRowTotal(gridParts, e.RowIndex);
            }
        }

        private void RecalculateRowTotal(DataGridView grid, int rowIndex)
        {
            try
            {
                var row = grid.Rows[rowIndex];
                if (decimal.TryParse(row.Cells[1].Value?.ToString() ?? "0", out decimal quantity) &&
                    decimal.TryParse(row.Cells[2].Value?.ToString() ?? "0", out decimal price))
                {
                    decimal total = quantity * price;
                    row.Cells[3].Value = total.ToString("F2");
                    UpdateTotal();
                }
            }
            catch { }
        }

        private void UpdateTotal()
        {
            _totalAmount = 0;

            foreach (DataGridViewRow row in gridServices.Rows)
            {
                if (decimal.TryParse(row.Cells[3].Value?.ToString() ?? "0", out decimal serviceTotal))
                {
                    _totalAmount += serviceTotal;
                }
            }

            foreach (DataGridViewRow row in gridParts.Rows)
            {
                if (decimal.TryParse(row.Cells[3].Value?.ToString() ?? "0", out decimal partTotal))
                {
                    _totalAmount += partTotal;
                }
            }

            labelTotal.Text = _totalAmount.ToString("F2") + " грн";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    if (gridServices.Rows.Count == 0 && gridParts.Rows.Count == 0)
                    {
                        MessageBox.Show("Додайте хоча б одну послугу або запчастину", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var selectedClient = comboClient.SelectedItem as Client;
                    var selectedCar = comboCar.SelectedItem as ClientCar;

                    if (selectedClient == null || selectedCar == null)
                    {
                        MessageBox.Show("Виберіть клієнта та автомобіль", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int clientId = selectedClient.ClientId;
                    int clientCarId = selectedCar.ClientCarId;

                    var order = new Order
                    {
                        OrderNumber = GenerateOrderNumber(),
                        ClientId = clientId,
                        ClientCarId = clientCarId,
                        ManagerId = GetCurrentManagerId(),
                        Status = "Прийнято",
                        CreatedAt = DateTime.Now,
                        TotalAmount = _totalAmount,
                        Notes = textNotes.Text
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (DataGridViewRow row in gridServices.Rows)
                    {
                        int serviceId = int.Parse(row.Cells[4].Value?.ToString() ?? "1");
                        var orderService = new OrderService
                        {
                            OrderId = order.OrderId,
                            ServiceId = serviceId,
                            Quantity = (int)decimal.Parse(row.Cells[1].Value?.ToString() ?? "1"),
                            UnitPrice = decimal.Parse(row.Cells[2].Value?.ToString() ?? "0")
                        };
                        db.OrderServices.Add(orderService);
                    }

                    foreach (DataGridViewRow row in gridParts.Rows)
                    {
                        int partId = int.Parse(row.Cells[4].Value?.ToString() ?? "1");
                        var orderPart = new OrderPart
                        {
                            OrderId = order.OrderId,
                            PartId = partId,
                            Quantity = decimal.Parse(row.Cells[1].Value?.ToString() ?? "1"),
                            UnitPrice = decimal.Parse(row.Cells[2].Value?.ToString() ?? "0")
                        };
                        db.OrderParts.Add(orderPart);
                    }

                    db.SaveChanges();

                    MessageBox.Show($"Замовлення #{order.OrderNumber} успішно створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні замовлення: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateForm()
        {
            if (comboClient.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть клієнта", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboClient.Focus();
                return false;
            }

            if (comboCar.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть автомобіль", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboCar.Focus();
                return false;
            }

            return true;
        }

        private string GenerateOrderNumber()
        {
            return DateTime.Now.ToString("yyyyMMddHHmm");
        }

        private int GetCurrentManagerId()
        {
            return 1;
        }
    }

    public partial class SelectServiceForm : Form
    {
        private List<ServiceCatalog> _services;
        public ServiceCatalog SelectedService { get; private set; }
        public int Quantity { get; private set; } = 1;

        public SelectServiceForm(List<ServiceCatalog> services)
        {
            _services = services;
            InitializeSelectServiceForm();
        }

        private void InitializeSelectServiceForm()
        {
            this.Text = "Обрати послугу";
            this.Size = new Size(450, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;

            ListBox listServices = new ListBox
            {
                Dock = DockStyle.Top,
                Height = 80,
                DataSource = _services,
                DisplayMember = "ToString",
                ValueMember = "ServiceId"
            };

            Label lblQuantity = new Label
            {
                Text = "Кількість:",
                Location = new Point(10, 90),
                Size = new Size(80, 25)
            };

            NumericUpDown numQuantity = new NumericUpDown
            {
                Location = new Point(100, 90),
                Size = new Size(100, 25),
                Value = 1,
                Minimum = 1,
                Maximum = 100
            };

            Button btnOk = new Button
            {
                Text = "Обрати",
                Location = new Point(250, 90),
                Size = new Size(80, 25),
                DialogResult = DialogResult.OK
            };
            btnOk.Click += (s, e) =>
            {
                if (listServices.SelectedItem != null)
                {
                    SelectedService = (ServiceCatalog)listServices.SelectedItem;
                    Quantity = (int)numQuantity.Value;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Виберіть послугу", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            Button btnCancel = new Button
            {
                Text = "Скасувати",
                Location = new Point(340, 90),
                Size = new Size(80, 25),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(listServices);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(numQuantity);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }
    }

    public partial class SelectPartForm : Form
    {
        private List<Part> _parts;
        public Part SelectedPart { get; private set; }
        public decimal Quantity { get; private set; } = 1;

        public SelectPartForm(List<Part> parts)
        {
            _parts = parts;
            InitializeSelectPartForm();
        }

        private void InitializeSelectPartForm()
        {
            this.Text = "Обрати запчастину";
            this.Size = new Size(450, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;

            ListBox listParts = new ListBox
            {
                Dock = DockStyle.Top,
                Height = 80,
                DataSource = _parts,
                DisplayMember = "ToString",
                ValueMember = "PartId"
            };

            Label lblQuantity = new Label
            {
                Text = "Кількість:",
                Location = new Point(10, 90),
                Size = new Size(80, 25)
            };

            NumericUpDown numQuantity = new NumericUpDown
            {
                Location = new Point(100, 90),
                Size = new Size(100, 25),
                Value = 1,
                Minimum = 1,
                Maximum = 1000,
                DecimalPlaces = 2
            };

            Button btnOk = new Button
            {
                Text = "Обрати",
                Location = new Point(250, 90),
                Size = new Size(80, 25),
                DialogResult = DialogResult.OK
            };
            btnOk.Click += (s, e) =>
            {
                if (listParts.SelectedItem != null)
                {
                    SelectedPart = (Part)listParts.SelectedItem;
                    Quantity = numQuantity.Value;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Виберіть запчастину", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            Button btnCancel = new Button
            {
                Text = "Скасувати",
                Location = new Point(340, 90),
                Size = new Size(80, 25),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(listParts);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(numQuantity);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }
    }
}
