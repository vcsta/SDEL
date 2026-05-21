using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public class UniformPanel : Panel
    {
        private readonly MainForm _main;

        private Panel _scroll;
        private FlowLayoutPanel _flow;

        // Uniform sizing
        private Button _selUpper, _selLower, _selPE;
        private string _upperSize = "M", _lowerSize = "L", _peSize = "M";
        private TextBox _txtWaist, _txtHeight, _txtTailorNotes;

        // ID schedule
        private int _selectedSchedId = 1;
        private Panel _schedPanel;

        // Library
        private CheckBox _cbBooks, _cbNotebooks, _cbLibCard;

        private static readonly string[] Sizes = { "XS", "S", "M", "L", "XL", "XXL" };

        private static readonly (string Day, string Month, string Time, string Sub, int Avail, bool Full)[] Schedules =
        {
            ("23", "Jun", "8:00 AM – 10:00 AM",   "Monday morning session",      15, false),
            ("24", "Jun", "10:00 AM – 12:00 PM",  "Tuesday mid-morning session", 22, false),
            ("25", "Jun", "1:00 PM – 3:00 PM",    "Wednesday afternoon session",  5, false),
            ("26", "Jun", "8:00 AM – 10:00 AM",   "Thursday morning session",     0, true),
        };

        public UniformPanel(MainForm main)
        {
            _main = main;
            this.BackColor  = Palette.Background;
            this.AutoScroll = false;
            this.Padding    = new Padding(0);
            Build();
        }

        private void Build()
        {
            // ── Step bar ─────────────────────────────────────────────────
            var stepBar = UIHelper.MakeStepBar(5);
            stepBar.Dock = DockStyle.Top;
            stepBar.Height = 72;
            stepBar.BackColor = Palette.Surface;
            this.Controls.Add(stepBar);

            // ── Scroll wrapper ────────────────────────────────────────────
            _scroll = new Panel
            {
                Dock       = DockStyle.Fill,
                BackColor  = Palette.Background,
                AutoScroll = true,
                Padding    = new Padding(32, 20, 32, 20)
            };
            this.Controls.Add(_scroll);

            // ── FlowLayout ────────────────────────────────────────────────
            _flow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoSize      = true,
                AutoSizeMode  = AutoSizeMode.GrowAndShrink,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0)
            };
            _scroll.Controls.Add(_flow);

            // ── Success alert ─────────────────────────────────────────────
            var alert = UIHelper.MakeAlert(
                "Payment confirmed!  Please select your uniform sizes and choose a schedule for ID picture taking.",
                AlertType.Success);
            alert.Tag = "alert";
            alert.Margin = new Padding(0, 0, 0, 16);
            _flow.Controls.Add(alert);

            // ── Two-column container ──────────────────────────────────────
            var cols = new Panel
            {
                Height    = 520,
                BackColor = Color.Transparent,
                Margin    = new Padding(0, 0, 0, 16)
            };
            cols.Tag = "cols";

            // Left — Uniform Fitting
            var leftCard = new Panel { Left = 0, Top = 0, Width = 430, Height = 510, BackColor = Palette.Surface };
            leftCard.Paint += CardBorder;
            cols.Controls.Add(leftCard);
            AddCardTitle(leftCard, "👔  Uniform Fitting");

            // Right column
            var rightCol = new Panel { Left = 440, Top = 0, Width = 450, Height = 510, BackColor = Color.Transparent };
            cols.Controls.Add(rightCol);

            int ly = 44;
            ly = AddSizeGroup(leftCard, "School Uniform — Upper (Polo/Blouse)", ly, ref _selUpper, "M");
            ly = AddSizeGroup(leftCard, "School Uniform — Lower (Pants/Skirt)", ly, ref _selLower, "L");
            ly = AddSizeGroup(leftCard, "P.E. Uniform", ly, ref _selPE, "M");

            var lblWaist = UIHelper.MakeFieldLabel("Waist Size (inches)"); leftCard.Controls.Add(lblWaist);
            var lblHeight = UIHelper.MakeFieldLabel("Height (cm)"); leftCard.Controls.Add(lblHeight);

            _txtWaist  = UIHelper.MakeTextBox("e.g. 28");  _txtWaist.SetBounds(12, ly + 16, 190, 26);  leftCard.Controls.Add(_txtWaist);
            _txtHeight = UIHelper.MakeTextBox("e.g. 150"); _txtHeight.SetBounds(224, ly + 16, 190, 26); leftCard.Controls.Add(_txtHeight);
            ly += 50;

            AddFL(leftCard, "Additional Notes for Tailor", 12, ly);
            _txtTailorNotes = UIHelper.MakeTextArea(3);
            _txtTailorNotes.SetBounds(12, ly + 16, 404, 60);
            leftCard.Controls.Add(_txtTailorNotes);

            cols.Resize += (s, e) =>
            {
                int half = (cols.Width - 10) / 2;
                leftCard.Width  = half;
                rightCol.Left   = half + 10;
                rightCol.Width  = half;

                _txtWaist.Width  = (half - 36) / 2;
                _txtHeight.Left  = _txtWaist.Width + 24;
                _txtHeight.Width = (half - 36) / 2;

                lblWaist.Left = 12;
                lblHeight.Left = _txtWaist.Width + 24;

                _txtTailorNotes.Width = leftCard.Width - 24;
                foreach (Control g in leftCard.Controls)
                    if (g is Panel sizeGrid) sizeGrid.Width = leftCard.Width - 24;
            };

            // ── Right column — ID Schedule card ────────────────────────────
            var cardSched = new Panel { Left = 0, Top = 0, Width = rightCol.Width, Height = 290, BackColor = Palette.Surface };
            cardSched.Paint += CardBorder;
            rightCol.Controls.Add(cardSched);
            AddCardTitle(cardSched, "📷  ID Picture Taking — Schedule");

            var subLbl = new Label
            {
                Text = "Select your preferred schedule. Wait for confirmation.",
                Font = Palette.FontTiny, ForeColor = Palette.TextMuted, BackColor = Color.Transparent,
                Left = 12, Top = 40, AutoSize = true
            };
            cardSched.Controls.Add(subLbl);
            _schedPanel = new Panel { Left = 12, Top = 56, Width = cardSched.Width - 24, Height = 220, BackColor = Color.Transparent };
            cardSched.Controls.Add(_schedPanel);
            BuildScheduleSlots();
            rightCol.Resize += (s, e) =>
            {
                cardSched.Width = rightCol.Width;
                _schedPanel.Width = cardSched.Width - 24;
            };

            // Library card
            var cardLib = new Panel { Left = 0, Top = 298, Width = rightCol.Width, Height = 178, BackColor = Palette.Surface };
            cardLib.Paint += CardBorder;
            rightCol.Controls.Add(cardLib);
            AddCardTitle(cardLib, "🪪  Library Card & Books");

            var libSub = new Label
            {
                Text = "After uniform fitting and ID taking, proceed to Library to claim books and notebooks.",
                Font = Palette.FontTiny, ForeColor = Palette.TextMuted, BackColor = Color.Transparent,
                Left = 12, Top = 40, Width = 390, Height = 26
            };
            cardLib.Controls.Add(libSub);

            _cbBooks     = AddChecklistItem(cardLib, "Books & Workbooks claimed",    72);
            _cbNotebooks = AddChecklistItem(cardLib, "Notebooks issued",             106);
            _cbLibCard   = AddChecklistItem(cardLib, "Library Card signed & issued", 140);

            rightCol.Resize += (s, e) =>
            {
                cardLib.Width = rightCol.Width;
                libSub.Width  = cardLib.Width - 24;
            };

            _flow.Controls.Add(cols);

            // ── Final footer ──────────────────────────────────────────────
            var footer = AddFooter("← Back", "Payment", "✔  Finalize Enrollment — ENROLLED!", "Finalize");
            footer.Tag = "footer";
            _flow.Controls.Add(footer);

            // ── Trigger layout on show + resize ──────────────────────────
            VisibleChanged += (s, e) => { if (Visible) DoLayout(); };
            _scroll.Resize  += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            Panel cols = null;
            Panel footer = null;

            foreach (Control c in _flow.Controls)
            {
                if (c is Panel p)
                {
                    if (p.Tag as string == "cols") cols = p;
                    else if (p.Tag as string == "footer") footer = p;
                }
            }

            if (cols != null)
            {
                cols.Width = avail;
            }

            if (footer != null)
            {
                foreach (Control c in footer.Controls)
                {
                    if (c is Button btn)
                    {
                        if (btn.BackColor == Palette.Gold) // Next button
                        {
                            btn.Left = footer.Width - btn.Width - 12;
                        }
                    }
                }
            }
        }

        // ── Size selector grid ────────────────────────────────────────────
        private int AddSizeGroup(Panel parent, string label, int top, ref Button selectedBtn, string defaultSize)
        {
            AddFL(parent, label, 12, top);
            top += 16;
            var grid = new Panel { Left = 12, Top = top, Height = 36, BackColor = Color.Transparent };
            grid.Width = parent.Width - 24;

            int idx = 0;
            Button[] selHolder = { null };

            foreach (var size in Sizes)
            {
                bool isDefault = size == defaultSize;
                var btn = new Button
                {
                    Text      = size,
                    Width     = 48,
                    Height    = 30,
                    Left      = idx * 52,
                    Top       = 0,
                    Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = isDefault ? Palette.Maroon : Palette.Surface,
                    ForeColor = isDefault ? Color.White    : Palette.TextPrimary,
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = isDefault ? Palette.Maroon : Palette.Border;
                btn.FlatAppearance.BorderSize  = 1;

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
            parent.Controls.Add(grid);
            return top + 42;
        }

        // ── Schedule slots ────────────────────────────────────────────────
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
                    Top       = sy,
                    Left      = 0,
                    Height    = 46,
                    Anchor    = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                    BackColor = (capturedI == _selectedSchedId && !full) ? Color.FromArgb(10, 107, 26, 42) : Palette.Surface,
                    Cursor    = full ? Cursors.No : Cursors.Hand
                };
                slot.Paint += (s, e) =>
                {
                    using (var pen = new Pen((capturedI == _selectedSchedId && !full) ? Palette.Maroon : Palette.Border, 1))
                        e.Graphics.DrawRectangle(pen, 0, 0, slot.Width - 1, slot.Height - 1);
                };
                slot.Width = _schedPanel.Width;

                // Date box
                var dateBox = new Panel
                {
                    Left = 6, Top = 6, Width = 46, Height = 34,
                    BackColor = full ? Color.FromArgb(136, 136, 136) : Palette.Maroon
                };
                dateBox.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var f1 = new Font("Segoe UI", 14f, FontStyle.Bold))
                    using (var f2 = new Font("Segoe UI", 7f))
                    using (var b  = new SolidBrush(Color.White))
                    {
                        g.DrawString(day,   f1, b, new Point(4,  1));
                        g.DrawString(month, f2, b, new Point(8, 22));
                    }
                };

                var lblTime = new Label { Text = time, Font = Palette.FontBold, ForeColor = Palette.TextPrimary, BackColor = Color.Transparent, Left = 60, Top = 6,  AutoSize = true };
                var lblSub  = new Label { Text = sub,  Font = Palette.FontTiny, ForeColor = Palette.TextMuted,  BackColor = Color.Transparent, Left = 60, Top = 24, AutoSize = true };

                string badgeTxt = full ? "Full" : (avail <= 5 ? $"{avail} slots left" : $"{avail} slots");
                Color  badgeBg  = full ? Palette.BadgeDangerBg  : (avail <= 5 ? Palette.BadgePendingBg : Palette.BadgeSuccessBg);
                Color  badgeFg  = full ? Palette.Danger          : (avail <= 5 ? Palette.Warning        : Palette.Success);
                var badge = new Label
                {
                    Text = badgeTxt, Font = Palette.FontTinyBold,
                    BackColor = badgeBg, ForeColor = badgeFg,
                    AutoSize = true, Padding = new Padding(6, 2, 6, 2),
                    Top = 14
                };
                badge.Left = _schedPanel.Width - badge.PreferredWidth - 4;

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

        // ── Library checklist item ─────────────────────────────────────────
        private CheckBox AddChecklistItem(Panel parent, string text, int top)
        {
            var row = new Panel
            {
                Left = 12, Top = top, Height = 28, BackColor = Palette.Surface, Cursor = Cursors.Hand
            };
            row.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, row.Width - 1, row.Height - 1);
            };

            var cb = new CheckBox { Left = 8, Top = 5, Width = 20, Height = 20 };
            cb.CheckedChanged += (s, e) =>
                row.BackColor = cb.Checked ? ColorTranslator.FromHtml("#F0FFF0") : Palette.Surface;

            var lbl = new Label
            {
                Text = text, Font = Palette.FontBase, ForeColor = Palette.TextPrimary,
                BackColor = Color.Transparent, Left = 32, Top = 6, AutoSize = true
            };

            row.Controls.Add(cb);
            row.Controls.Add(lbl);
            row.Click    += (s, e) => cb.Checked = !cb.Checked;
            lbl.Click    += (s, e) => cb.Checked = !cb.Checked;

            parent.Controls.Add(row);
            parent.Resize += (s, e) => row.Width = parent.Width - 24;
            row.Width = parent.Width - 24;
            return cb;
        }

        // ── Finalize ──────────────────────────────────────────────────────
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
                    EnrollmentId      = _main.CurrentEnrollmentId.Value,
                    IdSchedId         = _selectedSchedId,
                    UpperSize         = _selUpper?.Text ?? _upperSize,
                    LowerSize         = _selLower?.Text ?? _lowerSize,
                    PeSize            = _selPE?.Text   ?? _peSize,
                    TailorNotes       = _txtTailorNotes.Text.Trim(),
                    BooksClaimed      = _cbBooks.Checked,
                    NotebooksIssued   = _cbNotebooks.Checked,
                    LibraryCardIssued = _cbLibCard.Checked
                };

                decimal.TryParse(UIHelper.GetText(_txtWaist),  out decimal waist);
                decimal.TryParse(UIHelper.GetText(_txtHeight), out decimal height);
                order.WaistInches = waist > 0 ? waist : (decimal?)null;
                order.HeightCm    = height > 0 ? height : (decimal?)null;

                UniformDAL.SaveUniformOrder(order);
                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value, 5, "Enrolled");

                MessageBox.Show(
                    "🎉  Enrollment complete!\n\nThe student is now officially ENROLLED for A.Y. 2025–2026.\n\nUniform size and ID schedule have been saved.",
                    "Enrollment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private static void CardBorder(object s, System.Windows.Forms.PaintEventArgs e)
        {
            var p = s as Panel;
            if (p == null) return;
            using (var pen = new Pen(Palette.Border, 1))
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        }

        private static void AddCardTitle(Panel card, string text)
        {
            var ttl = new Label
            {
                Text = text, Font = Palette.FontBold, ForeColor = Palette.TextPrimary,
                BackColor = Palette.Background, Height = 36, Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0)
            };
            ttl.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, ttl.Height - 1, ttl.Width, ttl.Height - 1);
                using (var br = new SolidBrush(Palette.Maroon))
                    e.Graphics.FillRectangle(br, 0, 8, 3, 20);
            };
            card.Controls.Add(ttl);
        }

        private static void AddFL(Panel card, string text, int x, int y)
        {
            var lbl = UIHelper.MakeFieldLabel(text);
            lbl.Left = x; lbl.Top = y;
            card.Controls.Add(lbl);
        }

        private Panel AddFooter(string backText, string backScreen, string nextText, string nextScreen)
        {
            var footer = new Panel
            {
                Height = 56,
                BackColor = Palette.Surface,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 8, 0, 0)
            };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            var btnBack = UIHelper.MakeOutlineBtn(backText, 100);
            btnBack.Height = 38; btnBack.Top = 9; btnBack.Left = 12;
            btnBack.Click += (s, e) => _main.ShowPanel(backScreen);

            var btnFinalize = UIHelper.MakeGoldBtn(nextText, 300);
            btnFinalize.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnFinalize.Height = 38; btnFinalize.Top = 9;
            btnFinalize.Click += BtnFinalize_Click;

            footer.Controls.Add(btnBack);
            footer.Controls.Add(btnFinalize);
            return footer;
        }
    }
}
