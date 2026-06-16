namespace AlphaAnalyticsWinForms
{
    partial class MainAdminForm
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
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            panelFormCard = new Panel();
            btnClearForm = new Button();
            lblStatus = new Label();
            btnSaveEvent = new Button();
            tbPayload = new TextBox();
            label6 = new Label();
            tbDeviceType = new TextBox();
            label5 = new Label();
            tbSessionId = new TextBox();
            label4 = new Label();
            tbUserPseudoId = new TextBox();
            label3 = new Label();
            tbEventType = new TextBox();
            label2 = new Label();
            cbChannel = new ComboBox();
            label1 = new Label();
            lblFormText = new Label();
            lblFormTitle = new Label();
            panelGuideCard = new Panel();
            panelGuideDetails = new Panel();
            lblGuideItem3 = new Label();
            lblGuideItem2 = new Label();
            lblGuideItem1 = new Label();
            btnToggleGuide = new Button();
            lblGuideText = new Label();
            lblGuideTitle = new Label();
            panelHeader.SuspendLayout();
            panelFormCard.SuspendLayout();
            panelGuideCard.SuspendLayout();
            panelGuideDetails.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(lblHeaderSubtitle);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1220, 136);
            panelHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(1032, 39);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(156, 42);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Выйти";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Location = new Point(34, 84);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(131, 15);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Пользователь: admin";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Location = new Point(32, 39);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(118, 15);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Создание событий";
            // 
            // panelFormCard
            // 
            panelFormCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelFormCard.Controls.Add(btnClearForm);
            panelFormCard.Controls.Add(lblStatus);
            panelFormCard.Controls.Add(btnSaveEvent);
            panelFormCard.Controls.Add(tbPayload);
            panelFormCard.Controls.Add(label6);
            panelFormCard.Controls.Add(tbDeviceType);
            panelFormCard.Controls.Add(label5);
            panelFormCard.Controls.Add(tbSessionId);
            panelFormCard.Controls.Add(label4);
            panelFormCard.Controls.Add(tbUserPseudoId);
            panelFormCard.Controls.Add(label3);
            panelFormCard.Controls.Add(tbEventType);
            panelFormCard.Controls.Add(label2);
            panelFormCard.Controls.Add(cbChannel);
            panelFormCard.Controls.Add(label1);
            panelFormCard.Controls.Add(lblFormText);
            panelFormCard.Controls.Add(lblFormTitle);
            panelFormCard.Location = new Point(32, 168);
            panelFormCard.Name = "panelFormCard";
            panelFormCard.Size = new Size(728, 560);
            panelFormCard.TabIndex = 1;
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(40, 498);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(160, 46);
            btnClearForm.TabIndex = 15;
            btnClearForm.Text = "Очистить";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(448, 496);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(240, 48);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "status";
            // 
            // btnSaveEvent
            // 
            btnSaveEvent.Location = new Point(216, 498);
            btnSaveEvent.Name = "btnSaveEvent";
            btnSaveEvent.Size = new Size(200, 46);
            btnSaveEvent.TabIndex = 14;
            btnSaveEvent.Text = "Сохранить";
            btnSaveEvent.UseVisualStyleBackColor = true;
            btnSaveEvent.Click += btnSaveEvent_Click;
            // 
            // tbPayload
            // 
            tbPayload.Location = new Point(40, 370);
            tbPayload.Multiline = true;
            tbPayload.Name = "tbPayload";
            tbPayload.PlaceholderText = "Необязательно";
            tbPayload.ScrollBars = ScrollBars.Vertical;
            tbPayload.Size = new Size(648, 96);
            tbPayload.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 346);
            label6.Name = "label6";
            label6.Size = new Size(142, 15);
            label6.TabIndex = 12;
            label6.Text = "Дополнительные данные";
            // 
            // tbDeviceType
            // 
            tbDeviceType.Location = new Point(40, 288);
            tbDeviceType.Name = "tbDeviceType";
            tbDeviceType.PlaceholderText = "Например: телефон";
            tbDeviceType.Size = new Size(308, 23);
            tbDeviceType.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 264);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 10;
            label5.Text = "Устройство";
            // 
            // tbSessionId
            // 
            tbSessionId.Location = new Point(380, 206);
            tbSessionId.Name = "tbSessionId";
            tbSessionId.PlaceholderText = "Необязательно";
            tbSessionId.Size = new Size(308, 23);
            tbSessionId.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(380, 182);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 8;
            label4.Text = "Сессия";
            // 
            // tbUserPseudoId
            // 
            tbUserPseudoId.Location = new Point(40, 206);
            tbUserPseudoId.Name = "tbUserPseudoId";
            tbUserPseudoId.PlaceholderText = "Например: user-001";
            tbUserPseudoId.Size = new Size(308, 23);
            tbUserPseudoId.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 182);
            label3.Name = "label3";
            label3.Size = new Size(109, 15);
            label3.TabIndex = 6;
            label3.Text = "Код пользователя";
            // 
            // tbEventType
            // 
            tbEventType.Location = new Point(380, 124);
            tbEventType.Name = "tbEventType";
            tbEventType.PlaceholderText = "Например: вход";
            tbEventType.Size = new Size(308, 23);
            tbEventType.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(380, 100);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 4;
            label2.Text = "Тип события";
            // 
            // cbChannel
            // 
            cbChannel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChannel.FormattingEnabled = true;
            cbChannel.Location = new Point(40, 124);
            cbChannel.Name = "cbChannel";
            cbChannel.Size = new Size(308, 23);
            cbChannel.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 100);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 2;
            label1.Text = "Канал";
            // 
            // lblFormText
            // 
            lblFormText.AutoSize = true;
            lblFormText.Location = new Point(40, 56);
            lblFormText.Name = "lblFormText";
            lblFormText.Size = new Size(249, 15);
            lblFormText.TabIndex = 1;
            lblFormText.Text = "Заполните форму и нажмите «Сохранить».";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Location = new Point(40, 28);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(96, 15);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Новое событие";
            // 
            // panelGuideCard
            // 
            panelGuideCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelGuideCard.Controls.Add(panelGuideDetails);
            panelGuideCard.Controls.Add(btnToggleGuide);
            panelGuideCard.Controls.Add(lblGuideText);
            panelGuideCard.Controls.Add(lblGuideTitle);
            panelGuideCard.Location = new Point(792, 168);
            panelGuideCard.Name = "panelGuideCard";
            panelGuideCard.Size = new Size(396, 560);
            panelGuideCard.TabIndex = 2;
            // 
            // panelGuideDetails
            // 
            panelGuideDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelGuideDetails.Controls.Add(lblGuideItem3);
            panelGuideDetails.Controls.Add(lblGuideItem2);
            panelGuideDetails.Controls.Add(lblGuideItem1);
            panelGuideDetails.Location = new Point(32, 152);
            panelGuideDetails.Name = "panelGuideDetails";
            panelGuideDetails.Size = new Size(332, 184);
            panelGuideDetails.TabIndex = 3;
            panelGuideDetails.Visible = false;
            // 
            // lblGuideItem3
            // 
            lblGuideItem3.AutoSize = true;
            lblGuideItem3.Location = new Point(0, 116);
            lblGuideItem3.MaximumSize = new Size(320, 0);
            lblGuideItem3.Name = "lblGuideItem3";
            lblGuideItem3.Size = new Size(287, 30);
            lblGuideItem3.TabIndex = 2;
            lblGuideItem3.Text = "Дополнительные данные можно оставить пустыми.";
            // 
            // lblGuideItem2
            // 
            lblGuideItem2.AutoSize = true;
            lblGuideItem2.Location = new Point(0, 58);
            lblGuideItem2.MaximumSize = new Size(320, 0);
            lblGuideItem2.Name = "lblGuideItem2";
            lblGuideItem2.Size = new Size(320, 30);
            lblGuideItem2.TabIndex = 1;
            lblGuideItem2.Text = "Код пользователя поможет связать несколько событий между собой.";
            // 
            // lblGuideItem1
            // 
            lblGuideItem1.AutoSize = true;
            lblGuideItem1.Location = new Point(0, 0);
            lblGuideItem1.MaximumSize = new Size(320, 0);
            lblGuideItem1.Name = "lblGuideItem1";
            lblGuideItem1.Size = new Size(319, 30);
            lblGuideItem1.TabIndex = 0;
            lblGuideItem1.Text = "Заполняйте только те поля, которые действительно нужны.";
            // 
            // btnToggleGuide
            // 
            btnToggleGuide.Location = new Point(32, 96);
            btnToggleGuide.Name = "btnToggleGuide";
            btnToggleGuide.Size = new Size(180, 38);
            btnToggleGuide.TabIndex = 2;
            btnToggleGuide.Text = "Показать подсказки";
            btnToggleGuide.UseVisualStyleBackColor = true;
            btnToggleGuide.Click += btnToggleGuide_Click;
            // 
            // lblGuideText
            // 
            lblGuideText.AutoSize = true;
            lblGuideText.Location = new Point(32, 56);
            lblGuideText.MaximumSize = new Size(320, 0);
            lblGuideText.Name = "lblGuideText";
            lblGuideText.Size = new Size(287, 15);
            lblGuideText.TabIndex = 1;
            lblGuideText.Text = "Короткая справка открывается по кнопке ниже.";
            // 
            // lblGuideTitle
            // 
            lblGuideTitle.AutoSize = true;
            lblGuideTitle.Location = new Point(32, 28);
            lblGuideTitle.Name = "lblGuideTitle";
            lblGuideTitle.Size = new Size(72, 15);
            lblGuideTitle.TabIndex = 0;
            lblGuideTitle.Text = "Подсказки";
            // 
            // MainAdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 760);
            Controls.Add(panelGuideCard);
            Controls.Add(panelFormCard);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1236, 799);
            Name = "MainAdminForm";
            Text = "Панель администратора";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFormCard.ResumeLayout(false);
            panelFormCard.PerformLayout();
            panelGuideCard.ResumeLayout(false);
            panelGuideCard.PerformLayout();
            panelGuideDetails.ResumeLayout(false);
            panelGuideDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Button btnLogout;
        private Label lblHeaderSubtitle;
        private Label lblHeaderTitle;
        private Panel panelFormCard;
        private Button btnClearForm;
        private Label lblStatus;
        private Button btnSaveEvent;
        private TextBox tbPayload;
        private Label label6;
        private TextBox tbDeviceType;
        private Label label5;
        private TextBox tbSessionId;
        private Label label4;
        private TextBox tbUserPseudoId;
        private Label label3;
        private TextBox tbEventType;
        private Label label2;
        private ComboBox cbChannel;
        private Label label1;
        private Label lblFormText;
        private Label lblFormTitle;
        private Panel panelGuideCard;
        private Panel panelGuideDetails;
        private Label lblGuideItem3;
        private Label lblGuideItem2;
        private Label lblGuideItem1;
        private Button btnToggleGuide;
        private Label lblGuideText;
        private Label lblGuideTitle;
    }
}
