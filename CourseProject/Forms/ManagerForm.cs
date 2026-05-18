using CourseProject.Services;
using CourseProject.Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject
{
    public partial class ManagerForm : Form
    {
        private List<RequestResponseDto> _allRequests;

        public ManagerForm()
        {
            InitializeComponent();
        }

        private async void ManagerForm_Load(object sender, EventArgs e)
        {
            await LoadAllRequestsAsync();
            LoadStatuses();
            LoadSearchOptions();
        }

        private async Task LoadAllRequestsAsync()
        {
            try
            {
                _allRequests = await AuthState.ApiClient.GetRequestsAsync();
                UpdateDataGridView(_allRequests);
                LoadMastersFromRequests();
                this.Text = $"Панель менеджера - {_allRequests.Count} заявок";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMastersFromRequests()
        {
            if (_allRequests == null) return;

            var masters = _allRequests
                .Where(r => !string.IsNullOrWhiteSpace(r.Master) && r.Master != "Не назначен")
                .Select(r => r.Master)
                .Distinct()
                .OrderBy(m => m)
                .ToList();

            cmbMaster.Items.Clear();
            cmbMaster.Items.Add("Не назначен");

            foreach (var master in masters)
                cmbMaster.Items.Add(master);
        }

        private void UpdateDataGridView(List<RequestResponseDto> requests)
        {
            var dt = new DataTable();
            dt.Columns.Add("IdRequest", typeof(int));
            dt.Columns.Add("RequestDate", typeof(DateTime));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("ClientName", typeof(string));
            dt.Columns.Add("TelephoneNumber", typeof(string));
            dt.Columns.Add("CountersNumber", typeof(int));
            dt.Columns.Add("Comment", typeof(string));
            dt.Columns.Add("Master", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            foreach (var r in requests)
            {
                dt.Rows.Add(r.IdRequest, r.RequestDate, r.Address, r.ClientName,
                    r.TelephoneNumber, r.CountersNumber, r.Comment,
                    string.IsNullOrWhiteSpace(r.Master) ? "Не назначен" : r.Master,
                    r.Status);
            }

            dataGridViewRequests.DataSource = dt;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            if (dataGridViewRequests.Columns.Count > 0)
            {
                dataGridViewRequests.Columns["IdRequest"].HeaderText = "№";
                dataGridViewRequests.Columns["IdRequest"].Width = 50;
                dataGridViewRequests.Columns["RequestDate"].HeaderText = "Дата";
                dataGridViewRequests.Columns["Address"].HeaderText = "Адрес";
                dataGridViewRequests.Columns["ClientName"].HeaderText = "Клиент";
                dataGridViewRequests.Columns["TelephoneNumber"].HeaderText = "Телефон";
                dataGridViewRequests.Columns["CountersNumber"].HeaderText = "Счетчики";
                dataGridViewRequests.Columns["Comment"].HeaderText = "Комментарий";
                dataGridViewRequests.Columns["Master"].HeaderText = "Мастер";
                dataGridViewRequests.Columns["Status"].HeaderText = "Статус";
            }
        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new[] { "На рассмотрении", "В работе", "Выполнена", "Отклонена" });
        }

        private void LoadSearchOptions()
        {
            cmbSearchBy.Items.Clear();
            cmbSearchBy.Items.AddRange(new[] { "Все поля", "Клиент", "Адрес", "Мастер", "Статус", "Номер заявки" });
            cmbSearchBy.SelectedIndex = 0;
        }

        private void dataGridViewRequests_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                var row = dataGridViewRequests.SelectedRows[0];
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                txtCounterNumber.Text = row.Cells["CountersNumber"].Value?.ToString() ?? "";
                txtComment.Text = row.Cells["Comment"].Value?.ToString() ?? "";
                cmbMaster.Text = row.Cells["Master"].Value?.ToString() ?? "Не назначен";
                cmbStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
                btnUpdate.Enabled = true;
                btnDeleteRequest.Enabled = true;
            }
            else
            {
                btnUpdate.Enabled = false;
                btnDeleteRequest.Enabled = false;
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count == 0) return;

            try
            {
                int id = (int)dataGridViewRequests.SelectedRows[0].Cells["IdRequest"].Value;
                string master = cmbMaster.Text == "Не назначен" ? null : cmbMaster.Text.Trim();

                var dto = new UpdateRequestDto
                {
                    Address = txtAddress.Text.Trim(),
                    CountersNumber = int.TryParse(txtCounterNumber.Text, out int c) ? c : 0,
                    Comment = txtComment.Text.Trim(),
                    Master = master,
                    Status = cmbStatus.Text.Trim()
                };

                await AuthState.ApiClient.UpdateRequestAsync(id, dto);
                MessageBox.Show("Заявка обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAllRequestsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteRequest_Click(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count == 0) return;

            var result = MessageBox.Show("Удалить заявку?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = (int)dataGridViewRequests.SelectedRows[0].Cells["IdRequest"].Value;
                    await AuthState.ApiClient.DeleteRequestAsync(id);
                    await LoadAllRequestsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddRequest_Click(object sender, EventArgs e)
        {
            var form = new CreateRequestForm();
            form.FormClosed += async (s, args) => await LoadAllRequestsAsync();
            form.ShowDialog();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadAllRequestsAsync();
            txtSearch.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_allRequests == null) return;

            string query = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(query)) { UpdateDataGridView(_allRequests); return; }

            string searchBy = cmbSearchBy.SelectedItem?.ToString() ?? "Все поля";
            var filtered = _allRequests.Where(r =>
                searchBy == "Клиент" ? r.ClientName.ToLower().Contains(query) :
                searchBy == "Адрес" ? r.Address.ToLower().Contains(query) :
                searchBy == "Мастер" ? (r.Master ?? "").ToLower().Contains(query) :
                searchBy == "Статус" ? r.Status.ToLower().Contains(query) :
                searchBy == "Номер заявки" ? r.IdRequest.ToString().Contains(query) :
                r.ClientName.ToLower().Contains(query) || r.Address.ToLower().Contains(query) ||
                (r.Master ?? "").ToLower().Contains(query) || r.Status.ToLower().Contains(query)
            ).ToList();

            UpdateDataGridView(filtered);
            this.Text = $"Панель менеджера - Найдено: {filtered.Count}";
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { btnSearch_Click(sender, e); e.Handled = true; }
        }

        // ========== ЭКСПОРТ ==========
        private async void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Excel Files|*.xlsx|CSV Files|*.csv";
                    dialog.FileName = $"Заявки_{DateTime.Now:yyyyMMdd}";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        byte[] fileBytes = dialog.FileName.EndsWith(".csv")
                            ? await AuthState.ApiClient.ExportToCsvAsync()
                            : await AuthState.ApiClient.ExportToExcelAsync();

                        File.WriteAllBytes(dialog.FileName, fileBytes);
                        MessageBox.Show($"Файл сохранён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== ИМПОРТ ==========
        private async void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = "Excel Files|*.xlsx;*.xls";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        var result = await AuthState.ApiClient.ImportFromExcelAsync(dialog.FileName);
                        MessageBox.Show($"Импортировано: {result.ImportedCount}\nПропущено: {result.SkippedCount}\nОшибок: {result.ErrorCount}",
                            "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadAllRequestsAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewRequests.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string s = e.Value.ToString().ToLower();
                if (s.Contains("выполнен")) e.CellStyle.BackColor = Color.LightGreen;
                else if (s.Contains("в работ")) e.CellStyle.BackColor = Color.LightYellow;
                else if (s.Contains("отклон")) e.CellStyle.BackColor = Color.LightCoral;
                else if (s.Contains("рассмотрени")) e.CellStyle.BackColor = Color.LightBlue;
            }
        }

        private void txtCounterNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void ManagerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) e.Cancel = true;
        }
    }
}