using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public class PortalFormBase : Form
    {
        protected Panel Header;
        protected Label TitleLabel;
        protected Label SubtitleLabel;
        protected Panel Content;

        protected void BuildBase(string title, string subtitle)
        {
            Text = title;
            Size = new Size(1180, 760);
            MinimumSize = new Size(980, 640);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Palette.Background;
            Font = Palette.FontBase;

            Header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Palette.Maroon,
                Padding = new Padding(28, 12, 28, 10)
            };
            Controls.Add(Header);

            TitleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Left = 28,
                Top = 14
            };
            Header.Controls.Add(TitleLabel);

            SubtitleLabel = new Label
            {
                Text = subtitle,
                Font = Palette.FontSmall,
                ForeColor = Color.FromArgb(210, 255, 255, 255),
                BackColor = Color.Transparent,
                AutoSize = true,
                Left = 30,
                Top = 44
            };
            Header.Controls.Add(SubtitleLabel);

            Content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Palette.Background,
                Padding = new Padding(28)
            };
            Controls.Add(Content);
            Content.BringToFront();
        }

        protected Panel MakeCard(string title)
        {
            var card = new Panel
            {
                BackColor = Palette.Surface,
                Padding = new Padding(18)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 40,
                Font = Palette.FontBold,
                ForeColor = Palette.TextPrimary,
                BackColor = Palette.Background,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            card.Controls.Add(lbl);
            return card;
        }

        protected Label FieldLabel(Control parent, string text, int x, int y)
        {
            var label = UIHelper.MakeFieldLabel(text);
            label.SetBounds(x, y, 260, 18);
            parent.Controls.Add(label);
            return label;
        }

        protected TextBox TextBox(Control parent, string placeholder, int x, int y, int w, bool readOnly = false)
        {
            var tb = UIHelper.MakeTextBox(placeholder, readOnly);
            tb.SetBounds(x, y, w, 28);
            parent.Controls.Add(tb);
            return tb;
        }

        protected ComboBox Combo(Control parent, string[] items, int x, int y, int w)
        {
            var cb = UIHelper.MakeComboBox(items);
            cb.SetBounds(x, y, w, 28);
            parent.Controls.Add(cb);
            return cb;
        }
    }
}
