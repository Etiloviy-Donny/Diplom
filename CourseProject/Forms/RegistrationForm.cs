using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CourseProject
{
    public partial class RegistrationForm : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=CourseProject;User ID=EgorP;Password=ISPP;Encrypt=False";

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                int defaultRoleId = GetDefaultRoleId();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO [User] (UserLogin, UserPassword, UserSurname, UserName, UserPatronymic, TelephoneNumber, IdRole) 
                                     VALUES (@Login, @Password, @Surname, @Name, @Patronymic, @Phone, @RoleId)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Login", textBoxLogin.Text.Trim());
                    command.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                    command.Parameters.AddWithValue("@Surname", textBoxSurname.Text.Trim());
                    command.Parameters.AddWithValue("@Name", textBoxName.Text.Trim());
                    command.Parameters.AddWithValue("@Patronymic", string.IsNullOrWhiteSpace(textBoxPatronymic.Text) ? (object)DBNull.Value : textBoxPatronymic.Text.Trim());
                    command.Parameters.AddWithValue("@Phone", textBoxPhone.Text.Trim());
                    command.Parameters.AddWithValue("@RoleId", defaultRoleId);

                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetDefaultRoleId()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT TOP 1 IdRole FROM Role WHERE RoleName LIKE '%пользователь%' OR RoleName = 'client' OR RoleName = 'user'";
                    SqlCommand command = new SqlCommand(query, connection);
                    object result = command.ExecuteScalar();
                    return result != null ? (int)result : 4;
                }
            }
            catch
            {
                return 4;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (textBoxPassword.Text != textBoxConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxSurname.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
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

        private void textBoxPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '\b')
                e.Handled = true;
        }
    }
}