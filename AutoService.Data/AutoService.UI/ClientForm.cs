using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AutoService.Services.Services;
using AutoService.Services.DTOs;

namespace AutoService.UI
{
    public partial class ClientForm : Form
    {
        private ClientService clientService;
        private BindingSource clientsBinding = new BindingSource();
        private bool isEditing = false;
        private int editingClientId = 0;

        public ClientForm()
        {
            InitializeComponent();
            clientService = new ClientService();
            LoadClients();
            SetEditingEnabled(false);
        }

        private void LoadClients()
        {
            try
            {
                var clients = clientService.GetAll();
                clientsBinding.DataSource = clients;
                dataGridViewClients.DataSource = clientsBinding;
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження клієнтів: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            dataGridViewClients.Columns.Clear();
            dataGridViewClients.AutoGenerateColumns = false;

            // ID (hidden)
            var colId = new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Visible = false };
            dataGridViewClients.Columns.Add(colId);

            var colName = new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "ПІБ" };
            dataGridViewClients.Columns.Add(colName);

            var colPhone = new DataGridViewTextBoxColumn { DataPropertyName = "Phone", HeaderText = "Телефон" };
            dataGridViewClients.Columns.Add(colPhone);

            var colEmail = new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email" };
            dataGridViewClients.Columns.Add(colEmail);

            var colAddress = new DataGridViewTextBoxColumn { DataPropertyName = "Address", HeaderText = "Адреса" };
            dataGridViewClients.Columns.Add(colAddress);

            dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim().ToLower();
            var all = (clientService.GetAll() ?? new List<ClientDto>());
            var filtered = all.Where(c => (c.FullName ?? "").ToLower().Contains(q) || (c.Phone ?? "").ToLower().Contains(q) || (c.Email ?? "").ToLower().Contains(q)).ToList();
            clientsBinding.DataSource = filtered;
            dataGridViewClients.DataSource = clientsBinding;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            isEditing = false;
            editingClientId = 0;
            ClearEditor();
            SetEditingEnabled(true);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть клієнта для редагування", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewClients.SelectedRows[0];
            var dto = row.DataBoundItem as ClientDto;
            if (dto == null) return;

            isEditing = true;
            editingClientId = dto.Id;
            txtFullName.Text = dto.FullName;
            txtPhone.Text = dto.Phone;
            txtEmail.Text = dto.Email;
            txtAddress.Text = dto.Address;
            SetEditingEnabled(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть клієнта для видалення", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewClients.SelectedRows[0];
            var dto = row.DataBoundItem as ClientDto;
            if (dto == null) return;

            if (MessageBox.Show($"Видалити клієнта '{dto.FullName}'?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    clientService.Delete(dto.Id);
                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при видаленні: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var name = txtFullName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var email = txtEmail.Text.Trim();
            var address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Заповніть ПІБ", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (isEditing)
                {
                    var dto = new ClientDto { Id = editingClientId, FullName = name, Phone = phone, Email = email, Address = address };
                    clientService.Update(dto);
                }
                else
                {
                    var dto = new ClientDto { FullName = name, Phone = phone, Email = email, Address = address };
                    clientService.Add(dto);
                }

                SetEditingEnabled(false);
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetEditingEnabled(false);
            ClearEditor();
        }

        private void ClearEditor()
        {
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
        }

        private void SetEditingEnabled(bool enabled)
        {
            grpEditor.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnCancel.Enabled = enabled;
            btnAdd.Enabled = !enabled;
            btnEdit.Enabled = !enabled;
            btnDelete.Enabled = !enabled;
            dataGridViewClients.Enabled = !enabled;
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {

        }
    }
}
