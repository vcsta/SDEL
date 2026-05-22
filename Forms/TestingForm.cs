using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public partial class TestingForm : Form
    {
        private readonly MainForm _main;

        // Layout constants — scaled for 1600-wide form
        private const int INPUT_H = 42;   // text field height
        private const int CARD_RAD = 10;   // card corner radius
        private const int ROW_H = 48;   // DGV row height
        private const int HDR_H = 48;   // card title bar height
        private const int PAD = 28;   // inner card padding

        // Status badge colours
        private static readonly Color C_DONE_BG = Color.FromArgb(220, 243, 228);
        private static readonly Color C_DONE_FG = Color.FromArgb(21, 105, 51);
        private static readonly Color C_PEND_BG = Color.FromArgb(255, 244, 220);
        private static readonly Color C_PEND_FG = Color.FromArgb(154, 95, 0);
        private static readonly Color C_WAIT_BG = Color.FromArgb(237, 237, 237);
        private static readonly Color C_WAIT_FG = Color.FromArgb(90, 90, 90);

        public TestingForm(MainForm main)
        {
            _main = main;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1024, 600);
            ApplyThemeAndBehaviors();
        }

        // ════════════════════════════════════════════════════════════════════
        //  SETUP
        // ════════════════════════════════════════════════════════════════════
        private void ApplyThemeAndBehaviors()
        {
            BackColor = Palette.Background;
            _scroll.BackColor = Palette.Background;
            _flow.BackColor = Color.Transparent;

            // ← Add this so the step bar repaints when maximized
            Resize += (s, e) => stepBar.Invalidate();


            BuildStepBar();
            BuildAlertBanner();
            BuildStatCards();
            BuildCardSteps();
            BuildCardResult();
            BuildFooter();

            VisibleChanged += (s, e) =>
            {
                if (Visible) { RefreshExamFeeDisplay(); DoLayout(); }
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
            stepBar.Height = 100;   // match ApplicationForm step bar height

            foreach (Control c in stepBar.Controls)
                c.Visible = false;

            stepBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                string[] labels = { "Application", "Testing", "Requirements",
                             "Payment", "Uniform & ID" };
                int n = labels.Length;
                float colW = stepBar.Width / (float)n;
                float cy = 44f;   // vertical centre — matches ApplicationForm
                float r = 20f;   // slightly larger circles

                for (int i = 0; i < n; i++)
                {
                    float cx = colW * i + colW / 2f;
                    bool isDone = i < 1;    // step 1 = done
                    bool isAct = i == 1;   // step 2 = active (Testing)

                    // ── Connector line
                    if (i > 0)
                    {
                        float prevCx = colW * (i - 1) + colW / 2f;
                        Color lineC = isDone ? Palette.Maroon : Palette.Border;
                        using (var pen = new Pen(lineC, isDone ? 2.5f : 1.5f))
                            g.DrawLine(pen, prevCx + r + 4, cy, cx - r - 4, cy);
                    }

                    // ── Circle
                    Color bg = (isDone || isAct) ? Palette.Maroon : Color.White;
                    Color fg = (isDone || isAct) ? Color.White : Palette.TextMuted;
                    Color brd = (isDone || isAct) ? Palette.Maroon : Palette.Border;

                    using (var b = new SolidBrush(bg))
                        g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
                    using (var p = new Pen(brd, isAct ? 2.5f : 1.5f))
                        g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);

                    // ── Number / checkmark
                    string num = isDone ? "✓" : (i + 1).ToString();
                    using (var f = new Font("Segoe UI", 10f,
                               isAct ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        g.DrawString(num, f, b,
                            new RectangleF(cx - r, cy - r, r * 2, r * 2), sf);
                    }

                    // ── Label below circle
                    Color lblC = isAct ? Palette.Maroon
                               : isDone ? Palette.TextPrimary
                                        : Palette.TextMuted;
                    FontStyle lblStyle = (isAct || isDone)
                        ? FontStyle.Bold : FontStyle.Regular;

                    using (var f = new Font("Segoe UI", 9f, lblStyle))
                    using (var b = new SolidBrush(lblC))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(labels[i], f, b,
                            new RectangleF(cx - 70, cy + r + 6, 140, 22), sf);
                    }
                }

                // ── Bottom divider line
                using (var p = new Pen(Palette.Border, 1))
                    g.DrawLine(p, 0, stepBar.Height - 1,
                                  stepBar.Width, stepBar.Height - 1);
            };

            // Repaint step bar whenever the form resizes
            stepBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Resize += (s, e) => stepBar.Invalidate();
        }

        // ── Alert banner ─────────────────────────────────────────────────────
        private void BuildAlertBanner()
        {
            alert.BackColor = Color.Transparent;
            alert.Controls.Clear();
            var lbl = UIHelper.MakeAlert(
                "Your application has been received by the Guidance Counselor. " +
                "Please complete the entrance examination steps below.",
                AlertType.Info);
            lbl.Dock = DockStyle.Fill;
            alert.Controls.Add(lbl);
        }

        // ── Stat cards ───────────────────────────────────────────────────────
        private void BuildStatCards()
        {
            StyleStatCard(statCard1, _lblStatGradeValue, lblStatGradeLabel, Palette.Info);
            StyleStatCard(statCard2, _lblStatFeeValue, _lblStatFeeLabel, Palette.Maroon);
            StyleStatCard(statCard3, lblStatStatusValue, lblStatStatusLabel, Palette.Warning);
        }

        private void StyleStatCard(Panel p, Label val, Label lbl, Color valColor)
        {
            p.BackColor = Palette.Surface;
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, p.Width, p.Height), CARD_RAD))
                    p.Region = new Region(path);
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, p.Width - 1, p.Height - 1), CARD_RAD))
                using (var pen = new Pen(Palette.Border, 1))
                    g.DrawPath(pen, path2);
            };

            val.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            val.ForeColor = valColor;
            val.BackColor = Color.Transparent;

            lbl.Font = new Font("Segoe UI", 10f);
            lbl.ForeColor = Palette.TextMuted;
            lbl.BackColor = Color.Transparent;
        }

        // ── Examination Process card ──────────────────────────────────────────
        private void BuildCardSteps()
        {
            SetupPanelCard(cardSteps, lblCardStepsTitle, "📋  Examination Process");

            _dgvSteps.BackgroundColor = Palette.Surface;
            _dgvSteps.BorderStyle = BorderStyle.None;
            _dgvSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            _dgvSteps.Font = new Font("Segoe UI", 10.5f);
            _dgvSteps.GridColor = Palette.Border;
            _dgvSteps.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _dgvSteps.EnableHeadersVisualStyles = false;

            _dgvSteps.ColumnHeadersDefaultCellStyle.BackColor = Palette.Background;
            _dgvSteps.ColumnHeadersDefaultCellStyle.ForeColor = Palette.TextMuted;
            _dgvSteps.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _dgvSteps.ColumnHeadersDefaultCellStyle.SelectionBackColor = Palette.Background;
            _dgvSteps.DefaultCellStyle.SelectionBackColor = Palette.GoldPale;
            _dgvSteps.DefaultCellStyle.SelectionForeColor = Palette.TextPrimary;
            _dgvSteps.DefaultCellStyle.Padding = new Padding(4, 6, 4, 6);

            _dgvSteps.Columns.Clear();

            _dgvSteps.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColStep",
                HeaderText = "Step",
                Width = 70,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter,
                                     Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) }
            });
            _dgvSteps.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColDesc",
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            _dgvSteps.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColStatus",
                HeaderText = "Status",
                Width = 130,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            _dgvSteps.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColAction",
                HeaderText = "Action",
                Width = 200,
                ReadOnly = false,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                FlatStyle = FlatStyle.Flat,
                UseColumnTextForButtonValue = false
            });

            _dgvSteps.Rows.Clear();
            AddProcessRow("1", "Submit Application Form to Guidance Counselor", "Done", "—");
            AddProcessRow("2", "Pay Entrance Exam Fee at Cashier", "Pending", "Record Payment");
            AddProcessRow("3", "Get Entrance Exam Permit", "Waiting", "Print Permit");
            AddProcessRow("4", "Take Entrance Examination", "Waiting", "—");
            AddProcessRow("5", "Receive & Encode Exam Result", "Waiting", "—");

            _dgvSteps.CellPainting += DgvSteps_CellPainting;
            _dgvSteps.CellClick += DgvSteps_CellClick;
        }

        private void AddProcessRow(string step, string desc, string status, string action)
        {
            int idx = _dgvSteps.Rows.Add(step, desc, status, action);
            _dgvSteps.Rows[idx].Tag = status;
        }

        private void DgvSteps_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Status badge
            if (e.ColumnIndex == _dgvSteps.Columns["ColStatus"].Index)
            {
                e.PaintBackground(e.ClipBounds, true);

                string key = _dgvSteps.Rows[e.RowIndex].Tag?.ToString() ?? "";
                Color bgB, fgB;
                switch (key)
                {
                    case "Done": bgB = C_DONE_BG; fgB = C_DONE_FG; break;
                    case "Pending": bgB = C_PEND_BG; fgB = C_PEND_FG; break;
                    default: bgB = C_WAIT_BG; fgB = C_WAIT_FG; break;
                }

                string txt = e.Value?.ToString() ?? "";
                var f = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                SizeF ts = e.Graphics.MeasureString(txt, f);
                float bw = ts.Width + 24, bh = 26;
                float bx = e.CellBounds.X + (e.CellBounds.Width - bw) / 2f;
                float by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2f;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(
                    new Rectangle((int)bx, (int)by, (int)bw, (int)bh), 13))
                using (var b = new SolidBrush(bgB))
                    e.Graphics.FillPath(b, path);

                using (var b = new SolidBrush(fgB))
                {
                    var sf = new StringFormat
                    { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(txt, f, b, new RectangleF(bx, by, bw, bh), sf);
                }
                f.Dispose();
                e.Handled = true;
                return;
            }

            // Action column
            if (e.ColumnIndex == _dgvSteps.Columns["ColAction"].Index)
            {
                e.PaintBackground(e.ClipBounds, true);
                string act = e.Value?.ToString() ?? "—";

                if (act == "—")
                {
                    using (var b = new SolidBrush(Palette.TextMuted))
                    {
                        var sf = new StringFormat
                        { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        e.Graphics.DrawString("—", _dgvSteps.Font, b, e.CellBounds, sf);
                    }
                    e.Handled = true;
                    return;
                }

                int bw2 = 162, bh2 = 32;
                int bx2 = e.CellBounds.X + (e.CellBounds.Width - bw2) / 2;
                int by2 = e.CellBounds.Y + (e.CellBounds.Height - bh2) / 2;
                var rect = new Rectangle(bx2, by2, bw2, bh2);

                bool filled = act == "Record Payment";
                Color btnBg = filled ? Palette.Maroon : Color.White;
                Color btnFg = filled ? Color.White : Palette.TextPrimary;
                Color btnBrd = filled ? Palette.Maroon : Color.FromArgb(200, 200, 200);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(rect, 7))
                {
                    using (var b = new SolidBrush(btnBg)) e.Graphics.FillPath(b, path);
                    using (var p = new Pen(btnBrd, 1)) e.Graphics.DrawPath(p, path);
                }
                using (var f = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (var b = new SolidBrush(btnFg))
                {
                    var sf = new StringFormat
                    { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(act, f, b, new RectangleF(bx2, by2, bw2, bh2), sf);
                }
                e.Handled = true;
            }
        }

        private void DgvSteps_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != _dgvSteps.Columns["ColAction"].Index) return;
            string action = _dgvSteps.Rows[e.RowIndex].Cells["ColAction"].Value?.ToString() ?? "";
            if (action == "Record Payment") OnRecordPaymentClicked(e.RowIndex);
            else if (action == "Print Permit") OnPrintPermitClicked(e.RowIndex);
        }

        private void OnRecordPaymentClicked(int rowIndex)
        {
            MessageBox.Show("Record payment dialog.\n\nImplement logic to mark payment received.",
                "Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnPrintPermitClicked(int rowIndex)
        {
            MessageBox.Show("Exam Permit print dialog.\n\nImplement PDF generation for exam permit.",
                "Print Permit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Exam Result Entry card ────────────────────────────────────────────
        private void BuildCardResult()
        {
            SetupPanelCard(cardResult, lblCardResultTitle,
                "⭐  Exam Result Entry  (Registrar / Guidance Use)");

            SetupFieldLabel(lblExamDate);
            SetupFieldLabel(lblRawScore);
            SetupFieldLabel(lblResult);
            SetupFieldLabel(lblRemarks);

            UIHelper.StyleDatePicker(_dtpExamDate);
            UIHelper.StyleTextBox(_txtRawScore, "e.g. 85");
            UIHelper.StyleComboBox(_cboResult,
                new[] { "— Pending —", "PASSED", "FAILED", "For Interview" });
            UIHelper.StyleTextBox(_txtRemarks, "Optional notes from the guidance counselor...");
            _txtRemarks.Multiline = true;
            _txtRemarks.ScrollBars = ScrollBars.None;

            _lblStatusBadge.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            _lblStatusBadge.BackColor = Palette.BadgePendingBg;
            _lblStatusBadge.ForeColor = Palette.Warning;

            UIHelper.StylePrimaryBtn(btnSave);
            btnSave.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnSave.Click += BtnSaveResult_Click;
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
            btnBack.Click += (s, e) => _main.ShowForm("Application");

            UIHelper.StylePrimaryBtn(_btnProceed);
            _btnProceed.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            _btnProceed.Click += BtnProceed_Click;
        }

        // ════════════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════════════
        private void SetupPanelCard(Panel card, Label titleLbl, string title)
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
            };

            titleLbl.Text = title;
            titleLbl.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            titleLbl.ForeColor = Palette.TextPrimary;
            titleLbl.BackColor = Color.Transparent;
            titleLbl.Height = HDR_H;
            titleLbl.Dock = DockStyle.Top;
            titleLbl.TextAlign = ContentAlignment.MiddleLeft;
            titleLbl.Padding = new Padding(16, 0, 0, 0);
            titleLbl.BringToFront();
        }

        private void SetupFieldLabel(Label lbl)
        {
            lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lbl.ForeColor = Palette.TextMuted;
            lbl.BackColor = Color.Transparent;
        }

        // ════════════════════════════════════════════════════════════════════
        //  DATA REFRESH
        // ════════════════════════════════════════════════════════════════════
        private void RefreshExamFeeDisplay()
        {
            string grade = _main.CurrentGradeLevel ?? "";
            bool isExamFree = grade == "Kindergarten" ||
                                grade == "Grade 11 (SHS)" ||
                                grade == "Grade 12 (SHS)";

            _lblStatGradeValue.Text = string.IsNullOrEmpty(grade) ? "—" : grade;

            _lblStatFeeValue.Text = isExamFree ? "FREE" : "₱150";
            _lblStatFeeValue.ForeColor = isExamFree ? Palette.Success : Palette.Maroon;
            _lblStatFeeLabel.Text = isExamFree ? "Kinder / SHS — No Exam Fee" : "Exam Fee (Grades 1–10)";

            if (_dgvSteps.Rows.Count > 1)
            {
                if (isExamFree)
                {
                    _dgvSteps.Rows[1].Cells["ColDesc"].Value = "No Exam Fee required (Kinder / SHS)";
                    _dgvSteps.Rows[1].Cells["ColStatus"].Value = "Done";
                    _dgvSteps.Rows[1].Cells["ColAction"].Value = "—";
                    _dgvSteps.Rows[1].Tag = "Done";
                }
                else
                {
                    _dgvSteps.Rows[1].Cells["ColDesc"].Value = "Pay Entrance Exam Fee at Cashier (₱150 for Grades 1–10)";
                    _dgvSteps.Rows[1].Cells["ColStatus"].Value = "Pending";
                    _dgvSteps.Rows[1].Cells["ColAction"].Value = "Record Payment";
                    _dgvSteps.Rows[1].Tag = "Pending";
                }
            }

            if (_btnProceed != null)
                _btnProceed.Visible = _main.ExamPassed != false;
        }

        // ════════════════════════════════════════════════════════════════════
        //  LAYOUT  (runs at runtime, adapts to actual width)
        // ════════════════════════════════════════════════════════════════════
        private void DoLayout()
        {
            int avail = _flow.Width;
            if (avail <= 10) return;

            // ── Alert
            alert.Height = 52;

            // ── Stat row: 3 equal cards, 24 px gaps
            int gap1 = 24;
            int cw = (avail - gap1 * 2) / 3;
            statRow.Height = 100;
            statCard1.SetBounds(0, 0, cw, 100);
            statCard2.SetBounds(cw + gap1, 0, cw, 100);
            statCard3.SetBounds((cw + gap1) * 2, 0, cw, 100);
            PositionStatLabels(statCard1, _lblStatGradeValue, lblStatGradeLabel);
            PositionStatLabels(statCard2, _lblStatFeeValue, _lblStatFeeLabel);
            PositionStatLabels(statCard3, lblStatStatusValue, lblStatStatusLabel);

            // ── Card Steps
            int dgvH = ROW_H * _dgvSteps.Rows.Count + _dgvSteps.ColumnHeadersHeight + 2;
            cardSteps.Height = HDR_H + dgvH + 8;
            _dgvSteps.SetBounds(0, HDR_H, cardSteps.Width, dgvH);

            // ── Card Result
            int inner = cardResult.Width - PAD * 2;
            int col3 = (inner - gap1 * 2) / 3;
            int row1Y = HDR_H + 18;   // label Y
            int row1F = row1Y + 22;   // field Y

            lblExamDate.SetBounds(PAD, row1Y, col3, 20);
            _dtpExamDate.SetBounds(PAD, row1F, col3, INPUT_H);

            lblRawScore.SetBounds(PAD + col3 + gap1, row1Y, col3, 20);
            _txtRawScore.SetBounds(PAD + col3 + gap1, row1F, col3, INPUT_H);

            lblResult.SetBounds(PAD + (col3 + gap1) * 2, row1Y, col3, 20);
            _cboResult.SetBounds(PAD + (col3 + gap1) * 2, row1F, col3, INPUT_H);

            int row2Y = row1F + INPUT_H + 14;
            lblRemarks.SetBounds(PAD, row2Y, inner, 20);
            _txtRemarks.SetBounds(PAD, row2Y + 22, inner, 64);

            int row3Y = row2Y + 22 + 64 + 14;
            _lblStatusBadge.SetBounds(PAD, row3Y, 280, 36);
            btnSave.SetBounds(cardResult.Width - PAD - 188, row3Y, 188, 44);
            cardResult.Height = row3Y + 52;

            // ── Footer
            footer.Height = 68;
            btnBack.Size = new Size(130, 42);
            btnBack.Location = new Point(16, 13);
            _btnProceed.Size = new Size(422, 42);
            _btnProceed.Left = footer.Width - _btnProceed.Width - 16;

            _flow.PerformLayout();
        }

        private void PositionStatLabels(Panel card, Label val, Label lbl)
        {
            val.SetBounds(20, 14, card.Width - 40, 42);
            lbl.SetBounds(20, 62, card.Width - 40, 24);
        }

        // ════════════════════════════════════════════════════════════════════
        //  BUTTON EVENTS
        // ════════════════════════════════════════════════════════════════════
        private void BtnSaveResult_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment found. Please complete the Application step first.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_cboResult.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a result status.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(_txtRawScore.Text.Trim(), out decimal score);

            try
            {
                string resultStr = _cboResult.SelectedItem.ToString();
                bool passed = resultStr == "PASSED";

                EnrollmentDAL.SaveTestingResult(_main.CurrentEnrollmentId.Value,
                    score, score, score, resultStr, _txtRemarks.Text.Trim());

                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value,
                    passed ? 3 : 2, passed ? "For Requirements" : "Rejected");

                _main.ExamPassed = passed;
                _main.TestingDone = passed;

                if (_dgvSteps.Rows.Count >= 5)
                {
                    _dgvSteps.Rows[4].Cells["ColStatus"].Value = passed ? "Done" : "Failed";
                    _dgvSteps.Rows[4].Tag = passed ? "Done" : "Failed";
                    _dgvSteps.InvalidateRow(4);
                }

                _lblStatusBadge.Text = passed ? "✔  PASSED" : "✕  FAILED";
                _lblStatusBadge.BackColor = passed ? Palette.BadgeSuccessBg : Palette.BadgeDangerBg;
                _lblStatusBadge.ForeColor = passed ? Palette.Success : Palette.Danger;

                if (passed)
                {
                    MessageBox.Show("Exam Result: PASSED! ✔\n\nProceeding to Stage 3 — Submission of Requirements.",
                        "Exam Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _main.ShowForm("Requirements");
                }
                else
                {
                    _btnProceed.Visible = false;
                    MessageBox.Show(
                        "Exam Result: FAILED ✕\n\nAs per the enrollment process, the application has ended.\n\nThe student did not pass the entrance examination.",
                        "Enrollment Ended", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnProceed_Click(object sender, EventArgs e)
        {
            if (_main.ExamPassed != true)
            {
                string msg = _main.ExamPassed == false
                    ? "The entrance exam result was FAILED.\n\nAs per the enrollment process, the application has ended."
                    : "Please save the exam result first before proceeding.";
                MessageBox.Show(msg,
                    _main.ExamPassed == false ? "Enrollment Ended" : "Exam Required",
                    MessageBoxButtons.OK,
                    _main.ExamPassed == false ? MessageBoxIcon.Stop : MessageBoxIcon.Warning);
                return;
            }
            _main.ShowForm("Requirements");
        }

        private void stepBar_Paint(object sender, PaintEventArgs e)
        {
            // Drawing handled by the lambda in BuildStepBar()
        }

        private void _scroll_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}