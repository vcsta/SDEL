using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public partial class LoginForm : Form
    {
        private Button _btnStudent, _btnStaff, _btnRegistrar;
        private TextBox _txtUsername, _txtPassword;
        private string _selectedRole = "Student";

        public LoginForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text            = "CSF Enrollment System – Login";
            this.Size            = new Size(600, 720);
            this.MinimumSize     = new Size(540, 680);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Palette.MaroonDark;
            this.Font            = Palette.FontBase;

            // ── Gradient background ──────────────────────────────────────
            this.Paint += (s, e) =>
            {
                using (var br = new LinearGradientBrush(
                    ClientRectangle,
                    Palette.MaroonDark,
                    Palette.MaroonLight,
                    LinearGradientMode.ForwardDiagonal))
                    e.Graphics.FillRectangle(br, ClientRectangle);
            };

            // ── Card ─────────────────────────────────────────────────────
            var card = new Panel
            {
                Width     = 420,
                Height    = 560,
                BackColor = Palette.Surface
            };
            card.Paint += (s, e) =>
            {
                var g  = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Palette.Border, 1))
                    g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            this.Controls.Add(card);

            // Centering logic on load/resize
            Action centerCard = () =>
            {
                card.Left = (this.ClientSize.Width - card.Width) / 2;
                card.Top  = (this.ClientSize.Height - card.Height) / 2;
            };
            this.Load += (s, e) => centerCard();
            this.Resize += (s, e) => centerCard();

            // ── Header (dark maroon strip) ────────────────────────────────
            var header = new Panel
            {
                Height    = 150,
                BackColor = Palette.MaroonDark,
                Dock      = DockStyle.Top
            };

            // Crest circle
            var crest = new Panel
            {
                Width     = 70,
                Height    = 70,
                BackColor = Palette.Gold,
                Left      = (420 - 70) / 2,
                Top       = 20
            };
            crest.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Palette.Gold))
                    g.FillEllipse(br, 0, 0, 69, 69);
                using (var f = new Font("Segoe UI", 18f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.MaroonDark))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("SF", f, b, new RectangleF(0, 0, 70, 70), sf);
                }
            };
            header.Controls.Add(crest);

            var lblSchool = new Label
            {
                Text      = "Colegio de San Francisco\r\n(Gen. Trias Cavite) Inc.",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Width     = 400,
                Left      = 10,
                Top       = 96,
                Height    = 32
            };
            header.Controls.Add(lblSchool);

            var lblTagline = new Label
            {
                Text      = "\"Building a solid foundation towards excellence...\"",
                Font      = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(150, 255, 255, 255),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Width     = 400,
                Left      = 10,
                Top       = 126,
                Height    = 18
            };
            header.Controls.Add(lblTagline);

            card.Controls.Add(header);

            // ── Body ──────────────────────────────────────────────────────
            int y = 170;

            var lblTitle = UIHelper.MakeLabel("Enrollment System", new Font("Segoe UI", 12f, FontStyle.Bold), Palette.TextPrimary);
            lblTitle.Left = 32; lblTitle.Top = y;
            card.Controls.Add(lblTitle);

            var lblSub = UIHelper.MakeLabel("Sign in to your account to continue", Palette.FontSmall, Palette.TextMuted);
            lblSub.Left = 32; lblSub.Top = y + 24;
            card.Controls.Add(lblSub);

            // Role tabs
            y += 60;
            var tabPanel = new Panel
            {
                Left      = 32,
                Top       = y,
                Width     = 356,
                Height    = 36,
                BackColor = Palette.Background
            };
            tabPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, tabPanel.Width - 1, tabPanel.Height - 1);
            };

            _btnStudent   = MakeRoleTab("Student / Applicant", true);
            _btnStaff     = MakeRoleTab("Staff / Admin",       false);
            _btnRegistrar = MakeRoleTab("Registrar",           false);

            _btnStudent.Width   = 118; _btnStudent.Left   = 0;
            _btnStaff.Width     = 118; _btnStaff.Left     = 118;
            _btnRegistrar.Width = 120; _btnRegistrar.Left = 236;

            _btnStudent.Click   += (s, e) => SetRole("Student",   _btnStudent);
            _btnStaff.Click     += (s, e) => SetRole("Staff",     _btnStaff);
            _btnRegistrar.Click += (s, e) => SetRole("Registrar", _btnRegistrar);

            tabPanel.Controls.AddRange(new Control[] { _btnStudent, _btnStaff, _btnRegistrar });
            card.Controls.Add(tabPanel);

            // Username
            y += 52;
            var lblUser = UIHelper.MakeFieldLabel("Student ID / LRN");
            lblUser.Left = 32; lblUser.Top = y;
            card.Controls.Add(lblUser);

            _txtUsername = UIHelper.MakeTextBox("e.g. 20250001");
            _txtUsername.Left = 32; _txtUsername.Top = y + 20; _txtUsername.Width = 356;
            card.Controls.Add(_txtUsername);

            // Password
            y += 66;
            var lblPass = UIHelper.MakeFieldLabel("Password");
            lblPass.Left = 32; lblPass.Top = y;
            card.Controls.Add(lblPass);

            _txtPassword = UIHelper.MakeTextBox("Enter your password");
            _txtPassword.Left         = 32;
            _txtPassword.Top          = y + 20;
            _txtPassword.Width        = 356;
            _txtPassword.PasswordChar = '●';
            _txtPassword.Tag          = null; // no placeholder for password
            card.Controls.Add(_txtPassword);

            var lblForgot = UIHelper.MakeLabel("Forgot password?", Palette.FontSmall, Palette.Maroon);
            lblForgot.Left   = 32 + 356 - lblForgot.PreferredWidth;
            lblForgot.Top    = y + 50;
            lblForgot.Cursor = Cursors.Hand;
            card.Controls.Add(lblForgot);

            // Sign In button
            y += 102;
            var btnLogin = UIHelper.MakePrimaryBtn("Sign In to Enrollment Portal", 356);
            btnLogin.Left   = 32;
            btnLogin.Top    = y;
            btnLogin.Height = 42;
            btnLogin.Font   = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            card.Controls.Add(btnLogin);

            // New applicant link
            y += 56;
            var lblNew = new Label
            {
                Text      = "New applicant?  Create an account",
                Font      = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Left      = 32,
                Top       = y
            };
            card.Controls.Add(lblNew);

            // Accept Enter key
            this.AcceptButton = btnLogin;
        }

        private Button MakeRoleTab(string text, bool active)
        {
            var b = new Button
            {
                Text      = text,
                Height    = 36,
                Font      = Palette.FontTiny,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                BackColor = active ? Palette.Maroon : Palette.Background,
                ForeColor = active ? Color.White    : Palette.TextMuted
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void SetRole(string role, Button activeBtn)
        {
            _selectedRole = role;
            foreach (var b in new[] { _btnStudent, _btnStaff, _btnRegistrar })
            {
                b.BackColor = Palette.Background;
                b.ForeColor = Palette.TextMuted;
            }
            activeBtn.BackColor = Palette.Maroon;
            activeBtn.ForeColor = Color.White;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = UIHelper.GetText(_txtUsername);
            string pass = _txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter your username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User loggedIn = StudentDAL.Login(user, pass);
                if (loggedIn == null)
                {
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var main = new MainForm(loggedIn);
                main.Show();
                this.Hide();
                main.FormClosed += (s2, e2) => this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
