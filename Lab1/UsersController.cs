namespace Lab1
{
    public partial class MainForm : Form
    {
        private UserManager userManager;

        public MainForm(UserManager userManager)
        {
            InitializeComponent();
            this.userManager = userManager;
            InitializeForm();
        }

        private void InitializeForm()
        {
            if (userManager.IsAdminLoggedIn)
            {
                this.Text = "Система управления пользователями - Администратор";
                EnableAdminFeatures();
            }
            else
            {
                this.Text = $"Система управления пользователями - {userManager.CurrentUser?.Username}";
                EnableUserFeatures();
            }

            UpdateStatusBar();
        }

        private void EnableAdminFeatures()
        {
            // Включаем все функции для администратора
            menuItemChangePassword.Visible = true;
            menuItemViewUsers.Visible = true;
            menuItemAddUser.Visible = true;
            menuItemBlockUser.Visible = true;
            menuItemPasswordRestrictions.Visible = true;
            menuItemAdminChangePassword.Visible = false; // Убираем дубликат
            menuItemAdmin.Visible = true; // Показываем вкладку администратора
        }

        private void EnableUserFeatures()
        {
            // Ограничиваем функции для обычного пользователя
            menuItemChangePassword.Visible = true;
            menuItemViewUsers.Visible = false;
            menuItemAddUser.Visible = false;
            menuItemBlockUser.Visible = false;
            menuItemPasswordRestrictions.Visible = false;
            menuItemAdminChangePassword.Visible = false;
            menuItemAdmin.Visible = false; // Скрываем вкладку администратора
        }

        private void UpdateStatusBar()
        {
            statusLabel.Text = $"Пользователь: {userManager.CurrentUser?.Username} | Роль: {(userManager.IsAdminLoggedIn ? "Администратор" : "Пользователь")}";
        }

        private void menuItemChangePassword_Click(object sender, EventArgs e)
        {
            using (var form = new ChangePasswordForm(userManager, userManager.CurrentUser?.Username ?? ""))
            {
                form.ShowDialog();
            }
        }


        private void menuItemViewUsers_Click(object sender, EventArgs e)
        {
            using (var form = new ViewUsersForm(userManager))
            {
                form.ShowDialog();
            }
        }

        private void menuItemAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new AddUserForm(userManager))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Пользователь успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void menuItemBlockUser_Click(object sender, EventArgs e)
        {
            using (var form = new BlockUserForm(userManager))
            {
                form.ShowDialog();
            }
        }

        private void menuItemPasswordRestrictions_Click(object sender, EventArgs e)
        {
            using (var form = new PasswordRestrictionsForm(userManager))
            {
                form.ShowDialog();
            }
        }

        private void menuItemAbout_Click(object sender, EventArgs e)
        {
            using (var form = new AboutForm())
            {
                form.ShowDialog();
            }
        }

        private void menuItemExit_Click(object sender, EventArgs e)
        {
            userManager.Logout();
            this.Hide();
            
            // Показываем форму входа
            var loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
        }
    }
}
