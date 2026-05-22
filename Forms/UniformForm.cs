using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public partial class UniformForm : Form
    {
        private readonly MainForm _main;

        // Uniform sizing fields
        private Button _selUpper, _selLower, _selPE;
        private string _upperSize = "M", _lowerSize = "L", _peSize = "M";

        // ID schedule field
        private int _selectedSchedId = 1;

        // Library checkboxes
        private CheckBox _cbBooks, _cbNotebooks, _cbLibCard;

        private static readonly string[] Sizes = { "XS", "S", "M", "L", "XL", "XXL" };

        private static readonly (string Day, string Month, string Time, string Sub, int Avail, bool Full)[] Schedules =
        {
            ("23", "Jun", "8:00 AM – 10:00 AM",   "Monday morning session",      15, false),
            ("24", "Jun", "10:00 AM – 12:00 PM",  "Tuesday mid-morning session", 22, false),
            ("25", "Jun", "1:00 PM – 3:00 PM",    "Wednesday afternoon session",  5, false),
            ("26", "Jun", "8:00 AM – 10:00 AM",   "Thursday morning session",     0, true),
        };

        public UniformForm(MainForm main)
        {
            _main = main;
            InitializeComponent();
            ApplyThemeAndBehaviors();
        }

        private void ApplyThemeAndBehaviors()
        {
            // Core background color
            this.BackColor = Palette.Background;
            _scroll.BackColor = Palette.Background;
            _flow.BackColor = Color.Transparent;

            // Draw custom StepBar
            stepBar.BackColor = Palette.Surface;
            stepBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                string[] steps = { "Application", "Testing", "Requirements", "Payment", "Uniform & ID" };
                float colW = stepBar.Width / (float)steps.Length;
                for (int i = 0; i < steps.Length; i++)
                {
                    float cx = colW * i + colW / 2f;
                    float cy = stepBar.Height / 2f - 10;
                    bool active = i == 4;
                    bool completed = i < 4;
                    float r = 14f;

                    // Connector line
                    if (i < steps.Length - 1)
                    {
                        using (var p = new Pen(Palette.Border, 1.5f))
                            g.DrawLine(p, cx + r + 3, cy, cx + colW - r - 3, cy);
                    }

                    // Circle fill + border
                    Color bg = active ? Palette.Maroon : (completed ? Palette.Success : Color.White);
                    Color fg = (active || completed) ? Color.White : Palette.TextMuted;
                    Color brd = active ? Palette.Maroon : (completed ? Palette.Success : Palette.Border);
                    using (var b = new SolidBrush(bg)) g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
                    using (var p = new Pen(brd, active ? 2f : 1.5f)) g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);

                    // Number or Checkmark
                    using (var f = new Font("Segoe UI", 8.5f, (active || completed) ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(completed ? "✓" : (i + 1).ToString(), f, b, new RectangleF(cx - r, cy - r, r * 2, r * 2), sf);
                    }

                    // Step label
                    using (var f = new Font("Segoe UI", 7.5f, active ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(active ? Palette.Maroon : Palette.TextMuted))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(steps[i], f, b, new RectangleF(cx - 55, cy + r + 5, 110, 18), sf);
                    }
                }

                // Bottom border
                using (var p = new Pen(Palette.Border, 1))
                    g.DrawLine(p, 0, stepBar.Height - 1, stepBar.Width, stepBar.Height - 1);
            };

            // Success alert styling
            alert.BackColor = Color.Transparent;
            alert.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, alert.Width - 1, alert.Height - 1), 6))
                using (var br = new SolidBrush(Palette.BadgeSuccessBg))
                using (var pen = new Pen(Palette.Success, 1))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }
            };
            
            var lblAlert = new Label
            {
                Text = "Payment confirmed! Please select your uniform sizes and choose a schedule for ID picture taking.",
                Font = Palette.FontBold,
                ForeColor = Palette.Success,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0)
            };
            alert.Controls.Add(lblAlert);

            // Left Card Styling
            SetupCard(leftCard, "👔  Uniform Fitting");

            AddSizeGroup(leftCard, "School Uniform — Upper (Polo/Blouse)", 44, ref _selUpper, "M", gridUpper);
            AddSizeGroup(leftCard, "School Uniform — Lower (Pants/Skirt)", 114, ref _selLower, "L", gridLower);
            AddSizeGroup(leftCard, "P.E. Uniform", 184, ref _selPE, "M", gridPE);

            SetupFieldLabel(lblWaist, "Waist Size (inches)");
            SetupFieldLabel(lblHeight, "Height (cm)");

            UIHelper.StyleTextBox(_txtWaist, "e.g. 28");
            UIHelper.StyleTextBox(_txtHeight, "e.g. 150");

            SetupFieldLabel(lblTailorNotes, "Additional Notes for Tailor");
            UIHelper.StyleTextArea(_txtTailorNotes, "Enter note for tailor...");

            // Right Card 1 (ID Schedule) Styling
            SetupCard(cardSched, "📷  ID Picture Taking — Schedule");
            
            subLbl.Text = "Select your preferred schedule. Wait for confirmation.";
            subLbl.Font = Palette.FontTiny;
            subLbl.ForeColor = Palette.TextMuted;
            subLbl.BackColor = Color.Transparent;

            _schedPanel.BackColor = Color.Transparent;
            BuildScheduleSlots();

            // Right Card 2 (Library) Styling
            SetupCard(cardLib, "🪪  Library Card & Books");

            libSub.Text = "After uniform fitting and ID taking, proceed to Library to claim books and notebooks.";
            libSub.Font = Palette.FontTiny;
            libSub.ForeColor = Palette.TextMuted;
            libSub.BackColor = Color.Transparent;

            _cbBooks = AddChecklistItem(cardLib, "Books & Workbooks claimed", 72);
            _cbNotebooks = AddChecklistItem(cardLib, "Notebooks issued", 106);
            _cbLibCard = AddChecklistItem(cardLib, "Library Card signed & issued", 140);

            // Footer buttons styling
            footer.BackColor = Palette.Surface;
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            UIHelper.StyleOutlineBtn(btnBack);
            btnBack.Click += (s, e) => _main.ShowForm("Payment");

            UIHelper.StyleGoldBtn(btnFinalize, "✔  Finalize Enrollment — ENROLLED!", 300);
            btnFinalize.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnFinalize.Click += BtnFinalize_Click;

            // Events
            cols.Resize += Cols_Resize;
            rightCol.Resize += RightCol_Resize;
            this.VisibleChanged += (s, e) => { if (this.Visible) DoLayout(); };
            _scroll.Resize += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        private void SetupCard(Panel card, string title)
        {
            card.BackColor = Palette.Surface;
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width, card.Height), 8))
                {
                    card.Region = new Region(path);
                }
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                    g.DrawLine(pen, 0, 36, card.Width, 36);
                }
                using (var br = new SolidBrush(Palette.Maroon))
                    g.FillRectangle(br, 0, 8, 3, 20);
            };

            var ttl = new Label
            {
                Text = title,
                Font = Palette.FontBold,
                ForeColor = Palette.TextPrimary,
                Left = 12,
                Top = 0,
                Height = 36,
                Width = 300,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            card.Controls.Add(ttl);
        }

        private void SetupFieldLabel(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.Font = Palette.FontTinyBold;
            lbl.ForeColor = Palette.TextMuted;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true;
        }

        private void AddSizeGroup(Panel parent, string label, int top, ref Button selectedBtn, string defaultSize, Panel grid)
        {
            var lbl = UIHelper.MakeFieldLabel(label);
            lbl.Left = 12;
            lbl.Top = top;
            parent.Controls.Add(lbl);

            grid.Controls.Clear();
            grid.BackColor = Color.Transparent;

            int idx = 0;
            Button[] selHolder = { null };

            foreach (var size in Sizes)
            {
                bool isDefault = size == defaultSize;
                var btn = new Button
                {
                    Text = size,
                    Width = 48,
                    Height = 30,
                    Left = idx * 52,
                    Top = 0,
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = isDefault ? Palette.Maroon : Palette.Surface,
                    ForeColor = isDefault ? Color.White : Palette.TextPrimary,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = isDefault ? Palette.Maroon : Palette.Border;
                btn.FlatAppearance.BorderSize = 1;

                if (isDefault) { selHolder[0] = btn; }

                btn.Click += (s, e) =>
                {
                    foreach (Control c in grid.Controls)
                    {
                        if (c is Button b2)
                        {
                            b2.BackColor = Palette.Surface;
                            b2.ForeColor = Palette.TextPrimary;
                            b2.FlatAppearance.BorderColor = Palette.Border;
                        }
                    }
                    btn.BackColor = Palette.Maroon;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Palette.Maroon;
                    selHolder[0] = btn;
                };

                grid.Controls.Add(btn);
                idx++;
            }

            selectedBtn = selHolder[0];
        }

        private void BuildScheduleSlots()
        {
            _schedPanel.Controls.Clear();
            int sy = 0;
            for (int i = 0; i < Schedules.Length; i++)
            {
                var (day, month, time, sub, avail, full) = Schedules[i];
                int capturedI = i + 1;

                var slot = new Panel
                {
                    Top = sy,
                    Left = 0,
                    Height = 46,
                    Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                    BackColor = (capturedI == _selectedSchedId && !full) ? Color.FromArgb(10, 107, 26, 42) : Palette.Surface,
                    Cursor = full ? Cursors.No : Cursors.Hand
                };
                
                slot.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, slot.Width, slot.Height), 6))
                    {
                        slot.Region = new Region(path);
                    }
                    using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, slot.Width - 1, slot.Height - 1), 6))
                    using (var pen = new Pen((capturedI == _selectedSchedId && !full) ? Palette.Maroon : Palette.Border, 1))
                    {
                        g.DrawPath(pen, path2);
                    }
                };
                slot.Width = _schedPanel.Width;

                // Date box
                var dateBox = new Panel
                {
                    Left = 6,
                    Top = 6,
                    Width = 46,
                    Height = 34,
                    BackColor = full ? Color.FromArgb(136, 136, 136) : Palette.Maroon
                };
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, 46, 34), 6))
                {
                    dateBox.Region = new Region(path);
                }
                dateBox.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var f1 = new Font("Segoe UI", 14f, FontStyle.Bold))
                    using (var f2 = new Font("Segoe UI", 7f))
                    using (var b = new SolidBrush(Color.White))
                    {
                        g.DrawString(day, f1, b, new Point(4, 1));
                        g.DrawString(month, f2, b, new Point(8, 22));
                    }
                };

                var lblTime = new Label { Text = time, Font = Palette.FontBold, ForeColor = Palette.TextPrimary, BackColor = Color.Transparent, Left = 60, Top = 6, AutoSize = true };
                var lblSub = new Label { Text = sub, Font = Palette.FontTiny, ForeColor = Palette.TextMuted, BackColor = Color.Transparent, Left = 60, Top = 24, AutoSize = true };

                string badgeTxt = full ? "Full" : (avail <= 5 ? $"{avail} slots left" : $"{avail} slots");
                Color badgeBg = full ? Palette.BadgeDangerBg : (avail <= 5 ? Palette.BadgePendingBg : Palette.BadgeSuccessBg);
                Color badgeFg = full ? Palette.Danger : (avail <= 5 ? Palette.Warning : Palette.Success);
                
                var badge = new Label
                {
                    Text = badgeTxt,
                    Font = Palette.FontTinyBold,
                    BackColor = badgeBg,
                    ForeColor = badgeFg,
                    AutoSize = true,
                    Padding = new Padding(6, 2, 6, 2),
                    Top = 14
                };
                badge.Left = slot.Width - badge.PreferredWidth - 4;

                slot.Controls.AddRange(new Control[] { dateBox, lblTime, lblSub, badge });
                slot.Resize += (s2, e2) => badge.Left = slot.Width - badge.PreferredWidth - 4;

                if (!full)
                {
                    slot.Click += (s, e) =>
                    {
                        _selectedSchedId = capturedI;
                        BuildScheduleSlots();
                    };
                    foreach (Control c in slot.Controls)
                        c.Click += (s, e) => { _selectedSchedId = capturedI; BuildScheduleSlots(); };
                }

                _schedPanel.Controls.Add(slot);
                sy += 50;
            }
        }

        private CheckBox AddChecklistItem(Panel parent, string text, int top)
        {
            var row = new Panel
            {
                Left = 12,
                Top = top,
                Height = 28,
                BackColor = Palette.Surface,
                Cursor = Cursors.Hand
            };
            row.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, row.Width, row.Height), 5))
                {
                    row.Region = new Region(path);
                }
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 5))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                }
            };

            var cb = new CheckBox { Left = 8, Top = 5, Width = 20, Height = 20 };
            cb.CheckedChanged += (s, e) =>
                row.BackColor = cb.Checked ? ColorTranslator.FromHtml("#F0FFF0") : Palette.Surface;

            var lbl = new Label
            {
                Text = text,
                Font = Palette.FontBase,
                ForeColor = Palette.TextPrimary,
                BackColor = Color.Transparent,
                Left = 32,
                Top = 6,
                AutoSize = true
            };

            row.Controls.Add(cb);
            row.Controls.Add(lbl);
            
            row.Click += (s, e) => cb.Checked = !cb.Checked;
            lbl.Click += (s, e) => cb.Checked = !cb.Checked;

            parent.Controls.Add(row);
            
            parent.Resize += (s, e) => row.Width = parent.Width - 24;
            row.Width = parent.Width - 24;
            
            return cb;
        }

        private void Cols_Resize(object sender, EventArgs e)
        {
            int half = (cols.Width - 10) / 2;
            leftCard.Width = half;
            rightCol.Left = half + 10;
            rightCol.Width = half;

            _txtWaist.Width = (half - 36) / 2;
            _txtHeight.Left = _txtWaist.Width + 24;
            _txtHeight.Width = (half - 36) / 2;

            lblWaist.Left = 12;
            lblHeight.Left = _txtWaist.Width + 24;

            _txtTailorNotes.Width = leftCard.Width - 24;
            
            gridUpper.Width = leftCard.Width - 24;
            gridLower.Width = leftCard.Width - 24;
            gridPE.Width = leftCard.Width - 24;
        }

        private void RightCol_Resize(object sender, EventArgs e)
        {
            cardSched.Width = rightCol.Width;
            _schedPanel.Width = cardSched.Width - 24;
            cardLib.Width = rightCol.Width;
            libSub.Width = cardLib.Width - 24;
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            cols.Width = avail;
            btnFinalize.Left = footer.Width - btnFinalize.Width - 12;
        }

        private void BtnFinalize_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var order = new UniformOrder
                {
                    EnrollmentId = _main.CurrentEnrollmentId.Value,
                    IdSchedId = _selectedSchedId,
                    UpperSize = _selUpper?.Text ?? _upperSize,
                    LowerSize = _selLower?.Text ?? _lowerSize,
                    PeSize = _selPE?.Text ?? _peSize,
                    TailorNotes = _txtTailorNotes.Text.Trim(),
                    BooksClaimed = _cbBooks.Checked,
                    NotebooksIssued = _cbNotebooks.Checked,
                    LibraryCardIssued = _cbLibCard.Checked
                };

                decimal.TryParse(UIHelper.GetText(_txtWaist), out decimal waist);
                decimal.TryParse(UIHelper.GetText(_txtHeight), out decimal height);
                order.WaistInches = waist > 0 ? waist : (decimal?)null;
                order.HeightCm = height > 0 ? height : (decimal?)null;

                UniformDAL.SaveUniformOrder(order);
                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value, 5, "Enrolled");

                // ── Update flowchart state ────────────────────────────────
                _main.UniformDone = true;

                MessageBox.Show(
                    "🎉  Enrollment complete!\n\nThe student is now officially ENROLLED for A.Y. 2025–2026.\n\nUniform size and ID schedule have been saved.",
                    "Enrollment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
