using Microsoft.Data.SqlClient;

namespace AlphaAnalyticsWinForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ConfigureAppearance();
            SetStatus(string.Empty);
            tbLogin.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SetStatus(string.Empty);

            var login = tbLogin.Text.Trim();
            var password = tbPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                SetStatus("Введите логин и пароль.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
SELECT TOP 1 r.Name
FROM dbo.SystemUsers u
JOIN dbo.Roles r ON r.Id = u.RoleId
WHERE u.Login = @login AND u.Password = @password AND u.IsActive = 1
", conn);

                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                var roleObj = cmd.ExecuteScalar();

                if (roleObj == null)
                {
                    SetStatus("Неверный логин или пользователь отключён.");
                    return;
                }

                Form mainForm = roleObj.ToString() switch
                {
                    "Admin" => new MainAdminForm(login),
                    "Analyst" => new MainAnalystForm(login),
                    _ => throw new InvalidOperationException("Для пользователя назначена неизвестная роль.")
                };

                Hide();
                mainForm.FormClosed += HandleWorkspaceClosed;
                mainForm.Show();
            }
            catch (Exception ex)
            {
                SetStatus("Ошибка подключения или входа: " + ex.Message);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void HandleWorkspaceClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is MainAdminForm { LogoutRequested: true } ||
                sender is MainAnalystForm { LogoutRequested: true })
            {
                ResetCredentials();
                Show();
                Activate();
                return;
            }

            Close();
        }

        private void ConfigureAppearance()
        {
            UiTheme.ApplyFormSurface(this);
            UiTheme.StyleAccentPanel(panelBrand);
            UiTheme.StyleCard(panelLoginCard);
            UiTheme.StyleInverseHeadline(lblBrandTitle, 34F);
            UiTheme.StyleSubtle(lblBrandEyebrow, inverse: true);
            UiTheme.StyleSubtle(lblBrandText, inverse: true);
            UiTheme.StyleHeadline(lblWelcome, 24F);
            UiTheme.StyleSubtle(lblLoginHint);
            UiTheme.StyleInputLabel(label1);
            UiTheme.StyleInputLabel(label2);
            UiTheme.StyleTextBox(tbLogin);
            UiTheme.StyleTextBox(tbPassword);
            UiTheme.StyleCheckBox(chkShowPassword);
            UiTheme.StylePrimaryButton(btnLogin);
            UiTheme.StyleStatusLabel(lblStatus);
            UiTheme.StyleSubtle(lblSupport);

            AcceptButton = btnLogin;
            tbPassword.UseSystemPasswordChar = true;
        }

        private void SetStatus(string text, bool isError = true)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = isError ? UiTheme.Danger : UiTheme.Success;
            lblStatus.Visible = !string.IsNullOrWhiteSpace(text);
        }

        private void ResetCredentials()
        {
            tbPassword.Clear();
            tbPassword.UseSystemPasswordChar = true;
            chkShowPassword.Checked = false;
            SetStatus(string.Empty);
            tbLogin.Focus();
            tbLogin.SelectAll();
        }
    }
}
