using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class ChangePasswordForm : Form
    {
        private UserManager userManager;
        private string username;

        public ChangePasswordForm(UserManager userManager, string username)
        {
            InitializeComponent();
            this.userManager = userManager;
            this.username = username;
            InitializeForm();
        }

        private void InitializeForm()
        {
            lblUsername.Text = $"Пользователь: {username}";
            
            var user = userManager.GetUser(username);
            if (user != null && !user.IsFirstLogin)
            {
                lblOldPassword.Visible = true;
                txtOldPassword.Visible = true;
            }
            else
            {
                lblOldPassword.Visible = false;
                txtOldPassword.Visible = false;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Введите новый пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            var user = userManager.GetUser(username);
            if (user != null)
            {
                // Проверяем ограничения на пароль
                if (!userManager.ValidatePassword(newPassword, user.PasswordRestrictionsEnabled))
                {
                    MessageBox.Show("Пароль должен содержать цифры и знаки препинания!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
                    txtNewPassword.Focus();
                    return;
                }

                if (userManager.ChangePassword(username, oldPassword, newPassword))
                {
                    MessageBox.Show("Пароль успешно изменен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный старый пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOldPassword.Clear();
                    txtOldPassword.Focus();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtNewPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtConfirmPassword.Focus();
            }
        }

        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
