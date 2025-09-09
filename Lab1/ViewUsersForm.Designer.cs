namespace Lab1
{
    partial class ViewUsersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsernameLabel = new System.Windows.Forms.Label();
            this.lblIsAdminLabel = new System.Windows.Forms.Label();
            this.lblIsBlockedLabel = new System.Windows.Forms.Label();
            this.lblPasswordRestrictionsLabel = new System.Windows.Forms.Label();
            this.lblIsFirstLoginLabel = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblIsAdmin = new System.Windows.Forms.Label();
            this.lblIsBlocked = new System.Windows.Forms.Label();
            this.lblPasswordRestrictions = new System.Windows.Forms.Label();
            this.lblIsFirstLogin = new System.Windows.Forms.Label();
            this.lblUserCount = new System.Windows.Forms.Label();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(50, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Просмотр пользователей";
            // 
            // lblUsernameLabel
            // 
            this.lblUsernameLabel.AutoSize = true;
            this.lblUsernameLabel.Location = new System.Drawing.Point(50, 60);
            this.lblUsernameLabel.Name = "lblUsernameLabel";
            this.lblUsernameLabel.Size = new System.Drawing.Size(100, 15);
            this.lblUsernameLabel.TabIndex = 1;
            this.lblUsernameLabel.Text = "Имя пользователя:";
            // 
            // lblIsAdminLabel
            // 
            this.lblIsAdminLabel.AutoSize = true;
            this.lblIsAdminLabel.Location = new System.Drawing.Point(50, 90);
            this.lblIsAdminLabel.Name = "lblIsAdminLabel";
            this.lblIsAdminLabel.Size = new System.Drawing.Size(120, 15);
            this.lblIsAdminLabel.TabIndex = 2;
            this.lblIsAdminLabel.Text = "Администратор:";
            // 
            // lblIsBlockedLabel
            // 
            this.lblIsBlockedLabel.AutoSize = true;
            this.lblIsBlockedLabel.Location = new System.Drawing.Point(50, 120);
            this.lblIsBlockedLabel.Name = "lblIsBlockedLabel";
            this.lblIsBlockedLabel.Size = new System.Drawing.Size(100, 15);
            this.lblIsBlockedLabel.TabIndex = 3;
            this.lblIsBlockedLabel.Text = "Заблокирован:";
            // 
            // lblPasswordRestrictionsLabel
            // 
            this.lblPasswordRestrictionsLabel.AutoSize = true;
            this.lblPasswordRestrictionsLabel.Location = new System.Drawing.Point(50, 150);
            this.lblPasswordRestrictionsLabel.Name = "lblPasswordRestrictionsLabel";
            this.lblPasswordRestrictionsLabel.Size = new System.Drawing.Size(150, 15);
            this.lblPasswordRestrictionsLabel.TabIndex = 4;
            this.lblPasswordRestrictionsLabel.Text = "Ограничения паролей:";
            // 
            // lblIsFirstLoginLabel
            // 
            this.lblIsFirstLoginLabel.AutoSize = true;
            this.lblIsFirstLoginLabel.Location = new System.Drawing.Point(50, 180);
            this.lblIsFirstLoginLabel.Name = "lblIsFirstLoginLabel";
            this.lblIsFirstLoginLabel.Size = new System.Drawing.Size(120, 15);
            this.lblIsFirstLoginLabel.TabIndex = 5;
            this.lblIsFirstLoginLabel.Text = "Первый вход:";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUsername.Location = new System.Drawing.Point(220, 60);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(0, 13);
            this.lblUsername.TabIndex = 6;
            // 
            // lblIsAdmin
            // 
            this.lblIsAdmin.AutoSize = true;
            this.lblIsAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblIsAdmin.Location = new System.Drawing.Point(220, 90);
            this.lblIsAdmin.Name = "lblIsAdmin";
            this.lblIsAdmin.Size = new System.Drawing.Size(0, 13);
            this.lblIsAdmin.TabIndex = 7;
            // 
            // lblIsBlocked
            // 
            this.lblIsBlocked.AutoSize = true;
            this.lblIsBlocked.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblIsBlocked.Location = new System.Drawing.Point(220, 120);
            this.lblIsBlocked.Name = "lblIsBlocked";
            this.lblIsBlocked.Size = new System.Drawing.Size(0, 13);
            this.lblIsBlocked.TabIndex = 8;
            // 
            // lblPasswordRestrictions
            // 
            this.lblPasswordRestrictions.AutoSize = true;
            this.lblPasswordRestrictions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPasswordRestrictions.Location = new System.Drawing.Point(220, 150);
            this.lblPasswordRestrictions.Name = "lblPasswordRestrictions";
            this.lblPasswordRestrictions.Size = new System.Drawing.Size(0, 13);
            this.lblPasswordRestrictions.TabIndex = 9;
            // 
            // lblIsFirstLogin
            // 
            this.lblIsFirstLogin.AutoSize = true;
            this.lblIsFirstLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblIsFirstLogin.Location = new System.Drawing.Point(220, 180);
            this.lblIsFirstLogin.Name = "lblIsFirstLogin";
            this.lblIsFirstLogin.Size = new System.Drawing.Size(0, 13);
            this.lblIsFirstLogin.TabIndex = 10;
            // 
            // lblUserCount
            // 
            this.lblUserCount.AutoSize = true;
            this.lblUserCount.Location = new System.Drawing.Point(50, 220);
            this.lblUserCount.Name = "lblUserCount";
            this.lblUserCount.Size = new System.Drawing.Size(0, 15);
            this.lblUserCount.TabIndex = 11;
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.LightGray;
            this.btnFirst.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnFirst.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnFirst.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnFirst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirst.Location = new System.Drawing.Point(50, 250);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(50, 30);
            this.btnFirst.TabIndex = 12;
            this.btnFirst.Text = "<<";
            this.btnFirst.UseVisualStyleBackColor = false;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.LightGray;
            this.btnPrevious.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnPrevious.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnPrevious.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Location = new System.Drawing.Point(110, 250);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(50, 30);
            this.btnPrevious.TabIndex = 13;
            this.btnPrevious.Text = "<";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.LightGray;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnNext.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnNext.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Location = new System.Drawing.Point(170, 250);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(50, 30);
            this.btnNext.TabIndex = 14;
            this.btnNext.Text = ">";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.LightGray;
            this.btnLast.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLast.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnLast.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnLast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLast.Location = new System.Drawing.Point(230, 250);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(50, 30);
            this.btnLast.TabIndex = 15;
            this.btnLast.Text = ">>";
            this.btnLast.UseVisualStyleBackColor = false;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(300, 250);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 30);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ViewUsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnLast);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.lblUserCount);
            this.Controls.Add(this.lblIsFirstLogin);
            this.Controls.Add(this.lblPasswordRestrictions);
            this.Controls.Add(this.lblIsBlocked);
            this.Controls.Add(this.lblIsAdmin);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblIsFirstLoginLabel);
            this.Controls.Add(this.lblPasswordRestrictionsLabel);
            this.Controls.Add(this.lblIsBlockedLabel);
            this.Controls.Add(this.lblIsAdminLabel);
            this.Controls.Add(this.lblUsernameLabel);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ViewUsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Просмотр пользователей";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsernameLabel;
        private System.Windows.Forms.Label lblIsAdminLabel;
        private System.Windows.Forms.Label lblIsBlockedLabel;
        private System.Windows.Forms.Label lblPasswordRestrictionsLabel;
        private System.Windows.Forms.Label lblIsFirstLoginLabel;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblIsAdmin;
        private System.Windows.Forms.Label lblIsBlocked;
        private System.Windows.Forms.Label lblPasswordRestrictions;
        private System.Windows.Forms.Label lblIsFirstLogin;
        private System.Windows.Forms.Label lblUserCount;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnClose;
    }
}
