using System.Drawing.Drawing2D;

namespace AlphaAnalyticsWinForms
{
    internal static class UiTheme
    {
        public static readonly Color Background = Color.FromArgb(245, 247, 250);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceTint = Color.FromArgb(255, 246, 246);
        public static readonly Color Sidebar = Color.FromArgb(28, 34, 56);
        public static readonly Color Primary = Color.FromArgb(239, 57, 61);
        public static readonly Color PrimaryDark = Color.FromArgb(200, 40, 44);
        public static readonly Color Heading = Color.FromArgb(24, 31, 50);
        public static readonly Color Muted = Color.FromArgb(104, 113, 130);
        public static readonly Color Line = Color.FromArgb(225, 229, 236);
        public static readonly Color Success = Color.FromArgb(27, 148, 94);
        public static readonly Color Danger = Color.FromArgb(210, 61, 81);

        private static readonly Font BodyFont = new("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font LabelFont = new("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font TitleFont = new("Bahnschrift", 22F, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font HeroFont = new("Bahnschrift", 30F, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font MetricFont = new("Bahnschrift", 24F, FontStyle.Bold, GraphicsUnit.Point);

        public static void ApplyFormSurface(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = Heading;
            form.Font = BodyFont;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void StyleAccentPanel(Panel panel)
        {
            panel.BackColor = Sidebar;
        }

        public static void StyleCard(Panel panel, bool tinted = false)
        {
            panel.BackColor = tinted ? SurfaceTint : Surface;
            panel.Paint -= PaintCardBorder;
            panel.Paint += PaintCardBorder;
        }

        public static void StyleHeadline(Label label, float size = 22F)
        {
            label.ForeColor = Heading;
            label.Font = size >= 28F ? HeroFont : new Font(TitleFont.FontFamily, size, FontStyle.Bold, GraphicsUnit.Point);
        }

        public static void StyleInverseHeadline(Label label, float size = 22F)
        {
            StyleHeadline(label, size);
            label.ForeColor = Color.White;
        }

        public static void StyleSubtle(Label label, bool inverse = false)
        {
            label.ForeColor = inverse ? Color.FromArgb(220, 228, 243) : Muted;
            label.Font = BodyFont;
        }

        public static void StyleInputLabel(Label label)
        {
            label.ForeColor = Muted;
            label.Font = LabelFont;
        }

        public static void StyleStatusLabel(Label label)
        {
            label.ForeColor = Danger;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StyleMetricValue(Label label)
        {
            label.ForeColor = Heading;
            label.Font = MetricFont;
        }

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Surface;
            textBox.ForeColor = Heading;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StyleCheckBox(CheckBox checkBox)
        {
            checkBox.ForeColor = Muted;
            checkBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            checkBox.Cursor = Cursors.Hand;
            checkBox.UseVisualStyleBackColor = false;
            checkBox.BackColor = Color.Transparent;
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = Surface;
            comboBox.ForeColor = Heading;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StyleDatePicker(DateTimePicker picker)
        {
            picker.CalendarForeColor = Heading;
            picker.CalendarMonthBackground = Surface;
            picker.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryDark;
            button.FlatAppearance.MouseDownBackColor = PrimaryDark;
            button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Surface;
            button.ForeColor = Heading;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Line;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 251, 253);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 243, 247);
            button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            button.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Line;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Heading;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            grid.ColumnHeadersHeight = 38;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Heading;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 236, 236);
            grid.DefaultCellStyle.SelectionForeColor = Heading;
            grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.DefaultCellStyle.Font = BodyFont;
            grid.RowTemplate.Height = 36;
        }

        private static void PaintCardBorder(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel)
            {
                return;
            }

            var rect = panel.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Line);
            e.Graphics.DrawRectangle(pen, rect);
        }
    }
}
