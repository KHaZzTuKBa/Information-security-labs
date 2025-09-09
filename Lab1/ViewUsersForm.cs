using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class ViewUsersForm : Form
    {
        private UserManager userManager;
        private int currentIndex = 0;

        public ViewUsersForm(UserManager userManager)
        {
            InitializeComponent();
            this.userManager = userManager;
            LoadUserData();
        }

        private void LoadUserData()
        {
            var users = userManager.GetAllUsers();
            if (users.Count > 0)
            {
                ShowUser(users[currentIndex]);
                UpdateNavigationButtons();
            }
            else
            {
                ClearUserData();
            }
        }

        private void ShowUser(User user)
        {
            lblUsername.Text = user.Username;
            lblIsAdmin.Text = user.IsAdmin ? "Да" : "Нет";
            lblIsBlocked.Text = user.IsBlocked ? "Да" : "Нет";
            lblPasswordRestrictions.Text = user.PasswordRestrictionsEnabled ? "Включены" : "Отключены";
            lblIsFirstLogin.Text = user.IsFirstLogin ? "Да" : "Нет";
            
            var users = userManager.GetAllUsers();
            lblUserCount.Text = $"Пользователь {currentIndex + 1} из {users.Count}";
        }

        private void ClearUserData()
        {
            lblUsername.Text = "";
            lblIsAdmin.Text = "";
            lblIsBlocked.Text = "";
            lblPasswordRestrictions.Text = "";
            lblIsFirstLogin.Text = "";
            lblUserCount.Text = "Нет пользователей";
        }

        private void UpdateNavigationButtons()
        {
            var users = userManager.GetAllUsers();
            btnFirst.Enabled = currentIndex > 0;
            btnPrevious.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < users.Count - 1;
            btnLast.Enabled = currentIndex < users.Count - 1;
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentIndex = 0;
            var users = userManager.GetAllUsers();
            ShowUser(users[currentIndex]);
            UpdateNavigationButtons();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                var users = userManager.GetAllUsers();
                ShowUser(users[currentIndex]);
                UpdateNavigationButtons();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            var users = userManager.GetAllUsers();
            if (currentIndex < users.Count - 1)
            {
                currentIndex++;
                ShowUser(users[currentIndex]);
                UpdateNavigationButtons();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            var users = userManager.GetAllUsers();
            currentIndex = users.Count - 1;
            ShowUser(users[currentIndex]);
            UpdateNavigationButtons();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
