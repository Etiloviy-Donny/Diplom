using System;
using System.Drawing;
using System.Windows.Forms;
using CourseProject.Services;

namespace CourseProject
{
    public partial class AuthorizationForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Label lblStatus;

        public AuthorizationForm()
        {
            CreateLoginForm();
            ConfigureForm();

            AuthState.Initialize("http://localhost:5216");
            this.Text = "Авторизация";
        }

        private void ConfigureForm()
        {
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void CreateLoginForm()
        {
            var lblLogin = new Label
            {
                Text = "Логин:",
                Location = new Point(30, 30),
                Size = new Size(80, 20),
                Font = new Font("Microsoft Sans Serif", 10F)
            };

            txtLogin = new TextBox
            {
                Location = new Point(120, 30),
                Size = new Size(180, 25),
                Font = new Font("Microsoft Sans Serif", 10F)
            };

            var lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(30, 70),
                Size = new Size(80, 20),
                Font = new Font("Microsoft Sans Serif", 10F)
            };

            txtPassword = new TextBox
            {
                Location = new Point(120, 70),
                Size = new Size(180, 25),
                Font = new Font("Microsoft Sans Serif", 10F),
                PasswordChar = '*'
            };

            var btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(120, 120),
                Size = new Size(80, 30),
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = Color.LightBlue
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(220, 120),
                Size = new Size(80, 30),
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = Color.LightCoral
            };

            var btnRegister = new Button
            {
                Text = "Зарегистрироваться",
                Location = new Point(120, 160),
                Size = new Size(180, 30),
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = Color.LightGreen
            };

            lblStatus = new Label
            {
                Text = "",
                Location = new Point(30, 100),
                Size = new Size(280, 20),
                Font = new Font("Microsoft Sans Serif", 9F),
                ForeColor = Color.Red
            };

            btnLogin.Click += BtnLogin_Click;
            btnCancel.Click += BtnCancel_Click;
            btnRegister.Click += BtnRegister_Click;
            txtPassword.KeyPress += TxtPassword_KeyPress;

            this.Controls.AddRange(new Control[]
            {
                lblLogin, txtLogin,
                lblPassword, txtPassword,
                btnLogin, btnCancel,
                btnRegister,
                lblStatus
            });
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin?.Text?.Trim() ?? "";
            string password = txtPassword?.Text ?? "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                lblStatus.Text = "Выполняется вход...";
                lblStatus.ForeColor = Color.Blue;
                this.Enabled = false;

                var response = await AuthState.ApiClient.LoginAsync(login, password);

                AuthState.SetAuthData(
                    token: response.Token,
                    userId: response.UserId,
                    fullName: response.FullName,
                    role: response.Role
                );

                lblStatus.Text = "Вход выполнен!";
                lblStatus.ForeColor = Color.Green;

                System.Threading.Thread.Sleep(300);
                OpenRoleBasedForm(response.Role);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Неверный логин или пароль";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                this.Enabled = true;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.ShowDialog();
        }

        private void OpenRoleBasedForm(string role)
        {
            Form roleForm = null;

            if (role.Contains("Администратор") || role.Contains("Administrator"))
                roleForm = new AdminForm();
            else if (role.Contains("Менеджер") || role.Contains("Manager"))
                roleForm = new ManagerForm();
            else if (role.Contains("Мастер") || role.Contains("Master"))
                roleForm = new MasterForm();
            else if (role.Contains("Клиент") || role.Contains("Client"))
                roleForm = new ClientForm();

            if (roleForm != null)
            {
                roleForm.Show();
                this.Hide();
                roleForm.FormClosed += (s, args) => this.Close();
            }
            else
            {
                MessageBox.Show($"Неизвестная роль: {role}", "Ошибка");
            }
        }
    }
}