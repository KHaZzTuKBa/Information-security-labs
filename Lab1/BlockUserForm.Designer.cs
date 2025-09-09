namespace Lab1
{
    partial class BlockUserForm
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
            lblTitle = new Label();
            listBoxUsers = new ListBox();
            btnBlock = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(50, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(246, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Блокировка пользователей";
            // 
            // listBoxUsers
            // 
            listBoxUsers.FormattingEnabled = true;
            listBoxUsers.ItemHeight = 15;
            listBoxUsers.Location = new Point(50, 60);
            listBoxUsers.Name = "listBoxUsers";
            listBoxUsers.Size = new Size(200, 154);
            listBoxUsers.TabIndex = 1;
            listBoxUsers.SelectedIndexChanged += listBoxUsers_SelectedIndexChanged;
            // 
            // btnBlock
            // 
            btnBlock.BackColor = Color.LightGray;
            btnBlock.FlatAppearance.BorderColor = Color.Gray;
            btnBlock.FlatAppearance.MouseDownBackColor = Color.Silver;
            btnBlock.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnBlock.FlatStyle = FlatStyle.Flat;
            btnBlock.Location = new Point(50, 230);
            btnBlock.Name = "btnBlock";
            btnBlock.Size = new Size(119, 30);
            btnBlock.TabIndex = 2;
            btnBlock.Text = "Заблокировать";
            btnBlock.UseVisualStyleBackColor = false;
            btnBlock.Click += btnBlock_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.LightGray;
            btnClose.FlatAppearance.BorderColor = Color.Gray;
            btnClose.FlatAppearance.MouseDownBackColor = Color.Silver;
            btnClose.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new Point(175, 230);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 30);
            btnClose.TabIndex = 3;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // BlockUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(300, 280);
            Controls.Add(btnClose);
            Controls.Add(btnBlock);
            Controls.Add(listBoxUsers);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BlockUserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Блокировка пользователей";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ListBox listBoxUsers;
        private System.Windows.Forms.Button btnBlock;
        private System.Windows.Forms.Button btnClose;
    }
}
