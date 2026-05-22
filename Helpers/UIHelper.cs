using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Helpers
{
    public static class UIHelper
    {
        // ── Labels ───────────────────────────────────────────────────────

        public static Label MakeLabel(string text, Font font = null, Color? color = null)
        {
            return new Label
            {
                Text      = text,
                Font      = font ?? Palette.FontBase,
                ForeColor = color ?? Palette.TextPrimary,
                AutoSize  = true,
                BackColor = Color.Transparent
            };
        }

        public static Label MakeFieldLabel(string text)
        {
            return new Label
            {
                Text      = text,
                Font      = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                AutoSize  = true,
                BackColor = Color.Transparent
            };
        }

        // ── TextBox / ComboBox ────────────────────────────────────────────

        public static TextBox MakeTextBox(string placeholder = "", bool readOnly = false)
        {
            var tb = new TextBox
            {
                Font      = Palette.FontBase,
                ForeColor = readOnly ? Palette.TextMuted : Palette.TextPrimary,
                BackColor = readOnly ? Palette.Background : Palette.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly  = readOnly,
                Height    = 26,
                Tag       = placeholder
            };
            if (!string.IsNullOrEmpty(placeholder) && !readOnly)
                SetPlaceholder(tb, placeholder);
            return tb;
        }

        public static ComboBox MakeComboBox(string[] items)
        {
            var cb = new ComboBox
            {
                Font        = Palette.FontBase,
                ForeColor   = Palette.TextPrimary,
                BackColor   = Palette.Surface,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle   = FlatStyle.System,
                Height      = 26
            };
            cb.Items.AddRange(items);
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            return cb;
        }

        public static DateTimePicker MakeDatePicker()
        {
            return new DateTimePicker
            {
                Font      = Palette.FontBase,
                Format    = DateTimePickerFormat.Short,
                Height    = 26
            };
        }

        public static TextBox MakeTextArea(int lines = 3)
        {
            return new TextBox
            {
                Font        = Palette.FontBase,
                ForeColor   = Palette.TextPrimary,
                BackColor   = Palette.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Height      = lines * 20,
            };
        }

        // ── Buttons ───────────────────────────────────────────────────────

        public static Button MakeButton(string text, Color backColor, Color foreColor, Font font = null)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = font ?? Palette.FontBase,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Height    = 32,
                Cursor    = Cursors.Hand,
                AutoSize  = false,
                UseVisualStyleBackColor = false,
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.BorderColor = backColor;
            return btn;
        }

        public static Button MakePrimaryBtn(string text, int width = 160)
        {
            var b = MakeButton(text, Palette.Maroon, Color.White);
            b.Width = width;
            return b;
        }

        public static Button MakeGoldBtn(string text, int width = 160)
        {
            var b = MakeButton(text, Palette.Gold, Palette.MaroonDark);
            b.Width = width;
            return b;
        }

        public static Button MakeOutlineBtn(string text, int width = 120)
        {
            var b = MakeButton(text, Palette.Background, Palette.TextPrimary);
            b.Width = width;
            b.FlatAppearance.BorderSize  = 1;
            b.FlatAppearance.BorderColor = Palette.Border;
            return b;
        }

        public static Button MakeSuccessBtn(string text, int width = 160)
        {
            var b = MakeButton(text, Palette.Success, Color.White);
            b.Width = width;
            return b;
        }

        // ── Card Panel ────────────────────────────────────────────────────

        /// <summary>White rounded-looking panel that acts as a card.</summary>
        public static Panel MakeCard(int width, int height)
        {
            var p = new Panel
            {
                BackColor = Palette.Surface,
                Width     = width,
                Height    = height,
                Padding   = new Padding(16)
            };
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        // ── Card Title ────────────────────────────────────────────────────

        public static Label MakeCardTitle(string text)
        {
            return new Label
            {
                Text      = "  " + text,
                Font      = Palette.FontBold,
                ForeColor = Palette.TextPrimary,
                BackColor = Palette.Background,
                Height    = 30,
                Dock      = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(4, 0, 0, 0)
            };
        }

        // ── Badge Label ───────────────────────────────────────────────────

        public static Label MakeBadge(string text, BadgeType type)
        {
            Color bg, fg;
            switch (type)
            {
                case BadgeType.Success: bg = Palette.BadgeSuccessBg; fg = Palette.Success; break;
                case BadgeType.Danger:  bg = Palette.BadgeDangerBg;  fg = Palette.Danger;  break;
                case BadgeType.Info:    bg = Palette.BadgeInfoBg;    fg = Palette.Info;    break;
                default:                bg = Palette.BadgePendingBg; fg = Palette.Warning; break;
            }
            return new Label
            {
                Text      = text,
                Font      = Palette.FontTinyBold,
                BackColor = bg,
                ForeColor = fg,
                AutoSize  = true,
                Padding   = new Padding(6, 3, 6, 3),
                BorderStyle = BorderStyle.None
            };
        }

        // ── Step Indicator ────────────────────────────────────────────────

        /// <summary>Returns a Panel that draws the 5-step progress bar.</summary>
        public static Panel MakeStepBar(int activeStep)
        {
            string[] labels = { "Application", "Testing", "Requirements", "Payment", "Uniform & ID" };
            var panel = new Panel { Height = 60, BackColor = Palette.Background };

            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int total = labels.Length;
                float colW = panel.Width / (float)total;

                for (int i = 0; i < total; i++)
                {
                    float cx = colW * i + colW / 2f;
                    float cy = 18;

                    // connector line
                    if (i < total - 1)
                    {
                        Color lineColor = (i < activeStep - 1) ? Palette.Maroon : Palette.Border;
                        using (var pen = new Pen(lineColor, 2))
                            g.DrawLine(pen, cx + 13, cy, cx + colW - 13, cy);
                    }

                    // circle
                    bool done   = (i + 1) < activeStep;
                    bool active = (i + 1) == activeStep;
                    Color circleBg  = done ? Palette.Maroon : (active ? Palette.Surface : Palette.Background);
                    Color circleFg  = done ? Color.White    : (active ? Palette.Maroon  : Palette.TextMuted);
                    Color circleBdr = (done || active) ? Palette.Maroon : Palette.Border;

                    using (var brush = new SolidBrush(circleBg))
                        g.FillEllipse(brush, cx - 13, cy - 13, 26, 26);
                    using (var pen = new Pen(circleBdr, 2))
                        g.DrawEllipse(pen, cx - 13, cy - 13, 26, 26);

                    string num = done ? "✓" : (i + 1).ToString();
                    using (var f = new Font("Segoe UI", 8f, done ? FontStyle.Regular : FontStyle.Bold))
                    using (var b = new SolidBrush(circleFg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(num, f, b, new RectangleF(cx - 13, cy - 13, 26, 26), sf);
                    }

                    // label
                    Color lblColor = (done || active) ? Palette.Maroon : Palette.TextMuted;
                    FontStyle lblStyle = active ? FontStyle.Bold : FontStyle.Regular;
                    using (var f = new Font("Segoe UI", 7.5f, lblStyle))
                    using (var b = new SolidBrush(lblColor))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(labels[i], f, b, new RectangleF(cx - 40, cy + 16, 80, 22), sf);
                    }
                }
            };

            return panel;
        }

        // ── Alert Banner ──────────────────────────────────────────────────

        public static Panel MakeAlert(string message, AlertType type)
        {
            Color bg, border, fg;
            string icon;
            switch (type)
            {
                case AlertType.Success: bg = ColorTranslator.FromHtml("#F0FFF4"); border = ColorTranslator.FromHtml("#BBF7D0"); fg = Palette.Success; icon = "✔"; break;
                case AlertType.Warning: bg = ColorTranslator.FromHtml("#FFFBEB"); border = ColorTranslator.FromHtml("#FDE68A"); fg = Palette.Warning; icon = "⚠"; break;
                case AlertType.Error:   bg = ColorTranslator.FromHtml("#FEF2F2"); border = ColorTranslator.FromHtml("#FECACA"); fg = Palette.Danger;  icon = "✕"; break;
                default:                bg = ColorTranslator.FromHtml("#EFF6FF"); border = ColorTranslator.FromHtml("#BFDBFE"); fg = Palette.Info;    icon = "ℹ"; break;
            }

            var p = new Panel { BackColor = bg, Height = 40, Padding = new Padding(12, 0, 12, 0) };
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };

            var lbl = new Label
            {
                Text      = icon + "  " + message,
                Font      = Palette.FontBase,
                ForeColor = fg,
                BackColor = Color.Transparent,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            p.Controls.Add(lbl);
            return p;
        }

        // ── Horizontal separator ──────────────────────────────────────────

        public static Panel MakeSeparator()
        {
            var p = new Panel { Height = 1, BackColor = Palette.Border, Dock = DockStyle.Top };
            return p;
        }

        // ── Placeholder helper ────────────────────────────────────────────

        public static void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.ForeColor = Palette.TextMuted;
            tb.Text = placeholder;
            tb.GotFocus  += (s, e) => { if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = Palette.TextPrimary; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Palette.TextMuted; } };
        }

        public static string GetText(TextBox tb)
        {
            string ph = tb.Tag as string;
            return (tb.Text == ph || string.IsNullOrWhiteSpace(tb.Text)) ? "" : tb.Text.Trim();
        }

        // ══════════════════════════════════════════════════════════════════
        //  Style* methods — apply theming to existing Designer controls
        // ══════════════════════════════════════════════════════════════════

        /// <summary>Apply standard text-box styling to an existing TextBox.</summary>
        public static void StyleTextBox(TextBox tb, string placeholder = "")
        {
            tb.Font        = Palette.FontBase;
            tb.ForeColor   = tb.ReadOnly ? Palette.TextMuted : Palette.TextPrimary;
            tb.BackColor   = tb.ReadOnly ? Palette.Background : Palette.Surface;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Height      = 26;
            tb.Tag         = placeholder;
            if (!string.IsNullOrEmpty(placeholder) && !tb.ReadOnly)
                SetPlaceholder(tb, placeholder);
        }

        /// <summary>Apply standard combo-box styling and populate items.</summary>
        public static void StyleComboBox(ComboBox cb, string[] items)
        {
            cb.Font          = Palette.FontBase;
            cb.ForeColor     = Palette.TextPrimary;
            cb.BackColor     = Palette.Surface;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.FlatStyle     = FlatStyle.System;
            cb.Height        = 26;
            cb.Items.Clear();
            cb.Items.AddRange(items);
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        /// <summary>Apply standard date-picker styling.</summary>
        public static void StyleDatePicker(DateTimePicker dtp)
        {
            dtp.Font   = Palette.FontBase;
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Height = 26;
        }

        /// <summary>Apply multiline text-area styling to an existing TextBox.</summary>
        public static void StyleTextArea(TextBox tb, string placeholder = "")
        {
            tb.Font        = Palette.FontBase;
            tb.ForeColor   = Palette.TextPrimary;
            tb.BackColor   = Palette.Surface;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Multiline   = true;
            tb.ScrollBars  = ScrollBars.Vertical;
            if (!string.IsNullOrEmpty(placeholder))
            {
                tb.Tag = placeholder;
                SetPlaceholder(tb, placeholder);
            }
        }

        /// <summary>Apply primary (maroon) button styling.</summary>
        public static void StylePrimaryBtn(Button btn)
        {
            btn.Font      = Palette.FontBase;
            btn.BackColor = Palette.Maroon;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.BorderColor = Palette.Maroon;
        }

        /// <summary>Apply outline button styling.</summary>
        public static void StyleOutlineBtn(Button btn)
        {
            btn.Font      = Palette.FontBase;
            btn.BackColor = Palette.Background;
            btn.ForeColor = Palette.TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderSize  = 1;
            btn.FlatAppearance.BorderColor = Palette.Border;
        }

        /// <summary>Apply gold accent button styling.</summary>
        public static void StyleGoldBtn(Button btn, string text = null, int width = 160)
        {
            btn.Font      = Palette.FontBase;
            btn.BackColor = Palette.Gold;
            btn.ForeColor = Palette.MaroonDark;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.BorderColor = Palette.Gold;
            if (text != null) btn.Text = text;
            btn.Width = width;
        }

        /// <summary>Apply success (green) button styling.</summary>
        public static void StyleSuccessBtn(Button btn)
        {
            btn.Font      = Palette.FontBase;
            btn.BackColor = Palette.Success;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.BorderColor = Palette.Success;
        }

        // ══════════════════════════════════════════════════════════════════
        //  Drawing utilities
        // ══════════════════════════════════════════════════════════════════

        /// <summary>Returns a rounded-rectangle GraphicsPath. Caller must dispose.</summary>
        public static GraphicsPath GetRoundPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public enum BadgeType  { Pending, Success, Danger, Info }
    public enum AlertType  { Info, Success, Warning, Error }
}
