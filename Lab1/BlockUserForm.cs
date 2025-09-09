using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab1
{
    public partial class BlockUserForm : Form
    {
        private UserManager userManager;

        public BlockUserForm(UserManager userManager)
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
                string status = user.IsBlocked ? " (заблокирован)" : "";
                listBoxUsers.Items.Add(user.Username + status);
            }
        }

        private void btnBlock_Click(object sender, EventArgs e)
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
                if (user.IsBlocked)
                {
                    if (userManager.UnblockUser(username))
                    {
                        MessageBox.Show($"Пользователь {username} разблокирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
                }
                else
                {
                    if (userManager.BlockUser(username))
                    {
                        MessageBox.Show($"Пользователь {username} заблокирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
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
                    btnBlock.Text = user.IsBlocked ? "Разблокировать" : "Заблокировать";
                }
            }
        }
    }
}
