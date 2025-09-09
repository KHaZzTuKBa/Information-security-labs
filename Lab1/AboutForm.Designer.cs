namespace Lab1
{
    partial class AboutForm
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
            lblAuthor = new Label();
            lblTask = new Label();
            lblTaskDescription = new Label();
            btnOK = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(50, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(386, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Система управления пользователями";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Microsoft Sans Serif", 10F);
            lblAuthor.Location = new Point(50, 60);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(278, 17);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Автор: Замостьянов Николай ИДБ-22-05";
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblTask.Location = new Point(50, 100);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(205, 17);
            lblTask.TabIndex = 2;
            lblTask.Text = "Индивидуальное задание:";
            // 
            // lblTaskDescription
            // 
            lblTaskDescription.AutoSize = true;
            lblTaskDescription.Font = new Font("Microsoft Sans Serif", 9F);
            lblTaskDescription.Location = new Point(50, 130);
            lblTaskDescription.Name = "lblTaskDescription";
            lblTaskDescription.Size = new Size(361, 105);
            lblTaskDescription.TabIndex = 3;
            lblTaskDescription.Text = "Ограничения на выбираемые пароли:\r\nНаличие цифр и знаков препинания\r\n\r\nДисциплина: Защита информации\r\nПреподаватель: Симонов М.Ф.\r\n\r\nGitHub: https://github.com/KHaZzTuKBa/Information-security-labs";
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.LightGray;
            btnOK.FlatAppearance.BorderColor = Color.Gray;
            btnOK.FlatAppearance.MouseDownBackColor = Color.Silver;
            btnOK.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.Location = new Point(198, 252);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 30);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(465, 297);
            Controls.Add(btnOK);
            Controls.Add(lblTaskDescription);
            Controls.Add(lblTask);
            Controls.Add(lblAuthor);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblTask;
        private System.Windows.Forms.Label lblTaskDescription;
        private System.Windows.Forms.Button btnOK;
    }
}
