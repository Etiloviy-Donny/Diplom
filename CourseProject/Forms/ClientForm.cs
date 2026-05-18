using CourseProject.Services;
using CourseProject.Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject
{
    public partial class ClientForm : Form
    {
        private List<RequestResponseDto> _myRequests;

        public ClientForm()
        {
            InitializeComponent();
        }

        private async void ClientForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Добро пожаловать, {AuthState.FullName}!";
            await LoadMyRequestsAsync();
            LoadSearchOptions();
        }

        private async Task LoadMyRequestsAsync()
        {
            try
            {
                _myRequests = await AuthState.ApiClient.GetRequestsAsync();
                UpdateDataGridView(_myRequests);
                this.Text = $"Мои заявки - {_myRequests.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDataGridView(List<RequestResponseDto> requests)
        {
            var dt = new DataTable();
            dt.Columns.Add("IdRequest", typeof(int));
            dt.Columns.Add("RequestDate", typeof(DateTime));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("TelephoneNumber", typeof(string));
            dt.Columns.Add("CountersNumber", typeof(int));
            dt.Columns.Add("Comment", typeof(string));
            dt.Columns.Add("Master", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            foreach (var r in requests)
            {
                dt.Rows.Add(r.IdRequest, r.RequestDate, r.Address, r.TelephoneNumber,
                    r.CountersNumber, r.Comment,
                    string.IsNullOrWhiteSpace(r.Master) ? "Не назначен" : r.Master,
                    r.Status);
            }

            dataGridViewRequests.DataSource = dt;

            if (dataGridViewRequests.Columns.Count > 0)
            {
                dataGridViewRequests.Columns["IdRequest"].HeaderText = "№";
                dataGridViewRequests.Columns["RequestDate"].HeaderText = "Дата";
                dataGridViewRequests.Columns["Address"].HeaderText = "Адрес";
                dataGridViewRequests.Columns["TelephoneNumber"].HeaderText = "Телефон";
                dataGridViewRequests.Columns["CountersNumber"].HeaderText = "Счетчики";
                dataGridViewRequests.Columns["Comment"].HeaderText = "Комментарий";
                dataGridViewRequests.Columns["Master"].HeaderText = "Мастер";
                dataGridViewRequests.Columns["Status"].HeaderText = "Статус";
            }
        }

        private void LoadSearchOptions()
        {
            cmbSearchBy.Items.Clear();
            cmbSearchBy.Items.AddRange(new[] { "Все поля", "Адрес", "Мастер", "Статус", "Номер заявки" });
            cmbSearchBy.SelectedIndex = 0;
        }

        private void btnCreateRequest_Click(object sender, EventArgs e)
        {
            var form = new CreateRequestForm();
            form.FormClosed += async (s, args) => await LoadMyRequestsAsync();
            form.ShowDialog();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadMyRequestsAsync();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_myRequests == null) return;

            string query = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(query)) { UpdateDataGridView(_myRequests); return; }

            string searchBy = cmbSearchBy.SelectedItem?.ToString() ?? "Все поля";
            var filtered = _myRequests.Where(r =>
                searchBy == "Адрес" ? r.Address.ToLower().Contains(query) :
                searchBy == "Мастер" ? (r.Master ?? "").ToLower().Contains(query) :
                searchBy == "Статус" ? r.Status.ToLower().Contains(query) :
                r.Address.ToLower().Contains(query) || (r.Master ?? "").ToLower().Contains(query) || r.Status.ToLower().Contains(query)
            ).ToList();

            UpdateDataGridView(filtered);
            this.Text = $"Мои заявки - Найдено: {filtered.Count}";
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { btnSearch_Click(sender, e); e.Handled = true; }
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

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) e.Cancel = true;
        }
    }
}