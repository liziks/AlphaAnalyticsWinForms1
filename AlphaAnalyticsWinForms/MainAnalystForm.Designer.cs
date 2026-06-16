namespace AlphaAnalyticsWinForms
{
    partial class MainAnalystForm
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
            panelHeader = new Panel();
            btnLogout = new Button();
            btnExportCsv = new Button();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            panelFilters = new Panel();
            btnLoadEvents = new Button();
            btnCalc = new Button();
            btnResetFilters = new Button();
            tbEventType = new TextBox();
            lblEventFilter = new Label();
            cbChannel = new ComboBox();
            lblChannelFilter = new Label();
            dtTo = new DateTimePicker();
            lblDateTo = new Label();
            dtFrom = new DateTimePicker();
            lblDateFrom = new Label();
            lblFiltersHint = new Label();
            lblFiltersTitle = new Label();
            panelMetricEvents = new Panel();
            lblEventsCount = new Label();
            lblEventsCaption = new Label();
            panelMetricUsers = new Panel();
            lblUsersCount = new Label();
            lblUsersCaption = new Label();
            panelMetricDau = new Panel();
            lblAvgDau = new Label();
            lblDauCaption = new Label();
            panelInsightCard = new Panel();
            lblInsightText = new Label();
            lblInsightTitle = new Label();
            panelTopEvents = new Panel();
            dgTopEventTypes = new DataGridView();
            lblTopEventsText = new Label();
            lblTopEventsTitle = new Label();
            panelEventsJournal = new Panel();
            dgEvents = new DataGridView();
            lblEventsTableText = new Label();
            lblEventsTableTitle = new Label();
            panelHeader.SuspendLayout();
            panelFilters.SuspendLayout();
            panelMetricEvents.SuspendLayout();
            panelMetricUsers.SuspendLayout();
            panelMetricDau.SuspendLayout();
            panelInsightCard.SuspendLayout();
            panelTopEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgTopEventTypes).BeginInit();
            panelEventsJournal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgEvents).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(btnExportCsv);
            panelHeader.Controls.Add(lblHeaderSubtitle);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1360, 132);
            panelHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(1004, 41);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(146, 42);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Выйти";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.Location = new Point(1174, 41);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(154, 42);
            btnExportCsv.TabIndex = 2;
            btnExportCsv.Text = "Экспорт CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Location = new Point(34, 81);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(347, 15);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Собирайте срезы по каналам, смотрите метрики и выгружайте журнал событий.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Location = new Point(32, 39);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(85, 15);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Аналитика событий";
            // 
            // panelFilters
            // 
            panelFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFilters.Controls.Add(btnLoadEvents);
            panelFilters.Controls.Add(btnCalc);
            panelFilters.Controls.Add(btnResetFilters);
            panelFilters.Controls.Add(tbEventType);
            panelFilters.Controls.Add(lblEventFilter);
            panelFilters.Controls.Add(cbChannel);
            panelFilters.Controls.Add(lblChannelFilter);
            panelFilters.Controls.Add(dtTo);
            panelFilters.Controls.Add(lblDateTo);
            panelFilters.Controls.Add(dtFrom);
            panelFilters.Controls.Add(lblDateFrom);
            panelFilters.Controls.Add(lblFiltersHint);
            panelFilters.Controls.Add(lblFiltersTitle);
            panelFilters.Location = new Point(24, 156);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1312, 136);
            panelFilters.TabIndex = 1;
            // 
            // btnLoadEvents
            // 
            btnLoadEvents.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoadEvents.Location = new Point(1150, 82);
            btnLoadEvents.Name = "btnLoadEvents";
            btnLoadEvents.Size = new Size(130, 40);
            btnLoadEvents.TabIndex = 12;
            btnLoadEvents.Text = "Показать журнал";
            btnLoadEvents.UseVisualStyleBackColor = true;
            btnLoadEvents.Click += btnLoadEvents_Click;
            // 
            // btnCalc
            // 
            btnCalc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCalc.Location = new Point(1016, 82);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(120, 40);
            btnCalc.TabIndex = 11;
            btnCalc.Text = "Рассчитать";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnResetFilters
            // 
            btnResetFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetFilters.Location = new Point(882, 82);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(120, 40);
            btnResetFilters.TabIndex = 10;
            btnResetFilters.Text = "Сбросить";
            btnResetFilters.UseVisualStyleBackColor = true;
            btnResetFilters.Click += btnResetFilters_Click;
            // 
            // tbEventType
            // 
            tbEventType.Location = new Point(640, 91);
            tbEventType.Name = "tbEventType";
            tbEventType.PlaceholderText = "Если нужен только один тип";
            tbEventType.Size = new Size(214, 23);
            tbEventType.TabIndex = 9;
            // 
            // lblEventFilter
            // 
            lblEventFilter.AutoSize = true;
            lblEventFilter.Location = new Point(640, 67);
            lblEventFilter.Name = "lblEventFilter";
            lblEventFilter.Size = new Size(77, 15);
            lblEventFilter.TabIndex = 8;
            lblEventFilter.Text = "Тип события";
            // 
            // cbChannel
            // 
            cbChannel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChannel.FormattingEnabled = true;
            cbChannel.Location = new Point(416, 91);
            cbChannel.Name = "cbChannel";
            cbChannel.Size = new Size(194, 23);
            cbChannel.TabIndex = 7;
            // 
            // lblChannelFilter
            // 
            lblChannelFilter.AutoSize = true;
            lblChannelFilter.Location = new Point(416, 67);
            lblChannelFilter.Name = "lblChannelFilter";
            lblChannelFilter.Size = new Size(43, 15);
            lblChannelFilter.TabIndex = 6;
            lblChannelFilter.Text = "Канал";
            // 
            // dtTo
            // 
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(224, 91);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(164, 23);
            dtTo.TabIndex = 5;
            // 
            // lblDateTo
            // 
            lblDateTo.AutoSize = true;
            lblDateTo.Location = new Point(224, 67);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(20, 15);
            lblDateTo.TabIndex = 4;
            lblDateTo.Text = "По";
            // 
            // dtFrom
            // 
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(32, 91);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(164, 23);
            dtFrom.TabIndex = 3;
            // 
            // lblDateFrom
            // 
            lblDateFrom.AutoSize = true;
            lblDateFrom.Location = new Point(32, 67);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new Size(14, 15);
            lblDateFrom.TabIndex = 2;
            lblDateFrom.Text = "С";
            // 
            // lblFiltersHint
            // 
            lblFiltersHint.AutoSize = true;
            lblFiltersHint.Location = new Point(32, 40);
            lblFiltersHint.Name = "lblFiltersHint";
            lblFiltersHint.Size = new Size(328, 15);
            lblFiltersHint.TabIndex = 1;
            lblFiltersHint.Text = "Задайте период и канал.";
            // 
            // lblFiltersTitle
            // 
            lblFiltersTitle.AutoSize = true;
            lblFiltersTitle.Location = new Point(32, 16);
            lblFiltersTitle.Name = "lblFiltersTitle";
            lblFiltersTitle.Size = new Size(114, 15);
            lblFiltersTitle.TabIndex = 0;
            lblFiltersTitle.Text = "Фильтры анализа";
            // 
            // panelMetricEvents
            // 
            panelMetricEvents.Controls.Add(lblEventsCount);
            panelMetricEvents.Controls.Add(lblEventsCaption);
            panelMetricEvents.Location = new Point(24, 316);
            panelMetricEvents.Name = "panelMetricEvents";
            panelMetricEvents.Size = new Size(316, 108);
            panelMetricEvents.TabIndex = 2;
            // 
            // lblEventsCount
            // 
            lblEventsCount.AutoSize = true;
            lblEventsCount.Location = new Point(24, 50);
            lblEventsCount.Name = "lblEventsCount";
            lblEventsCount.Size = new Size(13, 15);
            lblEventsCount.TabIndex = 1;
            lblEventsCount.Text = "0";
            // 
            // lblEventsCaption
            // 
            lblEventsCaption.AutoSize = true;
            lblEventsCaption.Location = new Point(24, 22);
            lblEventsCaption.Name = "lblEventsCaption";
            lblEventsCaption.Size = new Size(58, 15);
            lblEventsCaption.TabIndex = 0;
            lblEventsCaption.Text = "События";
            // 
            // panelMetricUsers
            // 
            panelMetricUsers.Controls.Add(lblUsersCount);
            panelMetricUsers.Controls.Add(lblUsersCaption);
            panelMetricUsers.Location = new Point(356, 316);
            panelMetricUsers.Name = "panelMetricUsers";
            panelMetricUsers.Size = new Size(316, 108);
            panelMetricUsers.TabIndex = 3;
            // 
            // lblUsersCount
            // 
            lblUsersCount.AutoSize = true;
            lblUsersCount.Location = new Point(24, 50);
            lblUsersCount.Name = "lblUsersCount";
            lblUsersCount.Size = new Size(13, 15);
            lblUsersCount.TabIndex = 1;
            lblUsersCount.Text = "0";
            // 
            // lblUsersCaption
            // 
            lblUsersCaption.AutoSize = true;
            lblUsersCaption.Location = new Point(24, 22);
            lblUsersCaption.Name = "lblUsersCaption";
            lblUsersCaption.Size = new Size(95, 15);
            lblUsersCaption.TabIndex = 0;
            lblUsersCaption.Text = "Пользователи";
            // 
            // panelMetricDau
            // 
            panelMetricDau.Controls.Add(lblAvgDau);
            panelMetricDau.Controls.Add(lblDauCaption);
            panelMetricDau.Location = new Point(688, 316);
            panelMetricDau.Name = "panelMetricDau";
            panelMetricDau.Size = new Size(316, 108);
            panelMetricDau.TabIndex = 4;
            // 
            // lblAvgDau
            // 
            lblAvgDau.AutoSize = true;
            lblAvgDau.Location = new Point(24, 50);
            lblAvgDau.Name = "lblAvgDau";
            lblAvgDau.Size = new Size(13, 15);
            lblAvgDau.TabIndex = 1;
            lblAvgDau.Text = "0";
            // 
            // lblDauCaption
            // 
            lblDauCaption.AutoSize = true;
            lblDauCaption.Location = new Point(24, 22);
            lblDauCaption.Name = "lblDauCaption";
            lblDauCaption.Size = new Size(87, 15);
            lblDauCaption.TabIndex = 0;
            lblDauCaption.Text = "Средний DAU";
            // 
            // panelInsightCard
            // 
            panelInsightCard.Controls.Add(lblInsightText);
            panelInsightCard.Controls.Add(lblInsightTitle);
            panelInsightCard.Location = new Point(1020, 316);
            panelInsightCard.Name = "panelInsightCard";
            panelInsightCard.Size = new Size(316, 108);
            panelInsightCard.TabIndex = 5;
            // 
            // lblInsightText
            // 
            lblInsightText.AutoSize = true;
            lblInsightText.Location = new Point(24, 46);
            lblInsightText.MaximumSize = new Size(268, 0);
            lblInsightText.Name = "lblInsightText";
            lblInsightText.Size = new Size(262, 30);
            lblInsightText.TabIndex = 1;
            lblInsightText.Text = "Выберите период и нажмите нужную кнопку.";
            // 
            // lblInsightTitle
            // 
            lblInsightTitle.AutoSize = true;
            lblInsightTitle.Location = new Point(24, 22);
            lblInsightTitle.Name = "lblInsightTitle";
            lblInsightTitle.Size = new Size(57, 15);
            lblInsightTitle.TabIndex = 0;
            lblInsightTitle.Text = "Итог по выборке";
            // 
            // panelTopEvents
            // 
            panelTopEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelTopEvents.Controls.Add(dgTopEventTypes);
            panelTopEvents.Controls.Add(lblTopEventsText);
            panelTopEvents.Controls.Add(lblTopEventsTitle);
            panelTopEvents.Location = new Point(24, 448);
            panelTopEvents.Name = "panelTopEvents";
            panelTopEvents.Size = new Size(412, 324);
            panelTopEvents.TabIndex = 6;
            // 
            // dgTopEventTypes
            // 
            dgTopEventTypes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgTopEventTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTopEventTypes.Location = new Point(24, 76);
            dgTopEventTypes.Name = "dgTopEventTypes";
            dgTopEventTypes.ReadOnly = true;
            dgTopEventTypes.Size = new Size(364, 224);
            dgTopEventTypes.TabIndex = 2;
            // 
            // lblTopEventsText
            // 
            lblTopEventsText.AutoSize = true;
            lblTopEventsText.Location = new Point(24, 40);
            lblTopEventsText.Name = "lblTopEventsText";
            lblTopEventsText.Size = new Size(243, 15);
            lblTopEventsText.TabIndex = 1;
            lblTopEventsText.Text = "Пять самых частых действий.";
            // 
            // lblTopEventsTitle
            // 
            lblTopEventsTitle.AutoSize = true;
            lblTopEventsTitle.Location = new Point(24, 17);
            lblTopEventsTitle.Name = "lblTopEventsTitle";
            lblTopEventsTitle.Size = new Size(130, 15);
            lblTopEventsTitle.TabIndex = 0;
            lblTopEventsTitle.Text = "Популярные события";
            // 
            // panelEventsJournal
            // 
            panelEventsJournal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelEventsJournal.Controls.Add(dgEvents);
            panelEventsJournal.Controls.Add(lblEventsTableText);
            panelEventsJournal.Controls.Add(lblEventsTableTitle);
            panelEventsJournal.Location = new Point(452, 448);
            panelEventsJournal.Name = "panelEventsJournal";
            panelEventsJournal.Size = new Size(884, 324);
            panelEventsJournal.TabIndex = 7;
            // 
            // dgEvents
            // 
            dgEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgEvents.Location = new Point(24, 76);
            dgEvents.Name = "dgEvents";
            dgEvents.ReadOnly = true;
            dgEvents.Size = new Size(836, 224);
            dgEvents.TabIndex = 2;
            // 
            // lblEventsTableText
            // 
            lblEventsTableText.AutoSize = true;
            lblEventsTableText.Location = new Point(24, 40);
            lblEventsTableText.Name = "lblEventsTableText";
            lblEventsTableText.Size = new Size(219, 15);
            lblEventsTableText.TabIndex = 1;
            lblEventsTableText.Text = "До 500 событий по выбранным фильтрам.";
            // 
            // lblEventsTableTitle
            // 
            lblEventsTableTitle.AutoSize = true;
            lblEventsTableTitle.Location = new Point(24, 17);
            lblEventsTableTitle.Name = "lblEventsTableTitle";
            lblEventsTableTitle.Size = new Size(106, 15);
            lblEventsTableTitle.TabIndex = 0;
            lblEventsTableTitle.Text = "Последние записи";
            // 
            // MainAnalystForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1360, 796);
            Controls.Add(panelEventsJournal);
            Controls.Add(panelTopEvents);
            Controls.Add(panelInsightCard);
            Controls.Add(panelMetricDau);
            Controls.Add(panelMetricUsers);
            Controls.Add(panelMetricEvents);
            Controls.Add(panelFilters);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1376, 835);
            Name = "MainAnalystForm";
            Text = "Аналитика событий";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelMetricEvents.ResumeLayout(false);
            panelMetricEvents.PerformLayout();
            panelMetricUsers.ResumeLayout(false);
            panelMetricUsers.PerformLayout();
            panelMetricDau.ResumeLayout(false);
            panelMetricDau.PerformLayout();
            panelInsightCard.ResumeLayout(false);
            panelInsightCard.PerformLayout();
            panelTopEvents.ResumeLayout(false);
            panelTopEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgTopEventTypes).EndInit();
            panelEventsJournal.ResumeLayout(false);
            panelEventsJournal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgEvents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Button btnLogout;
        private Button btnExportCsv;
        private Label lblHeaderSubtitle;
        private Label lblHeaderTitle;
        private Panel panelFilters;
        private Button btnLoadEvents;
        private Button btnCalc;
        private Button btnResetFilters;
        private TextBox tbEventType;
        private Label lblEventFilter;
        private ComboBox cbChannel;
        private Label lblChannelFilter;
        private DateTimePicker dtTo;
        private Label lblDateTo;
        private DateTimePicker dtFrom;
        private Label lblDateFrom;
        private Label lblFiltersHint;
        private Label lblFiltersTitle;
        private Panel panelMetricEvents;
        private Label lblEventsCount;
        private Label lblEventsCaption;
        private Panel panelMetricUsers;
        private Label lblUsersCount;
        private Label lblUsersCaption;
        private Panel panelMetricDau;
        private Label lblAvgDau;
        private Label lblDauCaption;
        private Panel panelInsightCard;
        private Label lblInsightText;
        private Label lblInsightTitle;
        private Panel panelTopEvents;
        private DataGridView dgTopEventTypes;
        private Label lblTopEventsText;
        private Label lblTopEventsTitle;
        private Panel panelEventsJournal;
        private DataGridView dgEvents;
        private Label lblEventsTableText;
        private Label lblEventsTableTitle;
    }
}
