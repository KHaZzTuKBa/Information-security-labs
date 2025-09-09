using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab1
{
    public partial class PasswordRestrictionsForm : Form
    {
        private UserManager userManager;

        public PasswordRestrictionsForm(UserManager userManager)
        {
            InitializeComponent();
            this.userManager = userManager;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = userManager.GetAllUsers().Where(u => !u.IsAdmin).ToList();
            listBoxUsers.Items.Clear();
            
            foreach (var user in users)
            {
                string status = user.PasswordRestrictionsEnabled ? " (ограничения включены)" : " (ограничения отключены)";
                listBoxUsers.Items.Add(user.Username + status);
            }
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = listBoxUsers.SelectedItem.ToString().Split(' ')[0];
            var user = userManager.GetUser(username);
            
            if (user != null)
            {
                bool newStatus = !user.PasswordRestrictionsEnabled;
                if (userManager.SetPasswordRestrictions(username, newStatus))
                {
                    string statusText = newStatus ? "включены" : "отключены";
                    MessageBox.Show($"Ограничения паролей для пользователя {username} {statusText}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem != null)
            {
                string username = listBoxUsers.SelectedItem.ToString().Split(' ')[0];
                var user = userManager.GetUser(username);
                
                if (user != null)
                {
                    btnToggle.Text = user.PasswordRestrictionsEnabled ? "Отключить ограничения" : "Включить ограничения";
                }
            }
        }
    }
}
