using System;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public class TestingPanel : Panel
    {
        private readonly MainForm _main;

        private Panel _scroll;
        private FlowLayoutPanel _flow;

        private DateTimePicker _dtpExamDate;
        private TextBox _txtRawScore, _txtRemarks;
        private ComboBox _cboResult;
        private DataGridView _dgvSteps;
        private Label _lblStatusBadge;

        // Stat labels for dynamic exam fee display
        private Label _lblStatFeeValue, _lblStatFeeLabel;
        private Label _lblStatGradeValue;
        // Footer proceed button (to hide/show based on exam result)
        private Button _btnProceed;

        public TestingPanel(MainForm main)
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
            var stepBar = UIHelper.MakeStepBar(2);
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

            // ── Info alert ───────────────────────────────────────────────
            var alert = UIHelper.MakeAlert(
                "Your application has been received by the Guidance Counselor. Complete the entrance examination steps below.",
                AlertType.Info);
            alert.Tag = "alert";
            alert.Margin = new Padding(0, 0, 0, 16);
            _flow.Controls.Add(alert);

            // ── Stat row (dynamic exam fee based on grade level) ─────────
            var statRow = AddStatRow();
            statRow.Tag = "statRow";
            _flow.Controls.Add(statRow);

            // ── Examination Process card ──────────────────────────────────
            var cardSteps = BuildCard("📋  Examination Process", 230);
            cardSteps.Tag = "cardSteps";

            _dgvSteps = new DataGridView
            {
                Top              = 44,
                Left             = 12,
                Height           = 165,
                BackgroundColor  = Palette.Surface,
                BorderStyle      = BorderStyle.None,
                RowHeadersVisible= false,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly         = true,
                SelectionMode    = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font             = Palette.FontBase,
                GridColor        = Palette.Border,
                CellBorderStyle  = DataGridViewCellBorderStyle.SingleHorizontal
            };
            _dgvSteps.ColumnHeadersDefaultCellStyle.BackColor = Palette.Background;
            _dgvSteps.ColumnHeadersDefaultCellStyle.ForeColor = Palette.TextMuted;
            _dgvSteps.ColumnHeadersDefaultCellStyle.Font      = Palette.FontTinyBold;
            _dgvSteps.DefaultCellStyle.SelectionBackColor     = Palette.GoldPale;
            _dgvSteps.DefaultCellStyle.SelectionForeColor     = Palette.TextPrimary;
            _dgvSteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            _dgvSteps.Columns.Add("Step",   "Step");
            _dgvSteps.Columns.Add("Desc",   "Description");
            _dgvSteps.Columns.Add("Status", "Status");
            _dgvSteps.Columns["Step"].Width = 40;
            _dgvSteps.Columns["Desc"].Width = 340;

            _dgvSteps.Rows.Add("1", "Submit Application Form to Guidance Counselor", "✔ Done");
            _dgvSteps.Rows.Add("2", "Pay Entrance Exam Fee at Cashier (₱150 for G1-10, FREE for Kinder/SHS)", "⏳ Pending");
            _dgvSteps.Rows.Add("3", "Get Entrance Exam Permit", "⌛ Waiting");
            _dgvSteps.Rows.Add("4", "Take Entrance Examination", "⌛ Waiting");
            _dgvSteps.Rows.Add("5", "Receive & Encode Exam Result", "⌛ Waiting");

            // Color rows
            _dgvSteps.Rows[0].DefaultCellStyle.ForeColor = Palette.Success;
            _dgvSteps.Rows[1].DefaultCellStyle.ForeColor = Palette.Warning;

            cardSteps.Controls.Add(_dgvSteps);
            cardSteps.Resize += (s, e) => _dgvSteps.Width = cardSteps.Width - 24;
            _flow.Controls.Add(cardSteps);

            // ── Result Entry card ─────────────────────────────────────────
            var cardResult = BuildCard("⭐  Exam Result Entry  (Registrar / Guidance Use)", 240);
            cardResult.Tag = "cardResult";

            AddFieldLabel(cardResult, "Exam Date",  10, 54);
            AddFieldLabel(cardResult, "Raw Score",  230, 54);
            AddFieldLabel(cardResult, "Result",     450, 54);

            _dtpExamDate = UIHelper.MakeDatePicker();
            _dtpExamDate.Height = 36;
            cardResult.Controls.Add(_dtpExamDate);

            _txtRawScore = UIHelper.MakeTextBox("e.g. 85");
            _txtRawScore.Height = 36;
            cardResult.Controls.Add(_txtRawScore);

            _cboResult = UIHelper.MakeComboBox(new[] { "— Pending —", "PASSED", "FAILED", "For Interview" });
            _cboResult.Height = 36;
            cardResult.Controls.Add(_cboResult);

            AddFieldLabel(cardResult, "Remarks / Notes", 10, 100);
            _txtRemarks = UIHelper.MakeTextArea(2);
            _txtRemarks.Height = 44;
            cardResult.Controls.Add(_txtRemarks);

            // Footer inside card
            _lblStatusBadge = new Label
            {
                Text      = "⚠  Awaiting exam result",
                Font      = Palette.FontTinyBold,
                BackColor = Palette.BadgePendingBg,
                ForeColor = Palette.Warning,
                AutoSize  = true,
                Padding   = new Padding(8, 4, 8, 4)
            };
            cardResult.Controls.Add(_lblStatusBadge);

            var btnSave = UIHelper.MakePrimaryBtn("💾  Save Result", 140);
            btnSave.Height = 38;
            btnSave.Click += BtnSaveResult_Click;
            cardResult.Controls.Add(btnSave);
            _flow.Controls.Add(cardResult);

            // ── Footer nav ───────────────────────────────────────────────
            var footer = AddFooter("← Back", "Application", "Confirm & Proceed to Requirements →", "Requirements");
            footer.Tag = "footer";
            _flow.Controls.Add(footer);

            // ── Trigger layout on show + resize ──────────────────────────
            VisibleChanged += (s, e) => { if (Visible) { RefreshExamFeeDisplay(); DoLayout(); } };
            _scroll.Resize  += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        /// <summary>
        /// Dynamically updates the exam fee stat display based on the current grade level.
        /// Flowchart: Grades 1-10 → Pay Exam Fee (₱150) | Kinder / SHS → No Exam Fee
        /// </summary>
        private void RefreshExamFeeDisplay()
        {
            string grade = _main.CurrentGradeLevel ?? "";
            bool isExamFree = grade == "Kindergarten" ||
                              grade == "Grade 11 (SHS)" ||
                              grade == "Grade 12 (SHS)";

            if (_lblStatGradeValue != null)
                _lblStatGradeValue.Text = string.IsNullOrEmpty(grade) ? "—" : grade;

            if (_lblStatFeeValue != null)
            {
                _lblStatFeeValue.Text      = isExamFree ? "FREE" : "₱150";
                _lblStatFeeValue.ForeColor = isExamFree ? Palette.Success : Palette.Maroon;
            }
            if (_lblStatFeeLabel != null)
            {
                _lblStatFeeLabel.Text = isExamFree
                    ? "Kinder / SHS — No Exam Fee"
                    : "Exam Fee (Grades 1–10) — Pay at Cashier";
            }

            // Update exam step row 2 description based on fee
            if (_dgvSteps != null && _dgvSteps.Rows.Count > 1)
            {
                _dgvSteps.Rows[1].Cells["Desc"].Value = isExamFree
                    ? "No Exam Fee required (Kinder / SHS)"
                    : "Pay Entrance Exam Fee at Cashier (₱150 for Grades 1-10)";
                _dgvSteps.Rows[1].Cells["Status"].Value = isExamFree ? "✔ FREE" : "⏳ Pending";
                _dgvSteps.Rows[1].DefaultCellStyle.ForeColor = isExamFree ? Palette.Success : Palette.Warning;
            }

            // Show/hide proceed button based on exam result
            if (_btnProceed != null)
            {
                _btnProceed.Visible = _main.ExamPassed != false;
            }
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            Panel alert = null;
            Panel statRow = null;
            Panel cardSteps = null;
            Panel cardResult = null;
            Panel footer = null;

            foreach (Control c in _flow.Controls)
            {
                if (c is Panel p)
                {
                    if (p.Tag as string == "alert") alert = p;
                    else if (p.Tag as string == "statRow") statRow = p;
                    else if (p.Tag as string == "cardSteps") cardSteps = p;
                    else if (p.Tag as string == "cardResult") cardResult = p;
                    else if (p.Tag as string == "footer") footer = p;
                }
            }

            // Layout Stat Row
            if (statRow != null)
            {
                int cardW = (statRow.Width - 16 * 2) / 3;
                if (cardW > 0)
                {
                    int idx = 0;
                    foreach (Control c in statRow.Controls)
                    {
                        if (c is Panel card)
                        {
                            card.SetBounds(idx * (cardW + 16), 0, cardW, statRow.Height);
                            foreach (Control sub in card.Controls)
                            {
                                if (sub is Label lbl)
                                {
                                    lbl.Width = card.Width - 28;
                                }
                            }
                            idx++;
                        }
                    }
                }
            }

            // Layout Card Result fields responsively
            if (cardResult != null)
            {
                int pad = 24;
                int gap = 16;
                int inner = cardResult.Width - pad * 2;
                int col3 = (inner - gap * 2) / 3;

                _dtpExamDate.SetBounds(pad, 70, col3, 36);
                _txtRawScore.SetBounds(pad + col3 + gap, 70, col3, 36);
                _cboResult.SetBounds(pad + (col3 + gap) * 2, 70, col3, 36);

                _txtRemarks.SetBounds(pad, 126, inner, 44);

                Label lblDate = null, lblScore = null, lblResult = null, lblRemarks = null;
                foreach (Control c in cardResult.Controls)
                {
                    if (c is Label lbl)
                    {
                        if (lbl.Text == "Exam Date") lblDate = lbl;
                        else if (lbl.Text == "Raw Score") lblScore = lbl;
                        else if (lbl.Text == "Result") lblResult = lbl;
                        else if (lbl.Text == "Remarks / Notes") lblRemarks = lbl;
                    }
                }

                if (lblDate != null) lblDate.SetBounds(pad, 50, col3, 18);
                if (lblScore != null) lblScore.SetBounds(pad + col3 + gap, 50, col3, 18);
                if (lblResult != null) lblResult.SetBounds(pad + (col3 + gap) * 2, 50, col3, 18);
                if (lblRemarks != null) lblRemarks.SetBounds(pad, 106, inner, 18);

                foreach (Control c in cardResult.Controls)
                {
                    if (c is Button btn && btn.Text.Contains("Save"))
                    {
                        btn.SetBounds(cardResult.Width - btn.Width - pad, 180, btn.Width, 38);
                    }
                }
                _lblStatusBadge.Top = 185;
                _lblStatusBadge.Left = pad;
            }

            // Re-align footer buttons
            if (footer != null)
            {
                foreach (Control c in footer.Controls)
                {
                    if (c is Button btn)
                    {
                        if (btn.BackColor == Palette.Maroon) // Next button
                        {
                            btn.Left = footer.Width - btn.Width - 12;
                        }
                    }
                }
            }
        }

        private Panel AddStatRow()
        {
            var pnl = new Panel
            {
                Height = 72,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 16)
            };

            // Card 1: Grade level (dynamic)
            _lblStatGradeValue = AddStatCard(pnl, 0, "—", "Applying for Level", Palette.Info);

            // Card 2: Exam fee (dynamic — updates based on grade level)
            var feeCard = new Panel { Left = 220, Top = 0, Width = 200, Height = 68, BackColor = Palette.Surface };
            feeCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, feeCard.Width - 1, feeCard.Height - 1);
            };
            _lblStatFeeValue = new Label { Text = "₱150", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Palette.Maroon, BackColor = Color.Transparent, AutoSize = true, Left = 14, Top = 10 };
            _lblStatFeeLabel = new Label { Text = "Exam Fee (Grades 1–10)", Font = Palette.FontTiny, ForeColor = Palette.TextMuted, BackColor = Color.Transparent, AutoSize = true, Left = 14, Top = 40 };
            feeCard.Controls.Add(_lblStatFeeValue);
            feeCard.Controls.Add(_lblStatFeeLabel);
            pnl.Controls.Add(feeCard);

            // Card 3: Status
            AddStatCard(pnl, 440, "⏳", "Exam Status", Palette.Warning);

            return pnl;
        }

        private Label AddStatCard(Panel parent, int left, string value, string label, Color valueColor)
        {
            var p = new Panel { Left = left, Top = 0, Width = 200, Height = 68, BackColor = Palette.Surface };
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            var val = new Label { Text = value, Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = valueColor, BackColor = Color.Transparent, AutoSize = true, Left = 14, Top = 10 };
            var lbl = new Label { Text = label, Font = Palette.FontTiny, ForeColor = Palette.TextMuted, BackColor = Color.Transparent, AutoSize = true, Left = 14, Top = 40 };
            p.Controls.Add(val);
            p.Controls.Add(lbl);
            parent.Controls.Add(p);
            return val;  // Return value label for dynamic updates
        }

        private void BtnSaveResult_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment found. Please complete the Application step first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_cboResult.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a result status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal score = 0;
            decimal.TryParse(UIHelper.GetText(_txtRawScore), out score);

            try
            {
                string resultStr = _cboResult.SelectedItem.ToString();
                bool passed = resultStr == "PASSED";

                EnrollmentDAL.SaveTestingResult(
                    _main.CurrentEnrollmentId.Value,
                    score, score, score,
                    resultStr,
                    _txtRemarks.Text.Trim());

                string status = passed ? "For Requirements" : "Rejected";
                EnrollmentDAL.UpdateEnrollmentStep(
                    _main.CurrentEnrollmentId.Value,
                    passed ? 3 : 2,
                    status);

                // ── Update flowchart state ────────────────────────────────
                _main.ExamPassed  = passed;
                _main.TestingDone = passed;

                // Update UI badges
                _lblStatusBadge.Text      = passed ? "✔  PASSED" : "✕  FAILED";
                _lblStatusBadge.BackColor = passed ? Palette.BadgeSuccessBg : Palette.BadgeDangerBg;
                _lblStatusBadge.ForeColor = passed ? Palette.Success : Palette.Danger;

                if (passed)
                {
                    // Flowchart: PASSED → Submit Requirements
                    MessageBox.Show(
                        "Exam Result: PASSED! ✔\n\nProceeding to Stage 3 — Submission of Requirements.",
                        "Exam Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _main.ShowPanel("Requirements");
                }
                else
                {
                    // Flowchart: FAILED → END
                    // Hide the proceed button — process ends here
                    if (_btnProceed != null)
                        _btnProceed.Visible = false;

                    MessageBox.Show(
                        "Exam Result: FAILED ✕\n\n" +
                        "As per the enrollment process flowchart, the application has ended.\n\n" +
                        "The student did not pass the entrance examination.",
                        "Enrollment Ended", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel BuildCard(string title, int height)
        {
            var card = new Panel
            {
                Height    = height,
                BackColor = Palette.Surface,
                Margin    = new Padding(0, 0, 0, 16)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            var ttl = new Label
            {
                Text = title, Font = Palette.FontBold, ForeColor = Palette.TextPrimary,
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
            return card;
        }

        private static void AddFieldLabel(Panel card, string text, int x, int y)
        {
            var lbl = UIHelper.MakeFieldLabel(text);
            lbl.Left = x + 12; lbl.Top = y;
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

            _btnProceed = UIHelper.MakePrimaryBtn(nextText, 300);
            _btnProceed.Height = 38; _btnProceed.Top = 9;
            _btnProceed.Click += (s, e) =>
            {
                // Flowchart: Can only proceed if exam was PASSED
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
                _main.ShowPanel(nextScreen);
            };

            footer.Controls.Add(btnBack);
            footer.Controls.Add(_btnProceed);
            return footer;
        }
    }
}
