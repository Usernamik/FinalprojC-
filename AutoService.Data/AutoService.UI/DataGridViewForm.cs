using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AutoService.Services.Services;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.UI
{
    public partial class DataGridViewForm : Form
    {
        private readonly AppDbContext _context;
        private List<object> _allData = new List<object>();
        private List<object> _filteredData = new List<object>();
        private int _currentPage = 1;
        private int _pageSize = 100;
        private int _totalRecords = 0;
        private string _selectedTable = "";
        private string _searchQuery = "";
        private BindingSource bindingSource = new BindingSource();

        public DataGridViewForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
        }

        private void DataGridViewForm_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeDataGridView();
                LoadTableNames();
                
                // Автоматично завантажити дані для першої таблиці
                if (cmbTableSelect.Items.Count > 0)
                {
                    cmbTableSelect.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при завантаженні форми: {ex.Message}\n\n{ex.InnerException?.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDataGridView()
        {
            dataGridView1.DataSource = bindingSource;
            dataGridView1.AutoGenerateColumns = true;
        }

        private void LoadTableNames()
        {
            cmbTableSelect.Items.Clear();
            cmbTableSelect.Items.Add("Клієнти");
            cmbTableSelect.Items.Add("Автомобілі клієнтів");
            cmbTableSelect.Items.Add("Замовлення");
            cmbTableSelect.Items.Add("Запчастини");
            cmbTableSelect.Items.Add("Послуги");
            cmbTableSelect.Items.Add("Активні гаражі");
            cmbTableSelect.Items.Add("Активні механіки");

            cmbTableSelect.SelectedIndex = 0;
        }

        private void CmbTableSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentPage = 1;
            _selectedTable = cmbTableSelect.SelectedItem?.ToString() ?? "";
            _searchQuery = "";
            txtSearch.Clear();
            
            if (!backgroundWorker1.IsBusy)
            {
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            _searchQuery = txtSearch.Text.Trim();
            
            if (!backgroundWorker1.IsBusy)
            {
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnSearch_Click(null, null);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            _searchQuery = "";
            txtSearch.Clear();
            
            if (!backgroundWorker1.IsBusy)
            {
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                LoadDataByTable();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                e.Result = $"Помилка: {ex.Message}";
            }
        }

        private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                DisplayCurrentPage();
                UpdatePaginationButtons();
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при відображенні даних: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataByTable()
        {
            _allData.Clear();

            try
            {
                System.Diagnostics.Debug.WriteLine($"Завантаження даних для таблиці: {_selectedTable}");

                switch (_selectedTable)
                {
                    case "Клієнти":
                        var clientCount = _context.Clients.Count();
                        System.Diagnostics.Debug.WriteLine($"Клієнти в БД: {clientCount}");
                        
                        _allData = _context.Clients
                            .AsNoTracking()
                            .Select(c => new
                            {
                                Id = c.ClientId,
                                ПІБ = c.FullName,
                                Телефон = c.Phone,
                                Email = c.Email ?? "",
                                Адреса = c.Address ?? "",
                                ДатаРеєстрації = c.RegistrationDate,
                                Знижка = c.DiscountPercent,
                                Примітки = c.Notes ?? ""
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Автомобілі клієнтів":
                        var carCount = _context.ClientCars.Count();
                        System.Diagnostics.Debug.WriteLine($"Автомобілі в БД: {carCount}");
                        
                        _allData = _context.ClientCars
                            .AsNoTracking()
                            .Include(cc => cc.Client)
                            .Select(cc => new
                            {
                                Id = cc.ClientCarId,
                                Клієнт = cc.Client.FullName,
                                Марка = cc.Brand,
                                Модель = cc.Model,
                                Рік = cc.Year,
                                РЕГНомер = cc.LicensePlate,
                                VIN = cc.VIN ?? "",
                                Колір = cc.Color ?? "",
                                Пробіг = cc.Mileage ?? 0,
                                НаступнеТО = cc.NextMaintenanceDate ?? DateTime.MinValue
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Замовлення":
                        var orderCount = _context.Orders.Count();
                        System.Diagnostics.Debug.WriteLine($"Замовлення в БД: {orderCount}");
                        
                        _allData = _context.Orders
                            .AsNoTracking()
                            .Include(o => o.Client)
                            .Include(o => o.ClientCar)
                            .Include(o => o.Manager)
                            .Select(o => new
                            {
                                Id = o.OrderId,
                                НомерЗамовлення = o.OrderNumber,
                                Клієнт = o.Client.FullName,
                                Автомобіль = o.ClientCar.Brand + " " + o.ClientCar.Model,
                                Менеджер = o.Manager.FullName,
                                Статус = o.Status,
                                ДатаСтворення = o.CreatedAt,
                                ЗагальнаСума = o.TotalAmount,
                                Оплачено = o.PaidAmount
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Запчастини":
                        var partCount = _context.Parts.Count();
                        System.Diagnostics.Debug.WriteLine($"Запчастини в БД: {partCount}");
                        
                        _allData = _context.Parts
                            .AsNoTracking()
                            .Include(p => p.Supplier)
                            .Select(p => new
                            {
                                Id = p.PartId,
                                Код = p.PartCode,
                                Назва = p.Name,
                               Категорія = p.Category,
                                Одиниця = p.Unit,
                                КількістьНаСкладі = p.QuantityInStock,
                                МінКількість = p.MinQuantity,
                                ЦінаПокупки = p.PurchasePrice,
                                ЦінаПродажу = p.RetailPrice,
                                Постачальник = p.Supplier != null ? p.Supplier.Name : "",
                                Місцезнаходження = p.Location ?? ""
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Послуги":
                        var serviceCount = _context.ServiceCatalogs.Count();
                        System.Diagnostics.Debug.WriteLine($"Послуги в БД: {serviceCount}");
                        
                        _allData = _context.ServiceCatalogs
                            .AsNoTracking()
                            .Select(s => new
                            {
                                Id = s.ServiceId,
                                Код = s.ServiceCode,
                                Назва = s.Name,
                                Категорія = s.Category,
                                Опис = s.Description ?? "",
                                СтандартнаТривалість = s.StandardDurationMinutes,
                                ЦінаБази = s.BasePrice,
                                Активна = s.IsActive ? "Так" : "Ні"
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Активні гаражі":
                        var activeGarageCount = _context.Garages.Where(g => g.IsAvailable).Count();
                        System.Diagnostics.Debug.WriteLine($"Активні гаражі в БД: {activeGarageCount}");
                        
                        _allData = _context.Garages
                            .AsNoTracking()
                            .Where(g => g.IsAvailable)
                            .Select(g => new
                            {
                                Id = g.GarageId,
                                Назва = g.Name,
                                Опис = g.Description ?? "",
                                Обладнання = g.Equipment ?? "",
                                Доступний = g.IsAvailable ? "Так" : "Ні",
                                МаксАвтоНаДень = g.MaxCarsPerDay
                            })
                            .Cast<object>()
                            .ToList();
                        break;

                    case "Активні механіки":
                        var activeMechanicCount = _context.Mechanics.Where(m => m.IsActive).Count();
                        System.Diagnostics.Debug.WriteLine($"Активні механіки в БД: {activeMechanicCount}");
                        
                        _allData = _context.Mechanics
                            .AsNoTracking()
                            .Where(m => m.IsActive)
                            .Select(m => new
                            {
                                Id = m.MechanicId,
                                ПІБ = m.FullName,
                                Телефон = m.Phone,
                                Email = m.Email ?? "",
                                Спеціалізація = m.Specialization,
                                Кваліфікація = m.Qualification,
                                ПогодиннаСтавка = m.HourlyRate,
                                Активний = m.IsActive ? "Так" : "Ні",
                                ДатаПрийому = m.HireDate,
                                Примітки = m.Notes ?? ""
                            })
                            .Cast<object>()
                            .ToList();
                        break;
                }

                System.Diagnostics.Debug.WriteLine($"Завантажено записів: {_allData.Count}");
                _totalRecords = _allData.Count;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ПОМИЛКА: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Помилка завантаження даних з таблиці '{_selectedTable}': {ex.Message}\n\nДетально: {ex.InnerException?.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _allData.Clear();
                _totalRecords = 0;
            }
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(_searchQuery))
            {
                _filteredData = new List<object>(_allData);
            }
            else
            {
                _filteredData = _allData.Where(item => SearchInObject(item, _searchQuery.ToLower())).ToList();
            }

            _currentPage = 1;
        }

        private bool SearchInObject(object item, string searchTerm)
        {
            if (item == null) return false;

            var properties = item.GetType().GetProperties();
            foreach (var property in properties)
            {
                if (property.Name == "Id") continue;

                var value = property.GetValue(item)?.ToString() ?? "";
                if (value.ToLower().Contains(searchTerm))
                {
                    return true;
                }
            }

            return false;
        }

        private void DisplayCurrentPage()
        {
            int totalPages = (int)Math.Ceiling((double)_filteredData.Count / _pageSize);
            if (totalPages == 0) totalPages = 1;

            if (_currentPage > totalPages)
                _currentPage = totalPages;

            int skip = (_currentPage - 1) * _pageSize;
            var pageData = _filteredData.Skip(skip).Take(_pageSize).ToList();

            bindingSource.DataSource = pageData;
            dataGridView1.Refresh();

            // Форматування стовпців з чисельними та датними значеннями
            FormatColumns();

            txtPage.Text = _currentPage.ToString();
            lblTotalPages.Text = totalPages.ToString();
        }

        private void FormatColumns()
        {
            try
            {
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    // Форматування цін та грошевих сум
                    if (column.Name.Contains("Ціна") || column.Name.Contains("Сума") || column.Name.Contains("Оплачено") || column.Name.Contains("Знижка") || column.Name.Contains("Ставка"))
                    {
                        column.DefaultCellStyle.Format = "C2";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Форматування дат
                    if (column.Name.Contains("Дата") || column.Name.Contains("Реєстрація") || column.Name.Contains("Прийому"))
                    {
                        column.DefaultCellStyle.Format = "dd.MM.yyyy";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    // Вирівнювання для числових даних
                    if (column.Name.Contains("Кількість") || column.Name.Contains("Мінімум") || column.Name.Contains("Тривалість") || column.Name.Contains("Рік") || column.Name.Contains("Пробіг") || column.Name.Contains("МаксАвто"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Приховання ID стовпця
                    if (column.Name == "Id")
                    {
                        column.Visible = false;
                    }
                }
            }
            catch
            {
                // Якщо форматування не вдалось, продовжуємо без нього
            }
        }

        private void UpdatePaginationButtons()
        {
            int totalPages = (int)Math.Ceiling((double)_filteredData.Count / _pageSize);
            if (totalPages == 0) totalPages = 1;

            btnFirstPage.Enabled = _currentPage > 1;
            btnPreviousPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < totalPages;
            btnLastPage.Enabled = _currentPage < totalPages;
        }

        private void UpdateStatus()
        {
            string status = $"Завантажено: {_filteredData.Count} записів";
            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                status += $" (знайдено за запитом: \"{_searchQuery}\")";
            }
            lblStatus.Text = status;
        }

        private void BtnFirstPage_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            DisplayCurrentPage();
            UpdatePaginationButtons();
        }

        private void BtnPreviousPage_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredData.Count / _pageSize);
            if (totalPages == 0) totalPages = 1;

            if (_currentPage > 1)
            {
                _currentPage--;
                DisplayCurrentPage();
                UpdatePaginationButtons();
            }
        }

        private void BtnNextPage_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredData.Count / _pageSize);
            if (totalPages == 0) totalPages = 1;

            if (_currentPage < totalPages)
            {
                _currentPage++;
                DisplayCurrentPage();
                UpdatePaginationButtons();
            }
        }

        private void BtnLastPage_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredData.Count / _pageSize);
            if (totalPages == 0) totalPages = 1;

            _currentPage = totalPages;
            DisplayCurrentPage();
            UpdatePaginationButtons();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (_filteredData.Count == 0)
                {
                    MessageBox.Show("Немає даних для експорту", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV файли (*.csv)|*.csv|Excel файли (*.xlsx)|*.xlsx";
                    saveDialog.FileName = $"{_selectedTable}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";
                    saveDialog.InitialDirectory = Path.Combine(Application.StartupPath, "Exports");

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        string directory = Path.GetDirectoryName(saveDialog.FileName);
                        if (!Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }

                        ExportToCSV(saveDialog.FileName);
                        MessageBox.Show("Дані успішно експортовані", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при експорту: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    if (_filteredData.Count > 0)
                    {
                        var firstItem = _filteredData[0];
                        var properties = firstItem.GetType().GetProperties();

                        // Написати заголовки
                        var headers = properties.Select(p => $"\"{p.Name}\"").ToList();
                        writer.WriteLine(string.Join(",", headers));

                        // Написати дані
                        foreach (var item in _filteredData)
                        {
                            var values = new List<string>();
                            foreach (var property in properties)
                            {
                                var value = property.GetValue(item)?.ToString() ?? "";
                                value = value.Replace("\"", "\"\""); // Екранування лапок
                                values.Add($"\"{value}\"");
                            }
                            writer.WriteLine(string.Join(",", values));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при експорту в CSV: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
