using Microsoft.Data.SqlClient;

namespace AlphaAnalyticsWinForms
{
    public partial class MainAdminForm : Form
    {
        private readonly string _login;

        public bool LogoutRequested { get; private set; }

        private sealed class ChannelItem
        {
            public int Id { get; init; }

            public string Name { get; init; } = string.Empty;

            public override string ToString() => Name;
        }

        public MainAdminForm(string login, bool skipDataLoad = false)
        {
            InitializeComponent();
            _login = login;

            Text = $"Панель администратора - {_login}";
            ConfigureAppearance();
            SetStatus(string.Empty);
            ClearEditor();
            UpdateActionState(false);
            UpdateGuideState();

            if (!skipDataLoad)
            {
                TryLoadChannels();
            }
        }

        private void TryLoadChannels()
        {
            try
            {
                LoadChannels();
                UpdateActionState(cbChannel.Items.Count > 0);

                if (cbChannel.Items.Count == 0)
                {
                    SetStatus("Список каналов пуст.");
                }
            }
            catch (Exception ex)
            {
                UpdateActionState(false);
                SetStatus("Не удалось загрузить список каналов: " + ex.Message);
            }
        }

        private void LoadChannels()
        {
            cbChannel.Items.Clear();

            using var conn = new SqlConnection(AppConfig.ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand("SELECT Id, Name FROM dbo.Channels ORDER BY Name;", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cbChannel.Items.Add(new ChannelItem
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }

            if (cbChannel.Items.Count > 0)
            {
                cbChannel.SelectedIndex = 0;
            }
        }

        private void btnSaveEvent_Click(object sender, EventArgs e)
        {
            SetStatus(string.Empty);

            if (cbChannel.SelectedItem is not ChannelItem channel)
            {
                SetStatus("Выберите канал.");
                return;
            }

            var eventType = tbEventType.Text.Trim();
            var userPseudoId = tbUserPseudoId.Text.Trim();

            if (string.IsNullOrWhiteSpace(eventType))
            {
                SetStatus("Заполните поле «Тип события».");
                return;
            }

            if (string.IsNullOrWhiteSpace(userPseudoId))
            {
                SetStatus("Заполните поле «Код пользователя».");
                return;
            }

            var sessionId = tbSessionId.Text.Trim();
            var deviceType = tbDeviceType.Text.Trim();
            var payload = tbPayload.Text.Trim();

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
INSERT INTO dbo.UserEvents
(EventTime, ChannelId, EventType, UserPseudoId, SessionId, DeviceType, IpHash, Payload)
VALUES
(@time, @channelId, @eventType, @userPseudoId, @sessionId, @deviceType, NULL, @payload);", conn);

                cmd.Parameters.AddWithValue("@time", DateTime.Now);
                cmd.Parameters.AddWithValue("@channelId", channel.Id);
                cmd.Parameters.AddWithValue("@eventType", eventType);
                cmd.Parameters.AddWithValue("@userPseudoId", userPseudoId);
                cmd.Parameters.AddWithValue("@sessionId", string.IsNullOrWhiteSpace(sessionId) ? DBNull.Value : sessionId);
                cmd.Parameters.AddWithValue("@deviceType", string.IsNullOrWhiteSpace(deviceType) ? DBNull.Value : deviceType);
                cmd.Parameters.AddWithValue("@payload", string.IsNullOrWhiteSpace(payload) ? DBNull.Value : payload);

                cmd.ExecuteNonQuery();

                ClearEditor();
                SetStatus("Событие сохранено.", isError: false);
                tbEventType.Focus();
            }
            catch (Exception ex)
            {
                SetStatus("Ошибка сохранения: " + ex.Message);
            }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearEditor();
            SetStatus(string.Empty);
            tbEventType.Focus();
        }

        private void btnToggleGuide_Click(object sender, EventArgs e)
        {
            panelGuideDetails.Visible = !panelGuideDetails.Visible;
            UpdateGuideState();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void ConfigureAppearance()
        {
            UiTheme.ApplyFormSurface(this);
            UiTheme.StyleAccentPanel(panelHeader);
            UiTheme.StyleCard(panelFormCard);
            UiTheme.StyleCard(panelGuideCard, tinted: true);
            UiTheme.StyleInverseHeadline(lblHeaderTitle, 26F);
            UiTheme.StyleSubtle(lblHeaderSubtitle, inverse: true);
            UiTheme.StyleHeadline(lblFormTitle, 18F);
            UiTheme.StyleSubtle(lblFormText);
            UiTheme.StyleHeadline(lblGuideTitle, 18F);
            UiTheme.StyleSubtle(lblGuideText);
            UiTheme.StyleSubtle(lblGuideItem1);
            UiTheme.StyleSubtle(lblGuideItem2);
            UiTheme.StyleSubtle(lblGuideItem3);
            UiTheme.StyleInputLabel(label1);
            UiTheme.StyleInputLabel(label2);
            UiTheme.StyleInputLabel(label3);
            UiTheme.StyleInputLabel(label4);
            UiTheme.StyleInputLabel(label5);
            UiTheme.StyleInputLabel(label6);
            UiTheme.StyleComboBox(cbChannel);
            UiTheme.StyleTextBox(tbEventType);
            UiTheme.StyleTextBox(tbUserPseudoId);
            UiTheme.StyleTextBox(tbSessionId);
            UiTheme.StyleTextBox(tbDeviceType);
            UiTheme.StyleTextBox(tbPayload);
            UiTheme.StylePrimaryButton(btnSaveEvent);
            UiTheme.StyleSecondaryButton(btnClearForm);
            UiTheme.StyleSecondaryButton(btnToggleGuide);
            UiTheme.StyleSecondaryButton(btnLogout);
            UiTheme.StyleStatusLabel(lblStatus);

            lblHeaderTitle.Text = "Создание событий";
            lblHeaderSubtitle.Text = $"Пользователь: {_login}";
            lblFormText.Text = "Заполните форму и нажмите «Сохранить».";
            lblGuideTitle.Text = "Подсказки";
            lblGuideText.Text = "Короткая справка открывается по кнопке ниже.";
            lblGuideItem1.Text = "Заполняйте только те поля, которые действительно нужны.";
            lblGuideItem2.Text = "Код пользователя поможет связать несколько событий между собой.";
            lblGuideItem3.Text = "Дополнительные данные можно оставить пустыми.";
        }

        private void SetStatus(string text, bool isError = true)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = isError ? UiTheme.Danger : UiTheme.Success;
            lblStatus.Visible = !string.IsNullOrWhiteSpace(text);
        }

        private void ClearEditor()
        {
            tbEventType.Clear();
            tbUserPseudoId.Clear();
            tbSessionId.Clear();
            tbDeviceType.Clear();
            tbPayload.Clear();
        }

        private void UpdateActionState(bool enabled)
        {
            cbChannel.Enabled = enabled;
            btnSaveEvent.Enabled = enabled;
            btnClearForm.Enabled = enabled;
        }

        private void UpdateGuideState()
        {
            btnToggleGuide.Text = panelGuideDetails.Visible ? "Скрыть подсказки" : "Показать подсказки";
        }
    }
}
