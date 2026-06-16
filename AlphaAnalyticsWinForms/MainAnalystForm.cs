using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace AlphaAnalyticsWinForms
{
    public partial class MainAnalystForm : Form
    {
        private readonly string _login;

        public bool LogoutRequested { get; private set; }

        private sealed class ChannelItem
        {
            public int Id { get; init; }

            public string Name { get; init; } = string.Empty;

            public override string ToString() => Name;
        }

        public MainAnalystForm(string login, bool skipDataLoad = false)
        {
            InitializeComponent();

            _login = login;
            Text = $"Аналитика событий - {_login}";
            ConfigureAppearance();
            ResetFilters();
            UpdateActionState(false);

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
                    SetInsightText("Список каналов пуст.");
                }
            }
            catch (Exception ex)
            {
                UpdateActionState(false);
                SetInsightText("Не удалось загрузить список каналов: " + ex.Message);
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

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!TryGetFilters(out var fromDate, out var toDate, out var channelId, out var eventType))
            {
                return;
            }

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                int eventsCount;
                int usersCount;

                using (var cmd = new SqlCommand(@"
SELECT
    COUNT(*) AS EventsCount,
    COUNT(DISTINCT UserPseudoId) AS UsersCount
FROM dbo.UserEvents
WHERE EventTime >= @from AND EventTime < @to
  AND ChannelId = @channelId
  AND (@eventType = '' OR EventType = @eventType);", conn))
                {
                    cmd.Parameters.AddWithValue("@from", fromDate);
                    cmd.Parameters.AddWithValue("@to", toDate);
                    cmd.Parameters.AddWithValue("@channelId", channelId);
                    cmd.Parameters.AddWithValue("@eventType", eventType);

                    using var reader = cmd.ExecuteReader();
                    reader.Read();
                    eventsCount = Convert.ToInt32(reader[0]);
                    usersCount = Convert.ToInt32(reader[1]);
                }

                var avgDau = CalcAvgDau(conn, fromDate, toDate, channelId, eventType);
                var topEventName = LoadTopEventTypes(conn, fromDate, toDate, channelId, eventType);

                UpdateLabels(eventsCount, usersCount, avgDau);
                UpdateInsightSummary(eventsCount, usersCount, avgDau, topEventName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось рассчитать показатели: " + ex.Message);
            }
        }

        private int CalcAvgDau(SqlConnection conn, DateTime from, DateTime to, int channelId, string eventType)
        {
            using var cmd = new SqlCommand(@"
WITH Daily AS (
    SELECT
        CAST(EventTime AS date) AS [Day],
        COUNT(DISTINCT UserPseudoId) AS Dau
    FROM dbo.UserEvents
    WHERE EventTime >= @from AND EventTime < @to
      AND ChannelId = @channelId
      AND (@eventType = '' OR EventType = @eventType)
    GROUP BY CAST(EventTime AS date)
)
SELECT ISNULL(AVG(CAST(Dau AS float)), 0)
FROM Daily;", conn);

            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);
            cmd.Parameters.AddWithValue("@channelId", channelId);
            cmd.Parameters.AddWithValue("@eventType", eventType);

            return (int)Math.Round(Convert.ToDouble(cmd.ExecuteScalar()));
        }

        private string? LoadTopEventTypes(SqlConnection conn, DateTime from, DateTime to, int channelId, string eventType)
        {
            using var cmd = new SqlCommand(@"
SELECT TOP 5 EventType, COUNT(*) AS Cnt
FROM dbo.UserEvents
WHERE EventTime >= @from AND EventTime < @to
  AND ChannelId = @channelId
  AND (@eventType = '' OR EventType = @eventType)
GROUP BY EventType
ORDER BY Cnt DESC;", conn);

            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);
            cmd.Parameters.AddWithValue("@channelId", channelId);
            cmd.Parameters.AddWithValue("@eventType", eventType);

            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            dgTopEventTypes.DataSource = table;
            ConfigureTopEventsGrid();

            return table.Rows.Count > 0 ? table.Rows[0]["EventType"]?.ToString() : null;
        }

        private void btnLoadEvents_Click(object sender, EventArgs e)
        {
            if (!TryGetFilters(out var fromDate, out var toDate, out var channelId, out var eventType))
            {
                return;
            }

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
SELECT TOP 500
    ue.Id,
    ue.EventTime,
    c.Name AS Channel,
    ue.EventType,
    ue.UserPseudoId,
    ue.SessionId,
    ue.DeviceType,
    ue.Payload
FROM dbo.UserEvents ue
JOIN dbo.Channels c ON c.Id = ue.ChannelId
WHERE ue.EventTime >= @from AND ue.EventTime < @to
  AND ue.ChannelId = @channelId
  AND (@eventType = '' OR ue.EventType = @eventType)
ORDER BY ue.EventTime DESC;", conn);

                cmd.Parameters.AddWithValue("@from", fromDate);
                cmd.Parameters.AddWithValue("@to", toDate);
                cmd.Parameters.AddWithValue("@channelId", channelId);
                cmd.Parameters.AddWithValue("@eventType", eventType);

                using var adapter = new SqlDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);

                dgEvents.DataSource = table;
                ConfigureJournalGrid();

                btnExportCsv.Enabled = table.Rows.Count > 0;
                SetInsightText(table.Rows.Count == 0
                    ? "По выбранным фильтрам записей нет."
                    : $"Показано записей: {table.Rows.Count:N0}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить журнал: " + ex.Message);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgEvents.DataSource == null || dgEvents.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"events_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            ExportDataGridViewToCsv(dgEvents, saveDialog.FileName);
            MessageBox.Show("Файл сохранён.");
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            ResetFilters();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private static void ExportDataGridViewToCsv(DataGridView grid, string filePath)
        {
            var builder = new StringBuilder();

            for (var i = 0; i < grid.Columns.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(';');
                }

                builder.Append(EscapeCsv(grid.Columns[i].HeaderText));
            }

            builder.AppendLine();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                for (var i = 0; i < grid.Columns.Count; i++)
                {
                    if (i > 0)
                    {
                        builder.Append(';');
                    }

                    builder.Append(EscapeCsv(row.Cells[i].Value?.ToString() ?? string.Empty));
                }

                builder.AppendLine();
            }

            File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(true));
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }

        private bool TryGetFilters(out DateTime fromDate, out DateTime toDate, out int channelId, out string eventType)
        {
            fromDate = dtFrom.Value.Date;
            toDate = dtTo.Value.Date.AddDays(1);
            channelId = 0;
            eventType = tbEventType.Text.Trim();

            if (toDate <= fromDate)
            {
                MessageBox.Show("Дата \"по\" не может быть раньше даты \"с\".");
                return false;
            }

            if (cbChannel.SelectedItem is not ChannelItem channel)
            {
                MessageBox.Show("Выберите канал.");
                return false;
            }

            channelId = channel.Id;
            return true;
        }

        private void ConfigureAppearance()
        {
            UiTheme.ApplyFormSurface(this);
            UiTheme.StyleAccentPanel(panelHeader);
            UiTheme.StyleCard(panelFilters);
            UiTheme.StyleCard(panelMetricEvents);
            UiTheme.StyleCard(panelMetricUsers);
            UiTheme.StyleCard(panelMetricDau);
            UiTheme.StyleCard(panelInsightCard, tinted: true);
            UiTheme.StyleCard(panelTopEvents);
            UiTheme.StyleCard(panelEventsJournal);
            UiTheme.StyleInverseHeadline(lblHeaderTitle, 26F);
            UiTheme.StyleSubtle(lblHeaderSubtitle, inverse: true);
            UiTheme.StyleHeadline(lblFiltersTitle, 18F);
            UiTheme.StyleSubtle(lblFiltersHint);
            UiTheme.StyleInputLabel(lblDateFrom);
            UiTheme.StyleInputLabel(lblDateTo);
            UiTheme.StyleInputLabel(lblChannelFilter);
            UiTheme.StyleInputLabel(lblEventFilter);
            UiTheme.StyleInputLabel(lblEventsCaption);
            UiTheme.StyleInputLabel(lblUsersCaption);
            UiTheme.StyleInputLabel(lblDauCaption);
            UiTheme.StyleHeadline(lblInsightTitle, 16F);
            UiTheme.StyleSubtle(lblInsightText);
            UiTheme.StyleHeadline(lblTopEventsTitle, 16F);
            UiTheme.StyleSubtle(lblTopEventsText);
            UiTheme.StyleHeadline(lblEventsTableTitle, 16F);
            UiTheme.StyleSubtle(lblEventsTableText);
            UiTheme.StyleDatePicker(dtFrom);
            UiTheme.StyleDatePicker(dtTo);
            UiTheme.StyleComboBox(cbChannel);
            UiTheme.StyleTextBox(tbEventType);
            UiTheme.StylePrimaryButton(btnCalc);
            UiTheme.StyleSecondaryButton(btnResetFilters);
            UiTheme.StyleSecondaryButton(btnLoadEvents);
            UiTheme.StyleSecondaryButton(btnExportCsv);
            UiTheme.StyleSecondaryButton(btnLogout);
            UiTheme.StyleMetricValue(lblEventsCount);
            UiTheme.StyleMetricValue(lblUsersCount);
            UiTheme.StyleMetricValue(lblAvgDau);
            UiTheme.StyleGrid(dgTopEventTypes);
            UiTheme.StyleGrid(dgEvents);

            lblHeaderTitle.Text = "Аналитика событий";
            lblHeaderSubtitle.Text = $"Пользователь: {_login}";
            lblFiltersHint.Text = "Задайте период и канал.";
            lblInsightTitle.Text = "Итог по выборке";
            lblTopEventsTitle.Text = "Популярные события";
            lblTopEventsText.Text = "Пять самых частых действий.";
            lblEventsTableTitle.Text = "Последние записи";
            lblEventsTableText.Text = "До 500 событий по выбранным фильтрам.";
        }

        private void ResetFilters()
        {
            dtTo.Value = DateTime.Today;
            dtFrom.Value = DateTime.Today.AddDays(-6);
            tbEventType.Clear();
            UpdateLabels(0, 0, 0);
            dgTopEventTypes.DataSource = null;
            dgEvents.DataSource = null;
            btnExportCsv.Enabled = false;
            SetInsightText("Выберите период и нажмите нужную кнопку.");
        }

        private void UpdateLabels(int eventsCount, int usersCount, int avgDau)
        {
            lblEventsCount.Text = eventsCount.ToString("N0");
            lblUsersCount.Text = usersCount.ToString("N0");
            lblAvgDau.Text = avgDau.ToString("N0");
        }

        private void UpdateInsightSummary(int eventsCount, int usersCount, int avgDau, string? topEventName)
        {
            if (eventsCount == 0)
            {
                SetInsightText("По выбранным фильтрам ничего не найдено.");
                return;
            }

            var topEventText = string.IsNullOrWhiteSpace(topEventName)
                ? "Самый частый тип события не определён."
                : $"Чаще всего встречается: {topEventName}.";

            SetInsightText($"Всего событий: {eventsCount:N0}. Пользователей: {usersCount:N0}. Среднее число активных пользователей в день: {avgDau:N0}. {topEventText}");
        }

        private void SetInsightText(string text)
        {
            lblInsightText.Text = text;
        }

        private void UpdateActionState(bool enabled)
        {
            cbChannel.Enabled = enabled;
            btnCalc.Enabled = enabled;
            btnResetFilters.Enabled = enabled;
            btnLoadEvents.Enabled = enabled;
        }

        private void ConfigureTopEventsGrid()
        {
            if (dgTopEventTypes.Columns.Count == 0)
            {
                return;
            }

            dgTopEventTypes.Columns["EventType"].HeaderText = "Событие";
            dgTopEventTypes.Columns["Cnt"].HeaderText = "Сколько раз";
            dgTopEventTypes.Columns["EventType"].FillWeight = 68;
            dgTopEventTypes.Columns["Cnt"].FillWeight = 32;
        }

        private void ConfigureJournalGrid()
        {
            if (dgEvents.Columns.Count == 0)
            {
                return;
            }

            dgEvents.Columns["Id"].HeaderText = "ID";
            dgEvents.Columns["EventTime"].HeaderText = "Когда";
            dgEvents.Columns["Channel"].HeaderText = "Канал";
            dgEvents.Columns["EventType"].HeaderText = "Событие";
            dgEvents.Columns["UserPseudoId"].HeaderText = "Пользователь";
            dgEvents.Columns["SessionId"].HeaderText = "Сессия";
            dgEvents.Columns["DeviceType"].HeaderText = "Устройство";
            dgEvents.Columns["Payload"].HeaderText = "Данные";

            dgEvents.Columns["Id"].FillWeight = 10;
            dgEvents.Columns["EventTime"].FillWeight = 18;
            dgEvents.Columns["Channel"].FillWeight = 14;
            dgEvents.Columns["EventType"].FillWeight = 16;
            dgEvents.Columns["UserPseudoId"].FillWeight = 14;
            dgEvents.Columns["SessionId"].FillWeight = 12;
            dgEvents.Columns["DeviceType"].FillWeight = 12;
            dgEvents.Columns["Payload"].FillWeight = 24;
        }
    }
}
