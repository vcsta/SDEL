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
        public int? CurrentStudentId    { get; set; }

        // ── Flowchart state tracking ─────────────────────────────────────
        public string CurrentStudentType { get; set; }   // "New Student", "Old Student", "Transferee"
        public string CurrentGradeLevel  { get; set; }   // "Kindergarten", "Grade 1" .. "Grade 12 (SHS)"
        public bool?  ExamPassed         { get; set; }   // null = not yet taken, true = passed, false = failed
        public bool   ApplicationDone    { get; set; }   // Stage 1 completed
        public bool   TestingDone        { get; set; }   // Stage 2 completed (or skipped for old students)
        public bool   RequirementsDone   { get; set; }   // Stage 3 completed
        public bool   PaymentDone        { get; set; }   // Stage 4 completed

        // ── Layout panels ─────────────────────────────────────────────────
        private Panel _sidebar;
        private Panel _topbar;
        private Panel _contentArea;
        private Label _lblTopbarTitle;
        private Label _lblTopbarStep;
        private Label _lblAvatar;

        // ── Nav buttons ───────────────────────────────────────────────────
        private Button _navApplication, _navTesting, _navRequirements, _navPayment, _navUniform;
        private Button _activeNav;

        // ── Content panels ────────────────────────────────────────────────
        private ApplicationPanel  _panelApplication;
        private TestingPanel      _panelTesting;
        private RequirementsPanel _panelRequirements;
        private PaymentPanel      _panelPayment;
        private UniformPanel      _panelUniform;

        public MainForm(User user)
        {
            CurrentUser = user;
            InitializeComponent();
            BuildShell();
            ShowPanel("Application");
        }

        // ─────────────────────────────────────────────────────────────────
        //  Shell layout
        // ─────────────────────────────────────────────────────────────────
        private void BuildShell()
        {
            this.Text            = "CSF Enrollment System — Colegio de San Francisco (Gen. Trias Cavite) Inc.";
            this.Size            = new Size(1280, 820);
            this.MinimumSize     = new Size(960, 640);
            this.WindowState     = FormWindowState.Maximized;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Palette.Background;
            this.Font            = Palette.FontBase;

            var tb = BuildTitleBar();
            BuildSidebar();
            BuildTopbar();
            BuildContentArea();

            // Adjust Z-order to fix WinForms docking layout order
            _contentArea.SendToBack();
            _sidebar.SendToBack();
            _topbar.SendToBack();
            tb.SendToBack();
        }

        // ── Title bar (dark strip at very top) ──────────────────────────
        private Panel BuildTitleBar()
        {
            var tb = new Panel
            {
                Height    = 26,
                Dock      = DockStyle.Top,
                BackColor = Palette.MaroonDark,
                Padding   = new Padding(8, 0, 8, 0)
            };

            var dots = new Label
            {
                Text      = "⬤  ⬤  ⬤",
                Font      = new Font("Segoe UI", 7f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Top       = 5,
                Left      = 10
            };
            var title = new Label
            {
                Text      = "Enrollment System — Colegio de San Francisco (Gen. Trias Cavite) Inc.",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                BackColor = Color.Transparent,
                AutoSize  = true,
                Top       = 6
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
                Width     = 196,
                Dock      = DockStyle.Left,
                BackColor = Palette.Maroon,
                Padding   = new Padding(0)
            };
            _sidebar.Paint += (s, e) =>
            {
                // Right border
                using (var pen = new Pen(Color.FromArgb(40, 0, 0, 0), 1))
                    e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
            };
            this.Controls.Add(_sidebar);

            // Logo area
            var logo = new Panel { Height = 80, BackColor = Color.Transparent, Dock = DockStyle.Top };
            logo.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Crest circle
                using (var br = new SolidBrush(Palette.Gold))
                    g.FillEllipse(br, 12, 14, 40, 40);
                using (var f = new Font("Segoe UI", 13f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.MaroonDark))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("SF", f, b, new RectangleF(12, 14, 40, 40), sf);
                }
                // School name
                using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var b = new SolidBrush(Color.White))
                    g.DrawString("CSF Enrollment System", f, b, new Point(60, 18));
                using (var f = new Font("Segoe UI", 7.5f))
                using (var b = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
                    g.DrawString("A.Y. 2025–2026", f, b, new Point(60, 36));
                // Bottom separator
                using (var pen = new Pen(Color.FromArgb(38, 255, 255, 255), 1))
                    g.DrawLine(pen, 0, 79, logo.Width, 79);
            };
            _sidebar.Controls.Add(logo);

            // Section label
            AddSectionLabel("Enrollment");

            // Nav items
            _navApplication  = AddNavItem("📋  Application Form",   "Application");
            _navTesting      = AddNavItem("📝  Testing & Eval",      "Testing");
            _navRequirements = AddNavItem("📁  Requirements",        "Requirements");
            _navPayment      = AddNavItem("💳  Payment",             "Payment");
            _navUniform      = AddNavItem("👔  Uniform & ID",        "Uniform");

            AddSectionLabel("Account");
            AddNavItem("👤  My Profile", "Profile");

            var btnSignOut = AddNavItem("🚪  Sign Out", "SignOut");
            btnSignOut.Click += (s, e) =>
            {
                this.Close();
            };
        }

        private void AddSectionLabel(string text)
        {
            var lbl = new Label
            {
                Text      = text.ToUpper(),
                Font      = Palette.FontTiny,
                ForeColor = Color.FromArgb(100, 255, 255, 255),
                BackColor = Color.Transparent,
                Height    = 26,
                Dock      = DockStyle.Top,
                TextAlign = ContentAlignment.BottomLeft,
                Padding   = new Padding(14, 0, 0, 4)
            };
            // DockStyle.Top stacks in reverse; we add to sidebar, but label must be
            // inserted before nav items so we use Controls.SetChildIndex after adding
            _sidebar.Controls.Add(lbl);
            _sidebar.Controls.SetChildIndex(lbl, 1);
        }

        private Button AddNavItem(string text, string screen)
        {
            var btn = new Button
            {
                Text      = "  " + text,
                TextAlign = ContentAlignment.MiddleLeft,
                Height    = 34,
                Dock      = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                Font      = Palette.FontNav,
                ForeColor = Color.FromArgb(190, 255, 255, 255),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand,
                Padding   = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 255, 255, 255);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 255, 255, 255);
            btn.Tag = screen;

            btn.Click += (s, e) =>
            {
                if (screen == "SignOut" || screen == "Profile") return;
                ShowPanel(screen);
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
                Height    = 46,
                Dock      = DockStyle.Top,
                BackColor = Palette.Surface,
                Padding   = new Padding(16, 0, 16, 0)
            };
            _topbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, _topbar.Height - 1, _topbar.Width, _topbar.Height - 1);
            };

            _lblTopbarTitle = new Label
            {
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Palette.TextPrimary,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Left      = 40,
                Top       = 14
            };

            _lblTopbarStep = new Label
            {
                Font      = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                BackColor = Palette.Background,
                AutoSize  = true,
                Top       = 16,
                Padding   = new Padding(8, 3, 8, 3)
            };
            _lblTopbarStep.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, _lblTopbarStep.Width - 1, _lblTopbarStep.Height - 1);
            };

            // Avatar
            _lblAvatar = new Label
            {
                Size      = new Size(32, 32),
                BackColor = Palette.Maroon,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text      = GetInitials(CurrentUser.FullName)
            };
            _lblAvatar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Palette.Maroon))
                    g.FillEllipse(br, 0, 0, 31, 31);
                using (var f = new Font("Segoe UI", 9f, FontStyle.Bold))
                using (var b = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(GetInitials(CurrentUser.FullName), f, b, new RectangleF(0, 0, 32, 32), sf);
                }
            };

            var lblUsername = new Label
            {
                Text      = CurrentUser.FullName,
                Font      = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Top       = 17
            };

            _topbar.Controls.Add(_lblTopbarTitle);
            _topbar.Controls.Add(_lblTopbarStep);
            _topbar.Controls.Add(_lblAvatar);
            _topbar.Controls.Add(lblUsername);

            _topbar.Resize += (s, e) =>
            {
                _lblAvatar.Top    = (_topbar.Height - 32) / 2;
                _lblAvatar.Left   = _topbar.Width - 90;
                lblUsername.Left  = _topbar.Width - 90 + 38;
                lblUsername.Top   = (_topbar.Height - lblUsername.Height) / 2;
                _lblTopbarStep.Left = _topbar.Width - 280;
                _lblTopbarStep.Top  = (_topbar.Height - _lblTopbarStep.Height) / 2;
            };

            this.Controls.Add(_topbar);
        }

        // ── Content area ──────────────────────────────────────────────────
        private void BuildContentArea()
        {
            _contentArea = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Palette.Background,
                AutoScroll = true
            };
            this.Controls.Add(_contentArea);

            // Pre-create all panels
            _panelApplication  = new ApplicationPanel(this);
            _panelTesting      = new TestingPanel(this);
            _panelRequirements = new RequirementsPanel(this);
            _panelPayment      = new PaymentPanel(this);
            _panelUniform      = new UniformPanel(this);

            foreach (var p in new Panel[] { _panelApplication, _panelTesting, _panelRequirements, _panelPayment, _panelUniform })
            {
                p.Dock    = DockStyle.Fill;
                p.Visible = false;
                _contentArea.Controls.Add(p);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        // ─────────────────────────────────────────────────────────────────
        //  Navigation
        // ─────────────────────────────────────────────────────────────────
        public void ShowPanel(string name)
        {
            // ── Flowchart navigation gating ─────────────────────────────
            if (!CanNavigateTo(name))
                return;

            Panel target = null;
            string title = "", step = "";
            Button navBtn = null;

            switch (name)
            {
                case "Application":
                    target = _panelApplication;
                    title  = "Stage 1 — Application Form";
                    step   = "New Applicant";
                    navBtn = _navApplication;
                    break;
                case "Testing":
                    target = _panelTesting;
                    title  = "Stage 2 — Testing & Evaluation";
                    step   = "Guidance Counselor";
                    navBtn = _navTesting;
                    break;
                case "Requirements":
                    target = _panelRequirements;
                    title  = "Stage 3 — Submission of Requirements";
                    step   = "Registrar's Office";
                    navBtn = _navRequirements;
                    break;
                case "Payment":
                    target = _panelPayment;
                    title  = "Stage 4 — Payment of Fees";
                    step   = "Cashier";
                    navBtn = _navPayment;
                    break;
                case "Uniform":
                    target = _panelUniform;
                    title  = "Stage 5 — Uniform Fitting & ID Picture";
                    step   = "Final Step";
                    navBtn = _navUniform;
                    break;
            }

            if (target == null) return;

            // Hide all
            foreach (Control c in _contentArea.Controls)
                c.Visible = false;

            target.Visible = true;
            target.BringToFront();

            _lblTopbarTitle.Text = title;
            _lblTopbarStep.Text  = "  " + step + "  ";

            // Update nav highlight
            if (_activeNav != null)
            {
                _activeNav.BackColor = Color.Transparent;
                _activeNav.ForeColor = Color.FromArgb(190, 255, 255, 255);
                _activeNav.FlatAppearance.BorderSize = 0;
            }
            if (navBtn != null)
            {
                navBtn.BackColor = Color.FromArgb(50, 200, 150, 30);
                navBtn.ForeColor = Palette.GoldLight;
                _activeNav = navBtn;
            }
        }

        /// <summary>
        /// Enforces the flowchart navigation rules.
        /// Returns true if navigation is allowed, false with a message if not.
        /// </summary>
        private bool CanNavigateTo(string name)
        {
            bool isOldStudent = CurrentStudentType == "Old Student";

            switch (name)
            {
                case "Application":
                    // Always allowed — can go back to start
                    return true;

                case "Testing":
                    // Old students skip Testing entirely (flowchart: Old Student → Stage 3)
                    if (isOldStudent)
                    {
                        MessageBox.Show(
                            "Old Students are not required to take the Entrance Exam.\n\nYou will proceed directly to Stage 3 — Submission of Requirements.",
                            "Stage 2 — Skipped", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                    // New/Transferee must complete Application first
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    // If exam was failed, show END message
                    if (ExamPassed == false)
                    {
                        MessageBox.Show(
                            "The entrance exam result was FAILED.\n\nAs per the enrollment process, the application has ended.",
                            "Enrollment Ended", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    return true;

                case "Requirements":
                    if (!ApplicationDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 1 — Application Form first.",
                            "Stage Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    // New/Transferee students must pass the exam first
                    if (!isOldStudent && ExamPassed != true)
                    {
                        string msg = ExamPassed == false
                            ? "The entrance exam result was FAILED.\n\nAs per the enrollment process, the application has ended."
                            : "Please complete Stage 2 — Testing & Evaluation first.\n\nYou must pass the entrance exam before submitting requirements.";
                        MessageBox.Show(msg,
                            ExamPassed == false ? "Enrollment Ended" : "Stage Not Available",
                            MessageBoxButtons.OK,
                            ExamPassed == false ? MessageBoxIcon.Stop : MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                case "Payment":
                    if (!RequirementsDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 3 — Submission of Requirements first.",
                            "Stage Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                case "Uniform":
                    if (!PaymentDone)
                    {
                        MessageBox.Show(
                            "Please complete Stage 4 — Payment of Fees first.",
                            "Stage Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                default:
                    return true;
            }
        }

        /// <summary>
        /// Resets all flowchart state for a new enrollment.
        /// </summary>
        public void ResetFlowchartState()
        {
            CurrentStudentType = null;
            CurrentGradeLevel  = null;
            ExamPassed         = null;
            ApplicationDone    = false;
            TestingDone        = false;
            RequirementsDone   = false;
            PaymentDone        = false;
            CurrentEnrollmentId = null;
            CurrentStudentId    = null;
        }

        private static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "?";
            var parts = fullName.Trim().Split(' ');
            if (parts.Length >= 2) return ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
            return fullName.Substring(0, Math.Min(2, fullName.Length)).ToUpper();
        }
    }
}
