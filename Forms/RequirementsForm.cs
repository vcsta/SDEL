using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public partial class RequirementsForm : Form
    {
        private readonly MainForm _main;

        private const int CARD_RAD = 10;
        private const int HDR_H = 48;
        private const int PAD = 20;
        private const int INPUT_H = 36;

        // Checklist item state — keyed by item label
        private readonly Dictionary<string, bool> _checked = new Dictionary<string, bool>();

        // ── Left column items ────────────────────────────────────────────────
        private static readonly (string Label, string Sub, string Badge, bool Required)[] LeftItems =
        {
            ("A. Report Card or SF9",        "Original copy required",          "Required",      true),
            ("B. PSA / Birth Certificate",   "Original copy",                   "Required",      true),
            ("C. Certificate of Good Moral", "Character",                       "Required",      true),
            ("D. Certificate of Completion", "For Grade 10 completers only",    "If applicable", false),
            ("E. Photocopy of Diploma",      "For Grade 6 only",                "If applicable", false),
        };

        // ── Right column items ───────────────────────────────────────────────
        private static readonly (string Label, string Sub, string Badge, bool Required)[] RightItems =
        {
            ("F. Certification of Honors",  "If applicable",                   "Optional",      false),
            ("G. ESC Certificate",          "Computer Generated, if ESC Grantee","If applicable",false),
            ("H. SHS Voucher Certificate",  "If applicable",                   "If applicable", false),
            ("I. Long Brown Envelope",      "1 piece",                         "Required",      true),
            ("J. 2×2 ID Photos (×2)",       "White background",                "Required",      true),
        };

        // ── Badge colours ────────────────────────────────────────────────────
        private static readonly Color C_REQ_BG = Color.FromArgb(254, 226, 226);
        private static readonly Color C_REQ_FG = Color.FromArgb(185, 28, 28);
        private static readonly Color C_OPT_BG = Color.FromArgb(219, 234, 254);
        private static readonly Color C_OPT_FG = Color.FromArgb(30, 64, 175);
        private static readonly Color C_IFA_BG = Color.FromArgb(254, 243, 199);
        private static readonly Color C_IFA_FG = Color.FromArgb(146, 64, 14);

        public RequirementsForm(MainForm main)
        {
            _main = main;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1024, 600);
            ApplyTheme();
        }

        // ════════════════════════════════════════════════════════════════════
        //  SETUP
        // ════════════════════════════════════════════════════════════════════
        private void ApplyTheme()
        {
            BackColor = Palette.Background;
            _scroll.BackColor = Palette.Background;
            _flow.BackColor = Color.Transparent;

            BuildStepBar();
            BuildAlert();
            BuildCards();
            BuildRegistrarSection();
            BuildFooter();

            VisibleChanged += (s, e) => { if (Visible) DoLayout(); };

            Resize += (s, e) =>
            {
                stepBar.Width = ClientSize.Width;
                stepBar.Invalidate();
            };

            _scroll.Resize += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        // ── Step bar ─────────────────────────────────────────────────────────
        private void BuildStepBar()
        {
            stepBar.BackColor = Palette.Surface;
            stepBar.Height = 100;

            // Hide static Designer placeholder labels — GDI paint handles rendering
            foreach (Control c in stepBar.Controls)
                c.Visible = false;

            stepBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                string[] labels = { "Application", "Testing", "Requirements", "Payment", "Uniform & ID" };
                int n = labels.Length;
                float colW = stepBar.Width / (float)n;
                float cy = 44f;
                float r = 20f;

                for (int i = 0; i < n; i++)
                {
                    float cx = colW * i + colW / 2f;
                    bool isDone = i < 2;   // steps 1 & 2 done
                    bool isAct = i == 2;  // step 3 active

                    if (i > 0)
                    {
                        float prevCx = colW * (i - 1) + colW / 2f;
                        Color lineC = isDone ? Palette.Maroon : Palette.Border;
                        using (var pen = new Pen(lineC, isDone ? 2.5f : 1.5f))
                            g.DrawLine(pen, prevCx + r + 4, cy, cx - r - 4, cy);
                    }

                    Color bg = (isDone || isAct) ? Palette.Maroon : Color.White;
                    Color fg = (isDone || isAct) ? Color.White : Palette.TextMuted;
                    Color brd = (isDone || isAct) ? Palette.Maroon : Palette.Border;

                    using (var b = new SolidBrush(bg))
                        g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
                    using (var p = new Pen(brd, isAct ? 2.5f : 1.5f))
                        g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);

                    string num = isDone ? "✓" : (i + 1).ToString();
                    using (var f = new Font("Segoe UI", 10f, isAct ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(num, f, b, new RectangleF(cx - r, cy - r, r * 2, r * 2), sf);
                    }

                    Color lblC = isAct ? Palette.Maroon
                               : isDone ? Palette.TextPrimary
                                        : Palette.TextMuted;
                    using (var f = new Font("Segoe UI", 9f, (isAct || isDone) ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(lblC))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(labels[i], f, b, new RectangleF(cx - 70, cy + r + 6, 140, 22), sf);
                    }
                }

                using (var p = new Pen(Palette.Border, 1))
                    g.DrawLine(p, 0, stepBar.Height - 1, stepBar.Width, stepBar.Height - 1);
            };
        }

        // ── Alert banner ─────────────────────────────────────────────────────
        private void BuildAlert()
        {
            alert.BackColor = Color.Transparent;
            // Hide the static Designer label — we owner-draw the alert instead
            lblAlertText.Visible = false;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Exam result: PASSED. Please submit the required documents at the Registrar's Office to proceed with enrollment.",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(21, 105, 51),
                BackColor = Color.FromArgb(220, 252, 231),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            // Bold "PASSED" — we paint it manually via owner-draw
            lbl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Background
                using (var b = new SolidBrush(Color.FromArgb(220, 252, 231)))
                    e.Graphics.FillRectangle(b, lbl.ClientRectangle);

                // Draw border
                using (var p = new Pen(Color.FromArgb(134, 239, 172), 1))
                    e.Graphics.DrawRectangle(p, 0, 0, lbl.Width - 1, lbl.Height - 1);

                string prefix = "Exam result: ";
                string bold = "PASSED";
                string suffix = ". Please submit the required documents at the Registrar's Office to proceed with enrollment.";

                using (var fNorm = new Font("Segoe UI", 10f))
                using (var fBold = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (var br = new SolidBrush(Color.FromArgb(21, 105, 51)))
                {
                    float x = 16f;
                    float y = (lbl.Height - e.Graphics.MeasureString("A", fNorm).Height) / 2f;

                    e.Graphics.DrawString(prefix, fNorm, br, x, y);
                    x += e.Graphics.MeasureString(prefix, fNorm).Width - 4;

                    e.Graphics.DrawString(bold, fBold, br, x, y);
                    x += e.Graphics.MeasureString(bold, fBold).Width - 4;

                    e.Graphics.DrawString(suffix, fNorm, br, x, y);
                }
            };

            alert.Controls.Add(lbl);
        }

        // ── Two-column cards ─────────────────────────────────────────────────
        private void BuildCards()
        {
            // Hide static Designer title labels — GDI paint draws them
            lblCardLeftTitle.Visible = false;
            lblCardLeftSub.Visible = false;
            lblCardRightTitle.Visible = false;
            lblCardRightSub.Visible = false;

            // Left card
            SetupCard(cardLeft, "Requirements Checklist",
                "Tap to mark as submitted. Old students: Letter A only.");
            PopulateChecklist(_checklistLeft, LeftItems);

            // Right card
            SetupCard(cardRight, "Additional Documents", "Tap to mark as submitted.");
            PopulateChecklist(_checklistRight, RightItems);
        }

        private void SetupCard(Panel card, string title, string subtitle)
        {
            card.BackColor = Palette.Surface;
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width, card.Height), CARD_RAD))
                    card.Region = new Region(path);
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), CARD_RAD))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                    g.DrawLine(pen, 0, HDR_H, card.Width, HDR_H);
                }
                using (var br = new SolidBrush(Palette.Maroon))
                    g.FillRectangle(br, 0, 12, 4, 24);

                // Title
                using (var f = new Font("Segoe UI", 11f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.TextPrimary))
                    g.DrawString(title, f, b, new PointF(20, 12));

                // Subtitle
                using (var f = new Font("Segoe UI", 9f))
                using (var b = new SolidBrush(Palette.TextMuted))
                    g.DrawString(subtitle, f, b, new PointF(20, 30));
            };
        }

        private void PopulateChecklist(FlowLayoutPanel flow,
            (string Label, string Sub, string Badge, bool Required)[] items)
        {
            flow.Controls.Clear();
            foreach (var item in items)
            {
                var row = BuildCheckRow(item.Label, item.Sub, item.Badge);
                flow.Controls.Add(row);
                if (!_checked.ContainsKey(item.Label))
                    _checked[item.Label] = false;
            }
        }

        private Panel BuildCheckRow(string label, string sub, string badge)
        {
            var row = new Panel
            {
                BackColor = Color.White,
                Height = 64,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };

            bool isChecked = _checked.ContainsKey(label) && _checked[label];

            row.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool chk = _checked.ContainsKey(label) && _checked[label];

                // Row background
                Color rowBg = chk ? Color.FromArgb(240, 253, 244) : Color.White;
                using (var b = new SolidBrush(rowBg))
                    g.FillRectangle(b, row.ClientRectangle);

                // Border
                Color brdC = chk ? Color.FromArgb(134, 239, 172) : Palette.Border;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 8))
                using (var pen = new Pen(brdC, 1))
                    g.DrawPath(pen, path);

                // Checkbox
                int cbX = 12, cbY = (row.Height - 24) / 2;
                var cbRect = new Rectangle(cbX, cbY, 24, 24);
                using (var path = UIHelper.GetRoundPath(cbRect, 6))
                {
                    Color cbBg = chk ? Color.FromArgb(21, 105, 51) : Color.White;
                    using (var b = new SolidBrush(cbBg)) g.FillPath(b, path);
                    using (var p = new Pen(chk ? Color.FromArgb(21, 105, 51) : Palette.Border, 1.5f))
                        g.DrawPath(p, path);
                }
                if (chk)
                {
                    using (var p = new Pen(Color.White, 2.5f) { LineJoin = LineJoin.Round })
                    {
                        g.DrawLine(p, cbX + 5, cbY + 12, cbX + 10, cbY + 17);
                        g.DrawLine(p, cbX + 10, cbY + 17, cbX + 19, cbY + 7);
                    }
                }

                // Label
                using (var f = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.TextPrimary))
                    g.DrawString(label, f, b, new PointF(46, 10));

                // Sub
                using (var f = new Font("Segoe UI", 8.5f))
                using (var b = new SolidBrush(Palette.TextMuted))
                    g.DrawString(sub, f, b, new PointF(46, 32));

                // Badge
                Color bgB;
                Color fgB;

                if (badge == "Required")
                {
                    bgB = C_REQ_BG;
                    fgB = C_REQ_FG;
                }
                else if (badge == "Optional")
                {
                    bgB = C_OPT_BG;
                    fgB = C_OPT_FG;
                }
                else
                {
                    bgB = C_IFA_BG;
                    fgB = C_IFA_FG;
                }
                using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
                {
                    SizeF ts = g.MeasureString(badge, f);
                    float bw = ts.Width + 16;
                    float bh = 22f;
                    float bx = row.Width - bw - 12;
                    float by2 = (row.Height - bh) / 2f;
                    using (var path = UIHelper.GetRoundPath(
                        new Rectangle((int)bx, (int)by2, (int)bw, (int)bh), 11))
                    using (var b = new SolidBrush(bgB))
                        g.FillPath(b, path);
                    using (var b = new SolidBrush(fgB))
                    {
                        var sf = new StringFormat
                        { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(badge, f, b, new RectangleF(bx, by2, bw, bh), sf);
                    }
                }
            };

            row.Click += (s, e) =>
            {
                _checked[label] = !(_checked.ContainsKey(label) && _checked[label]);
                row.Invalidate();
            };

            return row;
        }

        // ── Registrar verification section (inside cardRight) ─────────────────
        private void BuildRegistrarSection()
        {
            // Style the separator
            sepLine.BackColor = Palette.Border;

            // Label styling
            lblRegTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblRegTitle.ForeColor = Palette.Maroon;
            lblRegTitle.BackColor = Color.Transparent;

            lblRegName.Font = new Font("Segoe UI", 9f);
            lblRegName.ForeColor = Palette.TextMuted;
            lblRegName.BackColor = Color.Transparent;
            lblRegName.Text = "Registrar Name";

            lblDate.Font = new Font("Segoe UI", 9f);
            lblDate.ForeColor = Palette.TextMuted;
            lblDate.BackColor = Color.Transparent;
            lblDate.Text = "Date Received";

            UIHelper.StyleTextBox(_txtRegistrar, "Staff name");
            UIHelper.StyleDatePicker(_dtpReceived);
        }

        // ── Footer ────────────────────────────────────────────────────────────
        private void BuildFooter()
        {
            footer.BackColor = Palette.Surface;
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            UIHelper.StyleOutlineBtn(btnBack);
            btnBack.Font = new Font("Segoe UI", 10f);
            btnBack.Click += (s, e) => _main.ShowForm("Testing");

            UIHelper.StylePrimaryBtn(btnNext);
            btnNext.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnNext.Click += BtnNext_Click;
        }

        // ════════════════════════════════════════════════════════════════════
        //  LAYOUT
        // ════════════════════════════════════════════════════════════════════
        private void DoLayout()
        {
            int avail = _flow.Width;
            if (avail <= 10) return;

            // Alert
            alert.Height = 52;

            // Two-column cards with 20 px gap
            int gap = 20;
            int half = (avail - gap) / 2;

            colContainer.Height = 0; // recalculated below

            // Position left card
            cardLeft.SetBounds(0, 0, half, 0);
            LayoutCard(cardLeft, _checklistLeft, LeftItems.Length);

            // Position right card — includes registrar section
            cardRight.SetBounds(half + gap, 0, half, 0);
            LayoutCardRight(cardRight, _checklistRight, RightItems.Length);

            // colContainer height = tallest card
            colContainer.Height = Math.Max(cardLeft.Height, cardRight.Height);

            // Footer
            footer.Height = 68;
            btnBack.SetBounds(16, 13, 130, 42);
            _btnProceedRight();

            _flow.PerformLayout();
        }

        private void LayoutCard(Panel card, FlowLayoutPanel flow, int itemCount)
        {
            int itemH = 68; // row height + margin
            int flowH = itemCount * itemH + 4;
            flow.SetBounds(PAD, HDR_H + 16, card.Width - PAD * 2, flowH);
            foreach (Control c in flow.Controls) c.Width = flow.Width;
            card.Height = HDR_H + 16 + flowH + PAD;
        }

        private void LayoutCardRight(Panel card, FlowLayoutPanel flow, int itemCount)
        {
            int itemH = 68;
            int flowH = itemCount * itemH + 4;
            flow.SetBounds(PAD, HDR_H + 16, card.Width - PAD * 2, flowH);
            foreach (Control c in flow.Controls) c.Width = flow.Width;

            int sepY = HDR_H + 16 + flowH + 12;
            sepLine.SetBounds(0, sepY, card.Width, 1);
            lblRegTitle.SetBounds(PAD, sepY + 10, card.Width - PAD * 2, 22);
            lblRegName.SetBounds(PAD, sepY + 36, (card.Width - PAD * 2) / 2 - 8, 18);
            _txtRegistrar.SetBounds(PAD, sepY + 56, (card.Width - PAD * 2) / 2 - 8, INPUT_H);
            int dateX = PAD + (card.Width - PAD * 2) / 2 + 8;
            lblDate.SetBounds(dateX, sepY + 36, (card.Width - PAD * 2) / 2 - 8, 18);
            _dtpReceived.SetBounds(dateX, sepY + 56, (card.Width - PAD * 2) / 2 - 8, INPUT_H);

            card.Height = sepY + 56 + INPUT_H + PAD;
        }

        private void _btnProceedRight()
        {
            btnNext.Size = new Size(380, 42);
            btnNext.Left = footer.Width - btnNext.Width - 16;
            btnNext.Top = 13;
        }

        // ════════════════════════════════════════════════════════════════════
        //  EVENTS
        // ════════════════════════════════════════════════════════════════════
        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtRegistrar.Text))
            {
                MessageBox.Show("Please enter the registrar's name before proceeding.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_main.CurrentEnrollmentId.HasValue)
                {
                    EnrollmentDAL.UpdateEnrollmentStep(
                        _main.CurrentEnrollmentId.Value, 4, "For Payment");
                }
                _main.ShowForm("Payment");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _scroll_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}