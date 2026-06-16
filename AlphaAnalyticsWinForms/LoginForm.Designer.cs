namespace AlphaAnalyticsWinForms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelBrand = new Panel();
            lblBrandText = new Label();
            lblBrandTitle = new Label();
            lblBrandEyebrow = new Label();
            pictureBox1 = new PictureBox();
            panelLoginCard = new Panel();
            lblSupport = new Label();
            lblStatus = new Label();
            btnLogin = new Button();
            chkShowPassword = new CheckBox();
            tbPassword = new TextBox();
            label2 = new Label();
            tbLogin = new TextBox();
            label1 = new Label();
            lblLoginHint = new Label();
            lblWelcome = new Label();
            panelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelLoginCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelBrand
            // 
            panelBrand.Controls.Add(lblBrandText);
            panelBrand.Controls.Add(lblBrandTitle);
            panelBrand.Controls.Add(lblBrandEyebrow);
            panelBrand.Controls.Add(pictureBox1);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Location = new Point(0, 0);
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(440, 680);
            panelBrand.TabIndex = 0;
            // 
            // lblBrandText
            // 
            lblBrandText.AutoSize = true;
            lblBrandText.Location = new Point(56, 362);
            lblBrandText.MaximumSize = new Size(320, 0);
            lblBrandText.Name = "lblBrandText";
            lblBrandText.Size = new Size(317, 45);
            lblBrandText.TabIndex = 3;
            lblBrandText.Text = "Единое пространство для загрузки событий, оперативного контроля и быстрого аналитического просмотра данных.";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Location = new Point(52, 188);
            lblBrandTitle.MaximumSize = new Size(320, 0);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(271, 90);
            lblBrandTitle.TabIndex = 2;
            lblBrandTitle.Text = "Панель\r\nуправления\r\nAlpha Analytics";
            // 
            // lblBrandEyebrow
            // 
            lblBrandEyebrow.AutoSize = true;
            lblBrandEyebrow.Location = new Point(58, 148);
            lblBrandEyebrow.Name = "lblBrandEyebrow";
            lblBrandEyebrow.Size = new Size(103, 15);
            lblBrandEyebrow.TabIndex = 1;
            lblBrandEyebrow.Text = "ALPHA ANALYTICS";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.alfa_bank_logo_0;
            pictureBox1.Location = new Point(52, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(184, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panelLoginCard
            // 
            panelLoginCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelLoginCard.Controls.Add(lblSupport);
            panelLoginCard.Controls.Add(lblStatus);
            panelLoginCard.Controls.Add(btnLogin);
            panelLoginCard.Controls.Add(chkShowPassword);
            panelLoginCard.Controls.Add(tbPassword);
            panelLoginCard.Controls.Add(label2);
            panelLoginCard.Controls.Add(tbLogin);
            panelLoginCard.Controls.Add(label1);
            panelLoginCard.Controls.Add(lblLoginHint);
            panelLoginCard.Controls.Add(lblWelcome);
            panelLoginCard.Location = new Point(596, 72);
            panelLoginCard.Name = "panelLoginCard";
            panelLoginCard.Size = new Size(440, 536);
            panelLoginCard.TabIndex = 1;
            // 
            // lblSupport
            // 
            lblSupport.AutoSize = true;
            lblSupport.Location = new Point(42, 470);
            lblSupport.Name = "lblSupport";
            lblSupport.Size = new Size(282, 15);
            lblSupport.TabIndex = 9;
            lblSupport.Text = "Доступ выдается администратором системы Alpha Analytics.";
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(42, 378);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(356, 54);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "status";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(42, 318);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(356, 46);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Войти в систему";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(42, 278);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(126, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Показать пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(42, 240);
            tbPassword.Name = "tbPassword";
            tbPassword.PlaceholderText = "Введите пароль";
            tbPassword.Size = new Size(356, 23);
            tbPassword.TabIndex = 5;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 216);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 4;
            label2.Text = "Пароль";
            // 
            // tbLogin
            // 
            tbLogin.Location = new Point(42, 166);
            tbLogin.Name = "tbLogin";
            tbLogin.PlaceholderText = "Введите логин";
            tbLogin.Size = new Size(356, 23);
            tbLogin.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 142);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 2;
            label1.Text = "Логин";
            // 
            // lblLoginHint
            // 
            lblLoginHint.AutoSize = true;
            lblLoginHint.Location = new Point(42, 84);
            lblLoginHint.MaximumSize = new Size(330, 0);
            lblLoginHint.Name = "lblLoginHint";
            lblLoginHint.Size = new Size(316, 30);
            lblLoginHint.TabIndex = 1;
            lblLoginHint.Text = "Используйте корпоративную учетную запись для входа в рабочее пространство.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(42, 42);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(109, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Вход в систему";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 680);
            Controls.Add(panelLoginCard);
            Controls.Add(panelBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            Text = "Alpha Analytics";
            panelBrand.ResumeLayout(false);
            panelBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelLoginCard.ResumeLayout(false);
            panelLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBrand;
        private Label lblBrandText;
        private Label lblBrandTitle;
        private Label lblBrandEyebrow;
        private PictureBox pictureBox1;
        private Panel panelLoginCard;
        private Label lblSupport;
        private Label lblStatus;
        private Button btnLogin;
        private CheckBox chkShowPassword;
        private TextBox tbPassword;
        private Label label2;
        private TextBox tbLogin;
        private Label label1;
        private Label lblLoginHint;
        private Label lblWelcome;
    }
}
