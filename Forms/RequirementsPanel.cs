using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public class RequirementsPanel : Panel
    {
        private readonly MainForm _main;
        private FlowLayoutPanel _checklistLeft, _checklistRight;
        private TextBox _txtRegistrar;
        private DateTimePicker _dtpReceived;
        private readonly List<(int reqTypeId, CheckBox cb)> _checks = new List<(int, CheckBox)>();

        private Panel _scroll;
        private FlowLayoutPanel _flow;

        public RequirementsPanel(MainForm main)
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
            var stepBar = UIHelper.MakeStepBar(3);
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
                "Exam result: PASSED.  Please submit the required documents at the Registrar's Office.",
                AlertType.Success);
            alert.Tag = "alert";
            alert.Margin = new Padding(0, 0, 0, 16);
            _flow.Controls.Add(alert);

            // ── Two-column layout ─────────────────────────────────────────
            var colContainer = new Panel
            {
                Height    = 360,
                BackColor = Color.Transparent,
                Margin    = new Padding(0, 0, 0, 16)
            };
            colContainer.Tag = "colContainer";

            // Left card — Requirements Checklist
            var cardLeft = MakeChecklist("📋  Requirements Checklist",
                "Tap to mark as submitted. Old students: Letter A only.",
                out _checklistLeft, 360, 280);
            cardLeft.Left = 0; cardLeft.Top = 0; cardLeft.Width = 440;
            colContainer.Controls.Add(cardLeft);

            // Right card — Additional Documents
            var cardRight = MakeChecklist("📋  Additional Documents",
                "Tap to mark as submitted.",
                out _checklistRight, 360, 220);
            cardRight.Left = 450; cardRight.Top = 0; cardRight.Width = 440;
            colContainer.Controls.Add(cardRight);

            // Registrar section inside right card
            var sepLine = new Panel { Height = 1, BackColor = Palette.Border };
            cardRight.Controls.Add(sepLine);

            var lblRegTitle = new Label
            {
                Text = "Submitted by registrar:", Font = Palette.FontSmall,
                ForeColor = Palette.TextMuted, BackColor = Color.Transparent, AutoSize = true
            };
            cardRight.Controls.Add(lblRegTitle);

            var lblRegName = UIHelper.MakeFieldLabel("Registrar Name");
            var lblDate = UIHelper.MakeFieldLabel("Date Received");
            _txtRegistrar = UIHelper.MakeTextBox("Staff name");
            _dtpReceived = UIHelper.MakeDatePicker();

            cardRight.Controls.AddRange(new Control[] { lblRegName, _txtRegistrar, lblDate, _dtpReceived });

            colContainer.Resize += (s, e) =>
            {
                int half = (colContainer.Width - 10) / 2;
                cardLeft.Width  = half;
                cardRight.Left  = half + 10;
                cardRight.Width = half;

                // Position registrar elements inside cardRight
                int pad = 12;
                int gap = 16;
                int innerW = cardRight.Width - pad * 2;
                int halfW = (innerW - gap) / 2;

                sepLine.SetBounds(0, 280, cardRight.Width, 1);
                lblRegTitle.SetBounds(pad, 286, innerW, 16);

                lblRegName.SetBounds(pad, 306, halfW, 14);
                _txtRegistrar.SetBounds(pad, 320, halfW, 26);

                lblDate.SetBounds(pad + halfW + gap, 306, halfW, 14);
                _dtpReceived.SetBounds(pad + halfW + gap, 320, halfW, 26);
            };

            // Populate checklists with static items (will be refreshed from DB on ShowPanel)
            PopulateChecklist();

            _flow.Controls.Add(colContainer);

            // ── Footer ───────────────────────────────────────────────────
            var footer = AddFooter("← Back", "Testing", "Confirm & Proceed to Payment →", "Payment");
            footer.Tag = "footer";
            _flow.Controls.Add(footer);

            // ── Trigger layout on show + resize ──────────────────────────
            VisibleChanged += (s, e) => { if (Visible) { RefreshForStudentType(); DoLayout(); } };
            _scroll.Resize  += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        /// <summary>
        /// Flowchart: Old Students submit Letter A only.
        /// New Students / Transferees submit all requirements (A–J).
        /// </summary>
        private void RefreshForStudentType()
        {
            bool isOldStudent = _main.CurrentStudentType == "Old Student";

            // Update alert message
            foreach (Control c in _flow.Controls)
            {
                if (c is Panel p && p.Tag as string == "alert")
                {
                    // Find the label inside the alert panel and update text
                    foreach (Control ac in p.Controls)
                    {
                        if (ac is Label lbl && lbl.AutoSize)
                        {
                            lbl.Text = isOldStudent
                                ? "Old Student: You only need to submit Letter A — Report Card or SF9."
                                : "Exam result: PASSED.  Please submit the required documents at the Registrar's Office.";
                            break;
                        }
                    }
                }
            }

            // Show/hide checklist items based on student type
            // Old students: only Letter A (reqTypeId == 1)
            foreach (var (reqTypeId, cb) in _checks)
            {
                // Find the parent row panel
                var row = cb.Parent;
                if (row == null) continue;

                if (isOldStudent)
                {
                    // Only show Letter A (reqTypeId 1)
                    row.Visible = (reqTypeId == 1);
                }
                else
                {
                    // Show all requirements
                    row.Visible = true;
                }
            }
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            Panel colContainer = null;
            Panel footer = null;

            foreach (Control c in _flow.Controls)
            {
                if (c is Panel p)
                {
                    if (p.Tag as string == "colContainer") colContainer = p;
                    else if (p.Tag as string == "footer") footer = p;
                }
            }

            // Trigger colContainer layout
            if (colContainer != null)
            {
                colContainer.Width = avail;
            }

            // Align footer buttons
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

        private void PopulateChecklist()
        {
            // Left column (A-E)
            AddCheckItem(_checklistLeft, 1, "A. Report Card or SF9", "Original copy required", true);
            AddCheckItem(_checklistLeft, 2, "B. PSA / Birth Certificate", "Original copy", true);
            AddCheckItem(_checklistLeft, 3, "C. Certificate of Good Moral", "Character", true);
            AddCheckItem(_checklistLeft, 4, "D. Certificate of Completion", "For Grade 10 completers only", false);
            AddCheckItem(_checklistLeft, 5, "E. Photocopy of Diploma", "For Grade 6 only", false);

            // Right column (F-J)
            AddCheckItem(_checklistRight, 6, "F. Certification of Honors", "If applicable", false);
            AddCheckItem(_checklistRight, 7, "G. ESC Certificate", "Computer Generated, if ESC Grantee", false);
            AddCheckItem(_checklistRight, 8, "H. SHS Voucher Certificate", "If applicable", false);
            AddCheckItem(_checklistRight, 9, "I. Long Brown Envelope", "1 piece", true);
            AddCheckItem(_checklistRight, 10, "J. 2×2 ID Photos (×2)", "White background", true);
        }

        private void AddCheckItem(FlowLayoutPanel container, int reqTypeId, string title, string sub, bool required)
        {
            var row = new Panel
            {
                Width       = container.Width - 6,
                Height      = 48,
                BackColor   = Palette.Surface,
                Cursor      = Cursors.Hand,
                Margin      = new Padding(0, 0, 0, 6),
                Padding     = new Padding(8)
            };
            row.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, row.Width - 1, row.Height - 1);
            };

            var cb = new CheckBox
            {
                Left = 8, Top = 14, Width = 20, Height = 20
            };
            cb.CheckedChanged += (s, e) =>
            {
                row.BackColor = cb.Checked ? ColorTranslator.FromHtml("#F0FFF0") : Palette.Surface;
            };

            var lblTitle = new Label
            {
                Text = title, Font = Palette.FontBold,
                ForeColor = Palette.TextPrimary, BackColor = Color.Transparent,
                Left = 36, Top = 6, Width = 220, AutoSize = false
            };
            var lblSub = new Label
            {
                Text = sub, Font = Palette.FontTiny,
                ForeColor = Palette.TextMuted, BackColor = Color.Transparent,
                Left = 36, Top = 24, Width = 200, AutoSize = false
            };

            string badgeText = required ? "Required" : "Optional";
            Color badgeBg    = required ? Palette.BadgeDangerBg  : Palette.BadgePendingBg;
            Color badgeFg    = required ? Palette.Danger         : Palette.Warning;
            var badge = new Label
            {
                Text = badgeText, Font = Palette.FontTinyBold,
                BackColor = badgeBg, ForeColor = badgeFg,
                AutoSize = true, Padding = new Padding(4, 2, 4, 2),
                Left = row.Width - 80, Top = 14
            };
            row.Controls.AddRange(new Control[] { cb, lblTitle, lblSub, badge });
            row.Resize += (s, e) => badge.Left = row.Width - badge.PreferredWidth - 8;

            // Click whole row to toggle
            row.Click    += (s, e) => cb.Checked = !cb.Checked;
            lblTitle.Click += (s, e) => cb.Checked = !cb.Checked;
            lblSub.Click   += (s, e) => cb.Checked = !cb.Checked;

            _checks.Add((reqTypeId, cb));
            container.Controls.Add(row);
        }

        private Panel MakeChecklist(string title, string subtitle, out FlowLayoutPanel flow, int cardHeight, int flowHeight)
        {
            var card = new Panel
            {
                Height    = cardHeight,
                BackColor = Palette.Surface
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
            var sub = new Label
            {
                Text = subtitle, Font = Palette.FontTiny, ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent, Left = 12, Top = 40, AutoSize = true
            };

            var localFlow = new FlowLayoutPanel
            {
                Left = 8, Top = 56, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, AutoScroll = true, BackColor = Color.Transparent
            };
            localFlow.Width  = card.Width - 16;
            localFlow.Height = flowHeight;
            card.Resize += (s, e) =>
            {
                localFlow.Width = card.Width - 16;
                foreach (Control c in localFlow.Controls) c.Width = localFlow.Width - 6;
            };

            card.Controls.Add(ttl);
            card.Controls.Add(sub);
            card.Controls.Add(localFlow);
            flow = localFlow;
            return card;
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

            var btnNext = UIHelper.MakePrimaryBtn(nextText, 300);
            btnNext.Height = 38; btnNext.Top = 9;
            btnNext.Click += BtnConfirmRequirements_Click;

            footer.Controls.Add(btnBack);
            footer.Controls.Add(btnNext);
            return footer;
        }

        private void BtnConfirmRequirements_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                foreach (var (reqTypeId, cb) in _checks)
                {
                    // For old students, only update Letter A
                    if (_main.CurrentStudentType == "Old Student" && reqTypeId != 1)
                        continue;

                    EnrollmentDAL.UpdateRequirement(
                        _main.CurrentEnrollmentId.Value,
                        reqTypeId,
                        cb.Checked,
                        UIHelper.GetText(_txtRegistrar));
                }
                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value, 4, "For Payment");

                // ── Update flowchart state ────────────────────────────────
                _main.RequirementsDone = true;

                MessageBox.Show("Requirements saved. Proceeding to Payment.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _main.ShowPanel("Payment");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
