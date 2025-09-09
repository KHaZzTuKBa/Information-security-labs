namespace Lab1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuItemUser = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAdminChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemViewUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAddUser = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemBlockUser = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemPasswordRestrictions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemUser,
            this.menuItemAdmin,
            this.menuItemHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // menuItemUser
            // 
            this.menuItemUser.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemChangePassword,
            this.toolStripSeparator1,
            this.menuItemExit});
            this.menuItemUser.Name = "menuItemUser";
            this.menuItemUser.Size = new System.Drawing.Size(65, 20);
            this.menuItemUser.Text = "Пользователь";
            // 
            // menuItemChangePassword
            // 
            this.menuItemChangePassword.Name = "menuItemChangePassword";
            this.menuItemChangePassword.Size = new System.Drawing.Size(180, 22);
            this.menuItemChangePassword.Text = "Сменить пароль";
            this.menuItemChangePassword.Click += new System.EventHandler(this.menuItemChangePassword_Click);
            // 
            // menuItemAdminChangePassword
            // 
            this.menuItemAdminChangePassword.Name = "menuItemAdminChangePassword";
            this.menuItemAdminChangePassword.Size = new System.Drawing.Size(180, 22);
            this.menuItemAdminChangePassword.Text = "Сменить пароль админа";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // menuItemExit
            // 
            this.menuItemExit.Name = "menuItemExit";
            this.menuItemExit.Size = new System.Drawing.Size(180, 22);
            this.menuItemExit.Text = "Выход";
            this.menuItemExit.Click += new System.EventHandler(this.menuItemExit_Click);
            // 
            // menuItemAdmin
            // 
            this.menuItemAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemViewUsers,
            this.menuItemAddUser,
            this.menuItemBlockUser,
            this.menuItemPasswordRestrictions});
            this.menuItemAdmin.Name = "menuItemAdmin";
            this.menuItemAdmin.Size = new System.Drawing.Size(95, 20);
            this.menuItemAdmin.Text = "Администратор";
            // 
            // menuItemViewUsers
            // 
            this.menuItemViewUsers.Name = "menuItemViewUsers";
            this.menuItemViewUsers.Size = new System.Drawing.Size(200, 22);
            this.menuItemViewUsers.Text = "Просмотр пользователей";
            this.menuItemViewUsers.Click += new System.EventHandler(this.menuItemViewUsers_Click);
            // 
            // menuItemAddUser
            // 
            this.menuItemAddUser.Name = "menuItemAddUser";
            this.menuItemAddUser.Size = new System.Drawing.Size(200, 22);
            this.menuItemAddUser.Text = "Добавить пользователя";
            this.menuItemAddUser.Click += new System.EventHandler(this.menuItemAddUser_Click);
            // 
            // menuItemBlockUser
            // 
            this.menuItemBlockUser.Name = "menuItemBlockUser";
            this.menuItemBlockUser.Size = new System.Drawing.Size(200, 22);
            this.menuItemBlockUser.Text = "Блокировка пользователей";
            this.menuItemBlockUser.Click += new System.EventHandler(this.menuItemBlockUser_Click);
            // 
            // menuItemPasswordRestrictions
            // 
            this.menuItemPasswordRestrictions.Name = "menuItemPasswordRestrictions";
            this.menuItemPasswordRestrictions.Size = new System.Drawing.Size(200, 22);
            this.menuItemPasswordRestrictions.Text = "Ограничения паролей";
            this.menuItemPasswordRestrictions.Click += new System.EventHandler(this.menuItemPasswordRestrictions_Click);
            // 
            // menuItemHelp
            // 
            this.menuItemHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemAbout});
            this.menuItemHelp.Name = "menuItemHelp";
            this.menuItemHelp.Size = new System.Drawing.Size(65, 20);
            this.menuItemHelp.Text = "Справка";
            // 
            // menuItemAbout
            // 
            this.menuItemAbout.Name = "menuItemAbout";
            this.menuItemAbout.Size = new System.Drawing.Size(149, 22);
            this.menuItemAbout.Text = "О программе";
            this.menuItemAbout.Click += new System.EventHandler(this.menuItemAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 428);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(800, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Готов";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система управления пользователями";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuItemUser;
        private System.Windows.Forms.ToolStripMenuItem menuItemChangePassword;
        private System.Windows.Forms.ToolStripMenuItem menuItemAdminChangePassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuItemExit;
        private System.Windows.Forms.ToolStripMenuItem menuItemAdmin;
        private System.Windows.Forms.ToolStripMenuItem menuItemViewUsers;
        private System.Windows.Forms.ToolStripMenuItem menuItemAddUser;
        private System.Windows.Forms.ToolStripMenuItem menuItemBlockUser;
        private System.Windows.Forms.ToolStripMenuItem menuItemPasswordRestrictions;
        private System.Windows.Forms.ToolStripMenuItem menuItemHelp;
        private System.Windows.Forms.ToolStripMenuItem menuItemAbout;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
