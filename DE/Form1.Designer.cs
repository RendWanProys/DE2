namespace DE
{
    partial class Form1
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
            labelLogin = new Label();
            textBoxLogin = new TextBox();
            buttonLogin = new Button();
            SuspendLayout();
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelLogin.Location = new Point(40, 35);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(49, 18);
            labelLogin.TabIndex = 0;
            labelLogin.Text = "Логин:";
            // 
            // textBoxLogin
            // 
            textBoxLogin.Font = new Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxLogin.Location = new Point(40, 60);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.PlaceholderText = "Введите логин";
            textBoxLogin.Size = new Size(300, 25);
            textBoxLogin.TabIndex = 1;
            // 
            // buttonLogin
            // 
            buttonLogin.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonLogin.Location = new Point(40, 105);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(300, 35);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "Войти";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // Form1
            // 
            AcceptButton = buttonLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 180);
            Controls.Add(buttonLogin);
            Controls.Add(textBoxLogin);
            Controls.Add(labelLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelLogin;
        private TextBox textBoxLogin;
        private Button buttonLogin;
    }
}
