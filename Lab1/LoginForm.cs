using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class LoginForm : Form
    {
        private UserManager userManager;
        private int loginAttempts = 0;
        private const int MaxLoginAttempts = 3;

        public LoginForm()
        {
            InitializeComponent();
            userManager = new UserManager();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Введите имя пользователя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            var user = userManager.GetUser(username);
            if (user == null)
            {
                MessageBox.Show("Пользователь с таким именем не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (user.IsBlocked)
            {
                MessageBox.Show("Учетная запись заблокирована!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (user.IsFirstLogin)
            {
                // Первый вход - нужно установить пароль
                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Для первого входа необходимо установить пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                // Проверяем ограничения на пароль
                if (!userManager.ValidatePassword(password, user.PasswordRestrictionsEnabled))
                {
                    MessageBox.Show("Пароль должен содержать цифры и знаки препинания!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Подтверждение пароля
                using (var confirmForm = new PasswordConfirmForm(password))
                {
                    if (confirmForm.ShowDialog() == DialogResult.OK)
                    {
                        userManager.ChangePassword(username, "", password);
                        userManager.AuthenticateUser(username, password);
                        this.Hide();
                        ShowMainForm();
                        return;
                    }
                    else
                    {
                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }
                }
            }
            else
            {
                // Обычная аутентификация
                if (userManager.AuthenticateUser(username, password))
                {
                    loginAttempts = 0;
                    this.Hide();
                    ShowMainForm();
                }
                else
                {
                    loginAttempts++;
                    if (loginAttempts >= MaxLoginAttempts)
                    {
                        MessageBox.Show("Превышено максимальное количество попыток входа. Программа будет закрыта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show($"Неверный пароль! Осталось попыток: {MaxLoginAttempts - loginAttempts}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            }
        }

        private void ShowMainForm()
        {
            var mainForm = new MainForm(userManager);
            mainForm.FormClosed += (s, e) => this.Close();
            mainForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
            }
        }
    }
}
