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
    public class ApplicationPanel : Panel
    {
        private readonly MainForm _main;

        private TextBox        _txtLastName, _txtFirstName, _txtMiddleName;
        private DateTimePicker _dtpDOB;
        private ComboBox       _cboGender;
        private TextBox        _txtLRN;

        private ComboBox _cboGradeLevel, _cboStrand, _cboStudentType;
        private TextBox  _txtPreviousSchool, _txtLastYearLevel;

        private TextBox _txtGuardian, _txtContact, _txtEmail, _txtAddress;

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

        public ApplicationPanel(MainForm main)
        {
            _main      = main;
            BackColor  = Palette.Background;
            AutoScroll = false;
            Padding    = new Padding(0);
            Build();
        }

        private void Build()
        {
            // ── Step bar ─────────────────────────────────────────────────
            var stepBar = BuildStepBar();
            stepBar.Dock   = DockStyle.Top;
            stepBar.Height = 72;
            Controls.Add(stepBar);

            // ── Scroll wrapper ────────────────────────────────────────────
            var scroll = new Panel
            {
                Dock       = DockStyle.Fill,
                BackColor  = Palette.Background,
                AutoScroll = true,
                Padding    = new Padding(32, 20, 32, 20)
            };
            Controls.Add(scroll);

            // ── FlowLayout ────────────────────────────────────────────────
            var flow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoSize      = true,
                AutoSizeMode  = AutoSizeMode.GrowAndShrink,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0)
            };
            scroll.Controls.Add(flow);

            scroll.Resize += (s, e) =>
            {
                int w = scroll.ClientSize.Width - scroll.Padding.Horizontal;
                flow.Width = w;
                foreach (Control c in flow.Controls) c.Width = w;
            };

            // ── Card 1 — Personal Information ────────────────────────────
            var card1 = NewCard(flow, "Personal Information");

            AddLbl(card1, "Last Name *",        0, ROW1_LBL);
            AddLbl(card1, "First Name *",        1, ROW1_LBL);
            AddLbl(card1, "Middle Name",         2, ROW1_LBL);
            _txtLastName   = AddBox(card1, "Dela Cruz",  0, ROW1_INP);
            _txtFirstName  = AddBox(card1, "Juan",       1, ROW1_INP);
            _txtMiddleName = AddBox(card1, "Santos",     2, ROW1_INP);

            AddLbl(card1, "Date of Birth *",    0, ROW2_LBL);
            AddLbl(card1, "Gender *",           1, ROW2_LBL);
            AddLbl(card1, "LRN (if existing)",  2, ROW2_LBL);
            _dtpDOB    = NewDTP();   card1.Controls.Add(_dtpDOB);
            _cboGender = NewCbo(new[] { "— Select —","Male","Female","Other" }); card1.Controls.Add(_cboGender);
            _txtLRN    = AddBox(card1, "12-digit LRN", 2, ROW2_INP);

            card1.Height = CARD_H;

            // ── Card 2 — Enrollment Details ──────────────────────────────
            var card2 = NewCard(flow, "Enrollment Details");

            AddLbl(card2, "Grade Level Applying *", 0, ROW1_LBL);
            AddLbl(card2, "Strand / Track (SHS)",   1, ROW1_LBL);
            AddLbl(card2, "Student Type *",          2, ROW1_LBL);
            _cboGradeLevel = NewCbo(new[] {
                "— Select —","Kindergarten","Grade 1","Grade 2","Grade 3","Grade 4",
                "Grade 5","Grade 6","Grade 7","Grade 8","Grade 9","Grade 10",
                "Grade 11 (SHS)","Grade 12 (SHS)" });
            card2.Controls.Add(_cboGradeLevel);
            _cboStrand = NewCbo(new[] { "— N/A —","ABM","HUMSS","STEM","TVL" });
            card2.Controls.Add(_cboStrand);
            _cboStudentType = NewCbo(new[] { "New Student","Old Student","Transferee" });
            card2.Controls.Add(_cboStudentType);

            // Row 2: Previous School (60%) | Last Grade (40%) — use tag to mark split
            var lblPrev = NewLbl("Previous School");   lblPrev.Tag = "prev"; card2.Controls.Add(lblPrev);
            var lblLast = NewLbl("Last Grade / Year Completed"); lblLast.Tag = "last"; card2.Controls.Add(lblLast);
            _txtPreviousSchool = NewTb("Name of previous school"); card2.Controls.Add(_txtPreviousSchool);
            _txtLastYearLevel  = NewTb("e.g. Grade 6");            card2.Controls.Add(_txtLastYearLevel);

            card2.Height = CARD_H;

            // ── Card 3 — Guardian & Contact ──────────────────────────────
            var card3 = NewCard(flow, "Guardian & Contact Information");

            AddLbl(card3, "Parent / Guardian Name *", 0, ROW1_LBL);
            AddLbl(card3, "Contact Number *",          1, ROW1_LBL);
            AddLbl(card3, "Email Address",             2, ROW1_LBL);
            _txtGuardian = AddBox(card3, "Full name",          0, ROW1_INP);
            _txtContact  = AddBox(card3, "09XX-XXX-XXXX",      1, ROW1_INP);
            _txtEmail    = AddBox(card3, "email@example.com",  2, ROW1_INP);

            AddLbl(card3, "Home Address *", 0, ROW2_LBL);
            _txtAddress = NewTb("Street, Barangay, City/Municipality, Province");
            card3.Controls.Add(_txtAddress);

            card3.Height = CARD_H;

            // ── Footer ───────────────────────────────────────────────────
            var footer = new Panel
            {
                BackColor = Palette.Surface,
                Height    = 62,
                Margin    = new Padding(0, 8, 0, 0)
            };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            var btnBack = UIHelper.MakeOutlineBtn("Back", 90);
            btnBack.Height = 38; btnBack.Top = 12; btnBack.Left = 0;
            footer.Controls.Add(btnBack);

            var btnSubmit = UIHelper.MakePrimaryBtn("Submit to Guidance Counselor", 262);
            btnSubmit.Height = 38; btnSubmit.Top = 12;
            btnSubmit.Font   = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSubmit.Click += BtnSubmit_Click;
            footer.Resize += (s, e) => btnSubmit.Left = footer.Width - btnSubmit.Width;
            footer.Controls.Add(btnSubmit);

            flow.Controls.Add(footer);

            // ── Trigger layout on show + resize ──────────────────────────
            VisibleChanged += (s, e) => { if (Visible) DoLayout(); };
            scroll.Resize  += (s, e) => DoLayout();
        }

        // ─────────────────────────────────────────────────────────────────
        //  Layout pass — called on every resize
        // ─────────────────────────────────────────────────────────────────
        private void DoLayout()
        {
            Panel scroll = null;
            FlowLayoutPanel flow = null;

            foreach (Control c in Controls)
                if (c is Panel p && c.Dock == DockStyle.Fill) { scroll = p; break; }
            if (scroll == null) return;

            foreach (Control c in scroll.Controls)
                if (c is FlowLayoutPanel f) { flow = f; break; }
            if (flow == null) return;

            int avail = flow.Width;
            if (avail <= 10) return;

            int inner  = avail - CARD_PAD * 2;
            int col3   = (inner - COL_GAP * 2) / 3;
            int prev60 = (int)((inner - COL_GAP) * 0.60);
            int last40 = inner - COL_GAP - prev60;

            // Collect cards in order
            var cards = new List<Panel>();
            foreach (Control c in flow.Controls)
                if (c is Panel p) cards.Add(p);
            if (cards.Count < 4) return;

            Panel card1  = cards[0];
            Panel card2  = cards[1];
            Panel card3  = cards[2];
            Panel footer = cards[3];

            // ── Card 1 ──────────────────────────────────────────────────
            Place(card1, _txtLastName,   0, col3);
            Place(card1, _txtFirstName,  1, col3);
            Place(card1, _txtMiddleName, 2, col3);
            Place(card1, _dtpDOB,        0, col3, ROW2_INP);
            Place(card1, _cboGender,     1, col3, ROW2_INP);
            Place(card1, _txtLRN,        2, col3, ROW2_INP);
            LayoutLabels3(card1, col3, inner);

            // ── Card 2 ──────────────────────────────────────────────────
            Place(card2, _cboGradeLevel,  0, col3);
            Place(card2, _cboStrand,      1, col3);
            Place(card2, _cboStudentType, 2, col3);

            // Previous School / Last Grade — tagged controls
            foreach (Control c in card2.Controls)
            {
                if (c.Tag is string t)
                {
                    if (t == "prev") { c.SetBounds(CARD_PAD, ROW2_LBL, prev60, LBL_H); }
                    if (t == "last") { c.SetBounds(CARD_PAD + prev60 + COL_GAP, ROW2_LBL, last40, LBL_H); }
                }
            }
            Place2(card2, _txtPreviousSchool, CARD_PAD,                    ROW2_INP, prev60);
            Place2(card2, _txtLastYearLevel,  CARD_PAD + prev60 + COL_GAP, ROW2_INP, last40);

            // Reposition row-1 labels for card2
            LayoutLabels3(card2, col3, inner, skipRow2: true);

            // ── Card 3 ──────────────────────────────────────────────────
            Place(card3, _txtGuardian, 0, col3);
            Place(card3, _txtContact,  1, col3);
            Place(card3, _txtEmail,    2, col3);
            Place2(card3, _txtAddress, CARD_PAD, ROW2_INP, inner);
            LayoutLabels3(card3, col3, inner);

            // ── Footer ──────────────────────────────────────────────────
            foreach (Control c in footer.Controls)
                if (c is Button btn && btn.BackColor == Palette.Maroon)
                    btn.Left = footer.Width - btn.Width;
        }

        // ── Place a control in a 3-col grid slot ──────────────────────────
        private void Place(Panel card, Control ctrl, int col, int colW, int row = ROW1_INP)
        {
            if (ctrl == null) return;
            ctrl.SetBounds(CARD_PAD + col * (colW + COL_GAP), row, colW, INPUT_H);
        }

        private static void Place2(Panel card, Control ctrl, int x, int y, int w)
        {
            if (ctrl == null) return;
            ctrl.SetBounds(x, y, w, INPUT_H);
        }

        // ── Reposition small field labels in a card ───────────────────────
        private static void LayoutLabels3(Panel card, int col3, int inner, bool skipRow2 = false)
        {
            var row1 = new List<Label>();
            var row2 = new List<Label>();

            foreach (Control c in card.Controls)
            {
                if (c is Label lbl && lbl.Font.Size <= 8.5f && lbl.Tag == null)
                {
                    if (lbl.Top <= ROW1_LBL + 2) row1.Add(lbl);
                    else                          row2.Add(lbl);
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

        // ── Factory helpers ───────────────────────────────────────────────
        private static Panel NewCard(FlowLayoutPanel flow, string title)
        {
            var card = new Panel
            {
                BackColor = Palette.Surface,
                Margin    = new Padding(0, 0, 0, CARD_GAP),
                Height    = CARD_H
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Title
            var lbl = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Palette.TextPrimary,
                Left      = CARD_PAD, Top = 0,
                Height    = TITLE_H,
                Width     = 600, AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            card.Controls.Add(lbl);

            // Separator line
            var sep = new Panel { Left = 0, Top = TITLE_H - 1, Height = 1, BackColor = Palette.Border };
            sep.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            card.Resize += (s, e) => sep.Width = card.Width;
            sep.Width = 600;
            card.Controls.Add(sep);

            flow.Controls.Add(card);
            return card;
        }

        private static void AddLbl(Panel card, string text, int col, int y)
            => card.Controls.Add(NewLbl(text, col * 200 + CARD_PAD, y));

        private static Label NewLbl(string text, int x = CARD_PAD, int y = 0)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Left = x, Top = y,
                Width = 200, Height = LBL_H,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        private static TextBox AddBox(Panel card, string ph, int col, int y)
        {
            var tb = NewTb(ph);
            tb.SetBounds(CARD_PAD + col * 200, y, 200, INPUT_H);
            card.Controls.Add(tb);
            return tb;
        }

        private static TextBox NewTb(string ph)
        {
            var tb = UIHelper.MakeTextBox(ph);
            tb.Height = INPUT_H;
            return tb;
        }

        private static DateTimePicker NewDTP()
        {
            var d = UIHelper.MakeDatePicker();
            d.Height = INPUT_H;
            return d;
        }

        private static ComboBox NewCbo(string[] items)
        {
            var c = UIHelper.MakeComboBox(items);
            c.Height = INPUT_H;
            return c;
        }

        // ── Step bar ─────────────────────────────────────────────────────
        private static Panel BuildStepBar()
        {
            string[] steps = { "Application","Testing","Requirements","Payment","Uniform & ID" };
            var bar = new Panel { BackColor = Palette.Surface };
            bar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                float colW = bar.Width / (float)steps.Length;
                for (int i = 0; i < steps.Length; i++)
                {
                    float cx = colW * i + colW / 2f;
                    float cy = bar.Height / 2f - 10;
                    bool  active = i == 0;
                    float r = 14f;

                    // Connector line
                    if (i < steps.Length - 1)
                    {
                        using (var p = new Pen(Palette.Border, 1.5f))
                            g.DrawLine(p, cx + r + 3, cy, cx + colW - r - 3, cy);
                    }

                    // Circle fill + border
                    Color bg  = active ? Palette.Maroon : Color.White;
                    Color fg  = active ? Color.White    : Palette.TextMuted;
                    Color brd = active ? Palette.Maroon : Palette.Border;
                    using (var b = new SolidBrush(bg))       g.FillEllipse(b, cx-r, cy-r, r*2, r*2);
                    using (var p = new Pen(brd, active?2f:1.5f)) g.DrawEllipse(p, cx-r, cy-r, r*2, r*2);

                    // Number
                    using (var f = new Font("Segoe UI", 8.5f, active ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString((i+1).ToString(), f, b, new RectangleF(cx-r, cy-r, r*2, r*2), sf);
                    }

                    // Step label
                    using (var f = new Font("Segoe UI", 7.5f, active ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(active ? Palette.Maroon : Palette.TextMuted))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(steps[i], f, b, new RectangleF(cx-55, cy+r+5, 110, 18), sf);
                    }
                }

                // Bottom border
                using (var p = new Pen(Palette.Border, 1))
                    g.DrawLine(p, 0, bar.Height-1, bar.Width, bar.Height-1);
            };
            return bar;
        }

        // ── Submit ────────────────────────────────────────────────────────
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UIHelper.GetText(_txtLastName))  ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtFirstName)) ||
                _cboGender.SelectedIndex    < 1 ||
                _cboGradeLevel.SelectedIndex < 1 ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtGuardian)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtContact))  ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_txtAddress)))
            {
                MessageBox.Show("Please fill in all required fields (marked with *).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string studentType = _cboStudentType.SelectedItem.ToString();
                string gradeLevel  = _cboGradeLevel.SelectedItem.ToString();

                var student = new Student
                {
                    LastName       = UIHelper.GetText(_txtLastName),
                    FirstName      = UIHelper.GetText(_txtFirstName),
                    MiddleName     = UIHelper.GetText(_txtMiddleName),
                    DateOfBirth    = _dtpDOB.Value,
                    Gender         = _cboGender.SelectedItem.ToString(),
                    LRN            = UIHelper.GetText(_txtLRN),
                    StudentType    = studentType,
                    PreviousSchool = UIHelper.GetText(_txtPreviousSchool),
                    LastYearLevel  = UIHelper.GetText(_txtLastYearLevel),
                    GuardianName   = UIHelper.GetText(_txtGuardian),
                    ContactNumber  = UIHelper.GetText(_txtContact),
                    EmailAddress   = UIHelper.GetText(_txtEmail),
                    HomeAddress    = UIHelper.GetText(_txtAddress)
                };

                int studentId = StudentDAL.InsertStudent(student);
                _main.CurrentStudentId = studentId;

                var enroll = new Enrollment
                {
                    StudentId      = studentId,
                    SyId           = 1,
                    GradeLevel     = gradeLevel,
                    Strand         = _cboStrand.SelectedIndex > 0 ? _cboStrand.SelectedItem.ToString() : null,
                    EnrollmentType = studentType
                };
                int enrollId = EnrollmentDAL.CreateEnrollment(enroll);
                _main.CurrentEnrollmentId = enrollId;

                // ── Set flowchart state ──────────────────────────────────
                _main.CurrentStudentType = studentType;
                _main.CurrentGradeLevel  = gradeLevel;
                _main.ApplicationDone    = true;
                _main.ExamPassed         = null;  // reset exam state

                // ── Flowchart routing ────────────────────────────────────
                // Old Student? → YES → Proceed to Stage 3 (Requirements)
                // Old Student? → NO  → Stage 2 (Testing & Evaluation)
                bool isOldStudent = studentType == "Old Student";

                if (isOldStudent)
                {
                    // Old students skip Testing, go directly to Requirements
                    _main.TestingDone = true;  // mark testing as skipped/done
                    _main.ExamPassed  = true;  // bypass exam requirement

                    EnrollmentDAL.UpdateEnrollmentStep(enrollId, 3, "For Requirements");

                    MessageBox.Show(
                        string.Format(
                            "Application submitted!\n\nStudent ID: {0}\nEnrollment ID: {1}\n\n" +
                            "As an Old Student, you will skip the Entrance Exam.\n" +
                            "Proceeding to Stage 3 — Submission of Requirements.\n" +
                            "(Old Students: Submit Letter A only)",
                            studentId, enrollId),
                        "Application Submitted — Old Student", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _main.ShowPanel("Requirements");
                }
                else
                {
                    // New Student / Transferee → Stage 2 (Testing & Evaluation)
                    EnrollmentDAL.UpdateEnrollmentStep(enrollId, 2, "For Testing");

                    // Determine exam fee based on grade level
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

                    _main.ShowPanel("Testing");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving application: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
