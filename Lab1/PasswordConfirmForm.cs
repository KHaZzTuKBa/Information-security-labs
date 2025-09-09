using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class PasswordConfirmForm : Form
    {
        private string originalPassword;

        public PasswordConfirmForm(string password)
        {
            InitializeComponent();
            originalPassword = password;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtConfirmPassword.Text == originalPassword)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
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
