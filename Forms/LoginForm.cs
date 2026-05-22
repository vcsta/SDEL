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
        private string _selectedRole = "Student";

        public LoginForm()
        {
            InitializeComponent();
            ApplyThemeAndBehaviors();
        }

        private void ApplyThemeAndBehaviors()
        {
            // Set dynamic background color variables
            this.BackColor = Palette.MaroonDark;
            this.Font = Palette.FontBase;

            // Form diagonal gradient fallback handler
            this.Paint += (s, e) =>
            {
                using (var br = new LinearGradientBrush(
                    ClientRectangle,
                    Palette.MaroonDark,
                    Palette.MaroonLight,
                    LinearGradientMode.ForwardDiagonal))
                {
                    ColorBlend blend = new ColorBlend();
                    blend.Positions = new float[] { 0.0f, 0.5f, 1.0f };
                    blend.Colors = new Color[] { Palette.MaroonDark, Palette.Maroon, Palette.MaroonLight };
                    br.InterpolationColors = blend;
                    e.Graphics.FillRectangle(br, ClientRectangle);
                }
            };

            // Main Card Surface decoration
            card.BackColor = Palette.Surface;
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width, card.Height), 12))
                {
                    card.Region = new Region(path);
                }
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                }
            };

            // Responsive auto centering
            Action centerCard = () =>
            {
                card.Left = (this.ClientSize.Width - card.Width) / 2;
                card.Top = (this.ClientSize.Height - card.Height) / 2;
            };
            this.Load += (s, e) => centerCard();
            this.Resize += (s, e) => centerCard();

            // Header profile components
            header.BackColor = Palette.MaroonDark;

            crest.BackColor = Palette.Gold;
            crest.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Palette.Gold))
                {
                    g.FillEllipse(br, 0, 0, crest.Width - 1, crest.Height - 1);
                }
                using (var f = new Font("Segoe UI", 18f, FontStyle.Bold))
                using (var b = new SolidBrush(Palette.MaroonDark))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("SF", f, b, new RectangleF(0, 0, crest.Width, crest.Height), sf);
                }
            };

            // Dynamic typography maps matching Palette parameters
            lblTitle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblTitle.ForeColor = Palette.TextPrimary;

            lblSub.Font = Palette.FontSmall;
            lblSub.ForeColor = Palette.TextMuted;

            tabPanel.BackColor = Palette.Background;
            tabPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = UIHelper.GetRoundPath(new Rectangle(0, 0, tabPanel.Width, tabPanel.Height), 6))
                {
                    tabPanel.Region = new Region(path);
                }
                using (var path2 = UIHelper.GetRoundPath(new Rectangle(0, 0, tabPanel.Width - 1, tabPanel.Height - 1), 6))
                using (var pen = new Pen(Palette.Border, 1))
                {
                    g.DrawPath(pen, path2);
                }
            };

            SetupTabButton(_btnStudent, "Student Applicant", true);
            SetupTabButton(_btnStaff, "Admin", false);
            SetupTabButton(_btnRegistrar, "Registrar", false);

            _btnStudent.Click += (s, e) => SetRole("Student", _btnStudent);
            _btnStaff.Click += (s, e) => SetRole("Staff", _btnStaff);
            _btnRegistrar.Click += (s, e) => SetRole("Registrar", _btnRegistrar);

            lblUser.Font = Palette.FontSmall;
            lblUser.ForeColor = Palette.TextPrimary;

            lblPass.Font = Palette.FontSmall;
            lblPass.ForeColor = Palette.TextPrimary;

            lblForgot.Font = Palette.FontSmall;
            lblForgot.ForeColor = Palette.Maroon;
            lblForgot.Left = 32 + 356 - lblForgot.PreferredWidth;

            lblNew.Font = Palette.FontSmall;
            lblNew.ForeColor = Palette.TextMuted;

            UpdateLoginText();
        }

        private void SetupTabButton(Button b, string text, bool active)
        {
            b.Text = text;
            b.Font = Palette.FontTiny;
            b.Cursor = Cursors.Hand;
            b.BackColor = active ? Palette.Maroon : Palette.Background;
            b.ForeColor = active ? Color.White : Palette.TextMuted;
            b.FlatAppearance.BorderSize = 0;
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

            // Auto-clear textboxes when switching roles
            _txtUsername.Clear();
            _txtPassword.Clear();

            UpdateLoginText();
        }

        private void UpdateLoginText()
        {
            if (_selectedRole == "Student")
            {
                lblTitle.Text = "Student Information Portal";
                lblSub.Text = "Open the student application and registration forms";
                lblUser.Text = "Username (not required for students)";
                lblPass.Text = "Password (not required for students)";
                btnLogin.Text = "Open Student Portal";
            }
            else if (_selectedRole == "Registrar")
            {
                lblTitle.Text = "Registrar Portal";
                lblSub.Text = "Sign in to process exam passers and requirements";
                lblUser.Text = "Registrar Username";
                lblPass.Text = "Password";
                btnLogin.Text = "Sign In to Registrar Portal";
            }
            else
            {
                lblTitle.Text = "Admin Enrollment";
                lblSub.Text = "Sign in to finalize Stage 5 enrollment";
                lblUser.Text = "Admin Username";
                lblPass.Text = "Password";
                btnLogin.Text = "Sign In to Admin Portal";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (_selectedRole == "Student")
            {
                var studentPortal = new StudentPortalForm();
                studentPortal.Show();
                this.Hide();
                studentPortal.FormClosed += (s2, e2) => this.Show();
                return;
            }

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
                if (_selectedRole == "Registrar" && loggedIn.Role != "Registrar")
                {
                    MessageBox.Show("This account is not a Registrar account.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_selectedRole == "Staff" && loggedIn.Role != "Admin" && loggedIn.Role != "Staff")
                {
                    MessageBox.Show("This account is not an Admin account.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Form next = _selectedRole == "Registrar"
                    ? (Form)new RegistrarPortalForm()
                    : new AdminEnrollmentForm();

                next.Show();
                this.Hide();
                next.FormClosed += (s2, e2) => this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
