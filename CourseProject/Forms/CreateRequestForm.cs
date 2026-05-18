using System;
using System.Drawing;
using System.Windows.Forms;
using CourseProject.Services;
using CourseProject.Shared.DTOs.Requests;

namespace CourseProject
{
    public partial class CreateRequestForm : Form
    {
        public CreateRequestForm()
        {
            InitializeComponent();
        }

        private void CreateRequestForm_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"Создаёт: {AuthState.FullName}";
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                this.Enabled = false;

                var dto = new CreateRequestDto
                {
                    Address = txtAddress.Text.Trim(),
                    CountersNumber = int.Parse(txtCounterNumber.Text.Trim()),
                    TelephoneNumber = txtPhoneNumber.Text.Trim(),
                    Comment = txtComment.Text.Trim()
                };

                var result = await AuthState.ApiClient.CreateRequestAsync(dto);

                MessageBox.Show($"Заявка №{result.IdRequest} создана!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите адрес", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtCounterNumber.Text, out int c) || c <= 0 || c > 100)
            {
                MessageBox.Show("Введите корректное количество счетчиков (1-100)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '(' &&
                e.KeyChar != ')' && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtCounterNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}