using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public partial class MainForm : Form
    {
        // ── State ────────────────────────────────────────────────────────
        public User CurrentUser { get; private set; }
        public int? CurrentEnrollmentId { get; set; }
        public int? CurrentStudentId { get; set; }

        // ── Flowchart state ──────────────────────────────────────────────
        public string CurrentStudentType { get; set; }
        public string CurrentGradeLevel { get; set; }
        public bool? ExamPassed { get; set; }
        public bool ApplicationDone { get; set; }
        public bool TestingDone { get; set; }
        public bool RequirementsDone { get; set; }
        public bool PaymentDone { get; set; }
        public bool UniformDone { get; set; }

        public MainForm(User user)
        {
            CurrentUser = user;
            InitializeComponent();
            BuildShell();
            ShowForm("Application");
        }

        // ─────────────────────────────────────────────────────────────────
        //  Shell
        // ─────────────────────────────────────────────────────────────────
        private void BuildShell()
        {
            this.Text = "CSF Enrollment System — Colegio de San Francisco (Gen. Trias Cavite) Inc.";
            this.Size = new Size(1280, 820);
            this.MinimumSize = new Size(960, 640);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Palette.Background;
            this.Font = Palette.FontBase;

            var tb = BuildTitleBar();
            BuildSidebar();
            BuildTopbar();
            BuildContentArea();

            _contentArea.SendToBack();
            _sidebar.SendToBack();
            _topbar.SendToBack();
            tb.SendToBack();
        }

        // ── Title bar ────────────────────────────────────────────────────
        private Panel BuildTitleBar()
        {
            var tb = new Panel
            {
                Height = 26,
                Dock = DockStyle.Top,
                BackColor = Palette.MaroonDark,
                Padding = new Padding(8, 0, 8, 0)
            };

            var dots = new Panel
            {
                BackColor = Color.Transparent,
                Size = new Size(50, 14),
                Top = 6,
                Left = 12
            };
            dots.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int d = 12;
                using (var brR = new SolidBrush(ColorTranslator.FromHtml("#FF5F57"))) g.FillEllipse(brR, 0, 0, d, d);
                using (var brY = new SolidBrush(ColorTranslator.FromHtml("#FEBC2E"))) g.FillEllipse(brY, 18, 0, d, d);
                using (var brG = new SolidBrush(ColorTranslator.FromHtml("#28C840"))) g.FillEllipse(brG, 36, 0, d, d);
            };

            var title = new Label
            {
                Text = "Enrollment System — Colegio de San Francisco (Gen. Trias Cavite) Inc.",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                BackColor = Color.Transparent,
                AutoSize = true,
                Top = 6
            };

            tb.Controls.Add(dots);
            tb.Controls.Add(title);
            tb.Resize += (s, e) => title.Left = (tb.Width - title.PreferredWidth) / 2;
            this.Controls.Add(tb);
            return tb;
        }

        // ── Sidebar ───────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            _sidebar = new Panel
            {
                Width = 196,
                Dock = DockStyle.Left,
                BackColor = Palette.Maroon,
                Padding = new Padding(0)
            };
            _sidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(40, 0, 0, 0), 1))
                    e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0,
                                             _sidebar.Width - 1, _sidebar.Height);
            };
            this.Controls.Add(_sidebar);

            // Logo area
            var logo = new Panel
            {
                Height = 80,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top
            };
            logo.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var br = new SolidBrush(Palette.Gold))
                    g.FillEllipse(br, 12, 14, 40, 40);

                using (var f = new Font("Segoe UI", 13f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.MaroonDark))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("SF", f, b, new RectangleF(12, 14, 40, 40), sf);
                }

                using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var b = new SolidBrush(Color.White))
                    g.DrawString("CSF Enrollment System", f, b, new Point(60, 18));

                using (var f = new Font("Segoe UI", 7.5f))
                using (var b = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
                    g.DrawString("A.Y. 2025–2026", f, b, new Point(60, 36));

                using (var pen = new Pen(Color.FromArgb(38, 255, 255, 255), 1))
                    g.DrawLine(pen, 0, 79, logo.Width, 79);
            };
            _sidebar.Controls.Add(logo);

            AddSectionLabel("Enrollment");
            _navApplication = AddNavItem("📋  Application Form", "Application");
            _navTesting = AddNavItem("📝  Testing & Eval", "Testing");
            _navRequirements = AddNavItem("📁  Requirements", "Requirements");
            _navPayment = AddNavItem("💳  Payment", "Payment");
            _navUniform = AddNavItem("👔  Uniform & ID", "Uniform");

            AddSectionLabel("Account");
            AddNavItem("👤  My Profile", "Profile");

            var btnSignOut = AddNavItem("🚪  Sign Out", "SignOut");
            btnSignOut.Click += (s, e) => this.Close();
        }

        private void AddSectionLabel(string text)
        {
            var lbl = new Label
            {
                Text = text.ToUpper(),
                Font = Palette.FontTiny,
                ForeColor = Color.FromArgb(100, 255, 255, 255),
                BackColor = Color.Transparent,
                Height = 26,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(14, 0, 0, 4)
            };
            _sidebar.Controls.Add(lbl);
            _sidebar.Controls.SetChildIndex(lbl, 1);
        }

        private Button AddNavItem(string text, string screen)
        {
            var btn = new Button
            {
                Text = "  " + text,
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 34,
                Dock = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                Font = Palette.FontNav,
                ForeColor = Color.FromArgb(190, 255, 255, 255),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 255, 255, 255);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 255, 255, 255);
            btn.Tag = screen;

            btn.Click += (s, e) =>
            {
                if (screen == "SignOut" || screen == "Profile") return;
                ShowForm(screen);
            };

            btn.Paint += (s, e) =>
            {
                if (_activeNav == btn)
                {
                    using (var br = new SolidBrush(Palette.Gold))
                        e.Graphics.FillRectangle(br, 0, 0, 3, btn.Height);
                }
            };

            _sidebar.Controls.Add(btn);
            _sidebar.Controls.SetChildIndex(btn, 1);
            return btn;
        }

        // ── Topbar ────────────────────────────────────────────────────────
        private void BuildTopbar()
        {
            _topbar = new Panel
            {
                Height = 46,
                Dock = DockStyle.Top,
                BackColor = Palette.Surface,
                Padding = new Padding(16, 0, 16, 0)
            };
            _topbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, _topbar.Height - 1,
                                             _topbar.Width, _topbar.Height - 1);
            };

            _lblTopbarTitle = new Label
            {
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Palette.TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = true,
                Left = 40,
                Top = 14
            };

            _lblTopbarStep = new Label
            {
                Font = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                BackColor = Palette.Background,
                AutoSize = true,
                Top = 16,
                Padding = new Padding(8, 3, 8, 3)
            };
            _lblTopbarStep.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, _lblTopbarStep.Width, _lblTopbarStep.Height), 10))
                {
                    _lblTopbarStep.Region = new Region(path);
                }
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, _lblTopbarStep.Width - 1, _lblTopbarStep.Height - 1), 10))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                }
            };



            _topbar.Controls.Add(_lblTopbarTitle);
            _topbar.Controls.Add(_lblTopbarStep);

            _topbar.Resize += (s, e) =>
            {
                // Align step pill to the right side
                _lblTopbarStep.Left = _topbar.Width - _lblTopbarStep.Width - 20;
                _lblTopbarStep.Top = (_topbar.Height - _lblTopbarStep.Height) / 2;
            };

            this.Controls.Add(_topbar);
        }

        // ── Content area ──────────────────────────────────────────────────
        private void BuildContentArea()
        {
            _contentArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Palette.Background,
                AutoScroll = true
            };
            this.Controls.Add(_contentArea);

            _formApplication = new ApplicationForm(this);
            _formTesting = new TestingForm(this);
            _formRequirements = new RequirementsForm(this);
            _formPayment = new PaymentForm(this);
            _formUniform = new UniformForm(this);

            foreach (var f in new Form[]
            {
                _formApplication, _formTesting,
                _formRequirements, _formPayment, _formUniform
            })
            {
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                f.Visible = false;
                _contentArea.Controls.Add(f);
            }
        }

        private void MainForm_Load(object sender, EventArgs e) { }

        // ─────────────────────────────────────────────────────────────────
        //  Navigation
        // ─────────────────────────────────────────────────────────────────
        public void ShowForm(string name)
        {
            if (!CanNavigateTo(name)) return;

            Form target = null;
            string title = "";
            string step = "";
            Button navBtn = null;

            switch (name)
            {
                case "Application":
                    target = _formApplication;
                    title = "Stage 1 — Application Form";
                    step = "New Applicant";
                    navBtn = _navApplication;
                    break;

                case "Testing":
                    target = _formTesting;
                    title = "Stage 2 — Testing & Evaluation";
                    step = "Guidance Counselor";
                    navBtn = _navTesting;
                    break;

                case "Requirements":
                    target = _formRequirements;
                    title = "Stage 3 — Submission of Requirements";
                    step = "Registrar's Office";
                    navBtn = _navRequirements;
                    break;

                case "Payment":
                    target = _formPayment;
                    title = "Stage 4 — Payment of Fees";
                    step = "Cashier";
                    navBtn = _navPayment;
                    break;

                case "Uniform":
                    target = _formUniform;
                    title = "Stage 5 — Uniform Fitting & ID Picture";
                    step = "Final Step";
                    navBtn = _navUniform;
                    break;
            }

            if (target == null) return;

            foreach (Control c in _contentArea.Controls)
                c.Visible = false;

            target.Visible = true;
            target.BringToFront();

            _lblTopbarTitle.Text = title;
            _lblTopbarStep.Text = "  " + step + "  ";

            if (_activeNav != null)
            {
                var oldNav = _activeNav;
                oldNav.BackColor = Color.Transparent;
                oldNav.ForeColor = Color.FromArgb(190, 255, 255, 255);
                oldNav.FlatAppearance.BorderSize = 0;
                _activeNav = null;
                oldNav.Invalidate();
            }
            if (navBtn != null)
            {
                navBtn.BackColor = Color.FromArgb(50, 200, 150, 30);
                navBtn.ForeColor = Palette.GoldLight;
                _activeNav = navBtn;
                navBtn.Invalidate();
            }
        }

        private bool CanNavigateTo(string name)
        {
            bool isOldStudent = CurrentStudentType == "Old Student";

            switch (name)
            {
                case "Application":
                    return true;

                case "Testing":
                    if (isOldStudent)
                    {
                        MessageBox.Show(
                            "Old Students are not required to take the Entrance Exam.\n\n" +
                            "You will proceed directly to Stage 3 — Submission of Requirements.",
                            "Stage 2 — Skipped",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (ExamPassed == false)
                    {
                        MessageBox.Show(
                            "The entrance exam result was FAILED.\n\n" +
                            "As per the enrollment process, the application has ended.",
                            "Enrollment Ended",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    return true;

                case "Requirements":
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == null)
                    {
                        MessageBox.Show(
                            "Please complete Stage 2 — Testing & Evaluation first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == false)
                    {
                        MessageBox.Show(
                            "The entrance exam result was FAILED.\n\n" +
                            "As per the enrollment process, the application has ended.",
                            "Enrollment Ended",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    return true;

                case "Payment":
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == null)
                    {
                        MessageBox.Show(
                            "Please complete Stage 2 — Testing & Evaluation first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == false)
                    {
                        MessageBox.Show(
                            "The entrance exam result was FAILED.\n\n" +
                            "As per the enrollment process, the application has ended.",
                            "Enrollment Ended",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    if (!RequirementsDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 3 — Submission of Requirements first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                case "Uniform":
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == null)
                    {
                        MessageBox.Show(
                            "Please complete Stage 2 — Testing & Evaluation first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!isOldStudent && ExamPassed == false)
                    {
                        MessageBox.Show(
                            "The entrance exam result was FAILED.\n\n" +
                            "As per the enrollment process, the application has ended.",
                            "Enrollment Ended",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    if (!RequirementsDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 3 — Submission of Requirements first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!PaymentDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 4 — Payment of Fees first.",
                            "Stage Not Available",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;
            }
            return false;
        }

        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "??";
            var parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }
    }
}