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
    public partial class ApplicationForm : Form
    {
        private readonly MainForm _main;

        private const int INPUT_H  = 36;
        private const int LBL_H    = 18;
        private const int ROW_GAP  = 16;
        private const int CARD_PAD = 24;
        private const int CARD_GAP = 14;
        private const int COL_GAP  = 16;

        // Row Y positions inside each card (constant layout)
        private const int TITLE_H  = 44;   // card title strip height
        private const int ROW1_LBL = TITLE_H + 10;
        private const int ROW1_INP = ROW1_LBL + LBL_H + 4;
        private const int ROW2_LBL = ROW1_INP + INPUT_H + ROW_GAP;
        private const int ROW2_INP = ROW2_LBL + LBL_H + 4;
        private const int CARD_H   = ROW2_INP + INPUT_H + CARD_PAD;

        public ApplicationForm(MainForm main)
        {
            _main = main;
            InitializeComponent();
            ApplyThemeAndBehaviors();
        }

        private void ApplyThemeAndBehaviors()
        {
            // Core background color
            this.BackColor = Palette.Background;
            scroll.BackColor = Palette.Background;
            flow.BackColor = Color.Transparent;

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
                    bool active = i == 0;
                    float r = 14f;

                    // Connector line
                    if (i < steps.Length - 1)
                    {
                        using (var p = new Pen(Palette.Border, 1.5f))
                            g.DrawLine(p, cx + r + 3, cy, cx + colW - r - 3, cy);
                    }

                    // Circle fill + border
                    Color bg = active ? Palette.Maroon : Color.White;
                    Color fg = active ? Color.White : Palette.TextMuted;
                    Color brd = active ? Palette.Maroon : Palette.Border;
                    using (var b = new SolidBrush(bg)) g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
                    using (var p = new Pen(brd, active ? 2f : 1.5f)) g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);

                    // Number
                    using (var f = new Font("Segoe UI", 8.5f, active ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString((i + 1).ToString(), f, b, new RectangleF(cx - r, cy - r, r * 2, r * 2), sf);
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

            // Card 1 styling
            SetupCard(card1, "Personal Information");
            SetupLabel(lblLastName, "Last Name *");
            SetupLabel(lblFirstName, "First Name *");
            SetupLabel(lblMiddleName, "Middle Name");
            SetupTextBox(_txtLastName, "Dela Cruz");
            SetupTextBox(_txtFirstName, "Juan");
            SetupTextBox(_txtMiddleName, "Santos");
            SetupLabel(lblDOB, "Date of Birth *");
            SetupDatePicker(_dtpDOB);
            SetupLabel(lblGender, "Gender *");
            SetupComboBox(_cboGender, new[] { "— Select —", "Male", "Female", "Other" });
            SetupLabel(lblLRN, "LRN (if existing)");
            SetupTextBox(_txtLRN, "12-digit LRN");

            // Card 2 styling
            SetupCard(card2, "Enrollment Details");
            SetupLabel(lblGradeLevel, "Grade Level Applying *");
            SetupComboBox(_cboGradeLevel, new[] {
                "— Select —", "Kindergarten", "Grade 1", "Grade 2", "Grade 3", "Grade 4",
                "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10",
                "Grade 11 (SHS)", "Grade 12 (SHS)"
            });
            SetupLabel(lblStrand, "Strand / Track (SHS)");
            SetupComboBox(_cboStrand, new[] { "— N/A —", "ABM", "HUMSS", "STEM", "TVL" });
            SetupLabel(lblStudentType, "Student Type *");
            SetupComboBox(_cboStudentType, new[] { "New Student", "Old Student", "Transferee" });
            SetupLabel(lblPreviousSchool, "Previous School");
            lblPreviousSchool.Tag = "prev";
            SetupTextBox(_txtPreviousSchool, "Name of previous school");
            SetupLabel(lblLastYearLevel, "Last Grade / Year Completed");
            lblLastYearLevel.Tag = "last";
            SetupTextBox(_txtLastYearLevel, "e.g. Grade 6");

            // Card 3 styling
            SetupCard(card3, "Guardian & Contact Information");
            SetupLabel(lblGuardian, "Parent / Guardian Name *");
            SetupTextBox(_txtGuardian, "Full name");
            SetupLabel(lblContact, "Contact Number *");
            SetupTextBox(_txtContact, "09XX-XXX-XXXX");
            SetupLabel(lblEmail, "Email Address");
            SetupTextBox(_txtEmail, "email@example.com");
            SetupLabel(lblAddress, "Home Address *");
            SetupTextBox(_txtAddress, "Street, Barangay, City/Municipality, Province");

            // Footer styling
            footer.BackColor = Palette.Surface;
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            // Buttons
            UIHelper.StyleOutlineBtn(btnBack);
            btnBack.Click += (s, e) => _main.ShowForm("Application"); // Or back to Login

            UIHelper.StylePrimaryBtn(btnSubmit);
            btnSubmit.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSubmit.Click += BtnSubmit_Click;

            // Layout triggers
            this.VisibleChanged += (s, e) => { if (this.Visible) DoLayout(); };
            scroll.Resize += (s, e) => DoLayout();
        }

        private void SetupCard(Panel card, string title)
        {
            card.BackColor = Palette.Surface;
            card.Height = CARD_H;

            // Draw card border and title line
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
                    g.DrawLine(pen, 0, TITLE_H - 1, card.Width, TITLE_H - 1);
                }
                using (var br = new SolidBrush(Palette.Maroon))
                    g.FillRectangle(br, 0, 8, 3, 20);
            };

            // Add programmatic title label inside card paint
            var ttl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Palette.TextPrimary,
                Left = CARD_PAD,
                Top = 0,
                Height = TITLE_H,
                Width = 400,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            card.Controls.Add(ttl);
        }

        private void SetupLabel(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 8f);
            lbl.ForeColor = Palette.TextMuted;
            lbl.BackColor = Color.Transparent;
            lbl.Height = LBL_H;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private void SetupTextBox(TextBox tb, string ph)
        {
            UIHelper.StyleTextBox(tb, ph);
            tb.Height = INPUT_H;
        }

        private void SetupDatePicker(DateTimePicker dtp)
        {
            UIHelper.StyleDatePicker(dtp);
            dtp.Height = INPUT_H;
        }

        private void SetupComboBox(ComboBox cbo, string[] items)
        {
            UIHelper.StyleComboBox(cbo, items);
            cbo.Height = INPUT_H;
        }

        private void DoLayout()
        {
            int avail = scroll.ClientSize.Width - scroll.Padding.Horizontal;
            if (avail <= 10) return;

            flow.Width = avail;
            foreach (Control c in flow.Controls) c.Width = avail;

            int inner = avail - CARD_PAD * 2;
            int col3 = (inner - COL_GAP * 2) / 3;
            int prev60 = (int)((inner - COL_GAP) * 0.60);
            int last40 = inner - COL_GAP - prev60;

            // ── Layout Card 1 ──
            Place(card1, _txtLastName, 0, col3);
            Place(card1, _txtFirstName, 1, col3);
            Place(card1, _txtMiddleName, 2, col3);
            Place(card1, _dtpDOB, 0, col3, ROW2_INP);
            Place(card1, _cboGender, 1, col3, ROW2_INP);
            Place(card1, _txtLRN, 2, col3, ROW2_INP);
            LayoutLabels3(card1, col3, inner);

            // ── Layout Card 2 ──
            Place(card2, _cboGradeLevel, 0, col3);
            Place(card2, _cboStrand, 1, col3);
            Place(card2, _cboStudentType, 2, col3);

            // Previous School / Last Grade tags
            foreach (Control c in card2.Controls)
            {
                if (c.Tag is string t)
                {
                    if (t == "prev") { c.SetBounds(CARD_PAD, ROW2_LBL, prev60, LBL_H); }
                    if (t == "last") { c.SetBounds(CARD_PAD + prev60 + COL_GAP, ROW2_LBL, last40, LBL_H); }
                }
            }
            Place2(_txtPreviousSchool, CARD_PAD, ROW2_INP, prev60);
            Place2(_txtLastYearLevel, CARD_PAD + prev60 + COL_GAP, ROW2_INP, last40);
            LayoutLabels3(card2, col3, inner, skipRow2: true);

            // ── Layout Card 3 ──
            Place(card3, _txtGuardian, 0, col3);
            Place(card3, _txtContact, 1, col3);
            Place(card3, _txtEmail, 2, col3);
            Place2(_txtAddress, CARD_PAD, ROW2_INP, inner);
            LayoutLabels3(card3, col3, inner);

            // ── Layout Footer ──
            btnSubmit.Left = footer.Width - btnSubmit.Width;
        }

        private void Place(Panel card, Control ctrl, int col, int colW, int row = ROW1_INP)
        {
            if (ctrl == null) return;
            ctrl.SetBounds(CARD_PAD + col * (colW + COL_GAP), row, colW, INPUT_H);
        }

        private void Place2(Control ctrl, int x, int y, int w)
        {
            if (ctrl == null) return;
            ctrl.SetBounds(x, y, w, INPUT_H);
        }

        private static void LayoutLabels3(Panel card, int col3, int inner, bool skipRow2 = false)
        {
            var row1 = new List<Label>();
            var row2 = new List<Label>();

            foreach (Control c in card.Controls)
            {
                if (c is Label lbl && lbl.Font.Size <= 8.5f && lbl.Tag == null && lbl.Text != "Personal Information" && lbl.Text != "Enrollment Details" && lbl.Text != "Guardian & Contact Information")
                {
                    if (lbl.Top <= ROW1_LBL + 2) row1.Add(lbl);
                    else row2.Add(lbl);
                }
            }

            row1.Sort((a, b) => a.Left.CompareTo(b.Left));
            for (int i = 0; i < row1.Count && i < 3; i++)
                row1[i].SetBounds(CARD_PAD + i * (col3 + COL_GAP), ROW1_LBL, col3, LBL_H);

            if (!skipRow2)
            {
                row2.Sort((a, b) => a.Left.CompareTo(b.Left));
                for (int i = 0; i < row2.Count && i < 3; i++)
                    row2[i].SetBounds(CARD_PAD + i * (col3 + COL_GAP), ROW2_LBL, col3, LBL_H);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UIHelper.GetText(_txtLastName)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtFirstName)) ||
                _cboGender.SelectedIndex < 1 ||
                _cboGradeLevel.SelectedIndex < 1 ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtGuardian)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtContact)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtAddress)))
            {
                MessageBox.Show("Please fill in all required fields (marked with *).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string studentType = _cboStudentType.SelectedItem.ToString();
                string gradeLevel = _cboGradeLevel.SelectedItem.ToString();

                var student = new Student
                {
                    LastName = UIHelper.GetText(_txtLastName),
                    FirstName = UIHelper.GetText(_txtFirstName),
                    MiddleName = UIHelper.GetText(_txtMiddleName),
                    DateOfBirth = _dtpDOB.Value,
                    Gender = _cboGender.SelectedItem.ToString(),
                    LRN = UIHelper.GetText(_txtLRN),
                    StudentType = studentType,
                    PreviousSchool = UIHelper.GetText(_txtPreviousSchool),
                    LastYearLevel = UIHelper.GetText(_txtLastYearLevel),
                    GuardianName = UIHelper.GetText(_txtGuardian),
                    ContactNumber = UIHelper.GetText(_txtContact),
                    EmailAddress = UIHelper.GetText(_txtEmail),
                    HomeAddress = UIHelper.GetText(_txtAddress)
                };

                int studentId = StudentDAL.InsertStudent(student);
                _main.CurrentStudentId = studentId;

                var enroll = new Enrollment
                {
                    StudentId = studentId,
                    SyId = 1,
                    GradeLevel = gradeLevel,
                    Strand = _cboStrand.SelectedIndex > 0 ? _cboStrand.SelectedItem.ToString() : null,
                    EnrollmentType = studentType
                };
                int enrollId = EnrollmentDAL.CreateEnrollment(enroll);
                _main.CurrentEnrollmentId = enrollId;

                // ── Set flowchart state ──────────────────────────────────
                _main.CurrentStudentType = studentType;
                _main.CurrentGradeLevel = gradeLevel;
                _main.ApplicationDone = true;
                _main.ExamPassed = null;  // reset exam state

                // ── Flowchart routing ────────────────────────────────────
                bool isOldStudent = studentType == "Old Student";

                if (isOldStudent)
                {
                    _main.TestingDone = true;  // mark testing as skipped
                    _main.ExamPassed = true;   // bypass exam requirement

                    EnrollmentDAL.UpdateEnrollmentStep(enrollId, 3, "For Requirements");

                    MessageBox.Show(
                        string.Format(
                            "Application submitted!\n\nStudent ID: {0}\nEnrollment ID: {1}\n\n" +
                            "As an Old Student, you will skip the Entrance Exam.\n" +
                            "Proceeding to Stage 3 — Submission of Requirements.\n" +
                            "(Old Students: Submit Letter A only)",
                            studentId, enrollId),
                        "Application Submitted — Old Student", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _main.ShowForm("Requirements");
                }
                else
                {
                    EnrollmentDAL.UpdateEnrollmentStep(enrollId, 2, "For Testing");

                    bool isExamFree = gradeLevel == "Kindergarten" ||
                                     gradeLevel == "Grade 11 (SHS)" ||
                                     gradeLevel == "Grade 12 (SHS)";

                    string feeInfo = isExamFree
                        ? "Exam Fee: FREE (Kinder / SHS)"
                        : "Exam Fee: ₱150 (Grades 1–10) — Pay at Cashier";

                    MessageBox.Show(
                        string.Format(
                            "Application submitted!\n\nStudent ID: {0}\nEnrollment ID: {1}\n\n" +
                            "Proceeding to Stage 2 — Testing & Evaluation.\n{2}",
                            studentId, enrollId, feeInfo),
                        "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _main.ShowForm("Testing");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving application: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void stepBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void scroll_Paint(object sender, PaintEventArgs e)
        {

        }

        private void stepProgress_Click(object sender, EventArgs e)
        {

        }

        private void stepProgress_Click_1(object sender, EventArgs e)
        {

        }
    }
}
