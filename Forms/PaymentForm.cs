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
    public partial class PaymentForm : Form
    {
        private readonly MainForm _main;
        private string _paymentMethod = "Cash";

        // Fee data matching original panel
        private readonly (string Name, decimal Amount, bool IsDeduction)[] _fees = {
            ("Tuition Fee",           5200m,   false),
            ("Miscellaneous Fee",      850m,   false),
            ("Laboratory Fee",         500m,   false),
            ("PTA Contribution",       300m,   false),
            ("ID Fee",                 150m,   false),
            ("Books & Modules",       1200m,   false),
            ("ESC Voucher Deduction", 14500m,  true),
        };

        public PaymentForm(MainForm main)
        {
            _main = main;
            InitializeComponent();
            ApplyThemeAndBehaviors();
        }

        private void ApplyThemeAndBehaviors()
        {
            // Core background color
            this.BackColor = Palette.Background;
            _scroll.BackColor = Palette.Background;
            _flow.BackColor = Color.Transparent;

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
                    bool active = i == 3;
                    bool completed = i < 3;
                    float r = 14f;

                    // Connector line
                    if (i < steps.Length - 1)
                    {
                        using (var p = new Pen(Palette.Border, 1.5f))
                            g.DrawLine(p, cx + r + 3, cy, cx + colW - r - 3, cy);
                    }

                    // Circle fill + border
                    Color bg = active ? Palette.Maroon : (completed ? Palette.Success : Color.White);
                    Color fg = (active || completed) ? Color.White : Palette.TextMuted;
                    Color brd = active ? Palette.Maroon : (completed ? Palette.Success : Palette.Border);
                    using (var b = new SolidBrush(bg)) g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
                    using (var p = new Pen(brd, active ? 2f : 1.5f)) g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);

                    // Number or Checkmark
                    using (var f = new Font("Segoe UI", 8.5f, (active || completed) ? FontStyle.Bold : FontStyle.Regular))
                    using (var b = new SolidBrush(fg))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(completed ? "✓" : (i + 1).ToString(), f, b, new RectangleF(cx - r, cy - r, r * 2, r * 2), sf);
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

            // Card Styling
            SetupCard(cardReg, "📄  Registration Form");
            SetupCard(cardPay, "🧾  Payment Method");
            SetupCard(cardFee, "🧮  Fee Assessment");

            // Registration Fields Styling
            SetupFieldLabel(lblGrade, "Grade Level");
            SetupFieldLabel(lblSection, "Section Assigned");
            SetupFieldLabel(lblSY, "School Year");
            SetupFieldLabel(lblEnrollType, "Enrollment Type");

            UIHelper.StyleTextBox(_txtGradeLevel, "");
            _txtGradeLevel.ReadOnly = true;
            _txtGradeLevel.BackColor = Palette.Background;

            UIHelper.StyleComboBox(_cboSection, new[] { "— Assign Section —", "7 - San Francisco", "7 - San Antonio", "7 - San Jose" });

            UIHelper.StyleTextBox(txtSY, "");
            txtSY.Text = "2025–2026";
            txtSY.ReadOnly = true;
            txtSY.BackColor = Palette.Background;

            UIHelper.StyleComboBox(_cboEnrollType, new[] { "New Student", "Old Student", "Transferee" });

            // Payment Method Fields Styling
            SetupPayMethodBtn(_btnCash, "💵  Cash", true);
            SetupPayMethodBtn(_btnGcash, "📱  GCash", false);
            SetupPayMethodBtn(_btnCard, "💳  Card", false);

            _btnCash.Click += (s, e) => SetPayMethod("Cash", _btnCash);
            _btnGcash.Click += (s, e) => SetPayMethod("GCash", _btnGcash);
            _btnCard.Click += (s, e) => SetPayMethod("Card", _btnCard);

            SetupFieldLabel(lblAmount, "Amount Tendered");
            SetupFieldLabel(lblOR, "Official Receipt No.");
            SetupFieldLabel(lblDate, "Payment Date");
            SetupFieldLabel(lblCashier, "Cashier Name");

            UIHelper.StyleTextBox(_txtAmountTendered, "0.00");
            UIHelper.StyleTextBox(_txtORNumber, "OR-2025-XXXXX");
            UIHelper.StyleDatePicker(_dtpPaymentDate);
            UIHelper.StyleTextBox(_txtCashierName, "Cashier on duty");

            // Fee Assessment Styling
            RenderFeeAssessment();

            // Footer Styling
            footer.BackColor = Palette.Surface;
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            UIHelper.StyleOutlineBtn(btnBack);
            btnBack.Click += (s, e) => _main.ShowForm("Requirements");

            UIHelper.StylePrimaryBtn(btnNext);
            btnNext.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnNext.Click += (s, e) => _main.ShowForm("Uniform");

            // Event bindings
            cols.Resize += Cols_Resize;
            leftCol.Resize += LeftCol_Resize;
            rightCol.Resize += RightCol_Resize;
            this.VisibleChanged += (s, e) => { if (this.Visible) { RefreshFromState(); DoLayout(); } };
            _scroll.Resize += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        private void SetupCard(Panel card, string title)
        {
            card.BackColor = Palette.Surface;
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
                    g.DrawLine(pen, 0, 36, card.Width, 36);
                }
                using (var br = new SolidBrush(Palette.Maroon))
                    g.FillRectangle(br, 0, 8, 3, 20);
            };

            var ttl = new Label
            {
                Text = title,
                Font = Palette.FontBold,
                ForeColor = Palette.TextPrimary,
                Left = 12,
                Top = 0,
                Height = 36,
                Width = 300,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            card.Controls.Add(ttl);
        }

        private void SetupFieldLabel(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.Font = Palette.FontTinyBold;
            lbl.ForeColor = Palette.TextMuted;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true;
        }

        private void SetupPayMethodBtn(Button b, string text, bool active)
        {
            b.Text = text;
            b.Font = Palette.FontBase;
            b.BackColor = active ? Palette.Maroon : Palette.Background;
            b.ForeColor = active ? Color.White : Palette.TextPrimary;
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = active ? Palette.Maroon : Palette.Border;
        }

        private void SetPayMethod(string method, Button activeBtn)
        {
            _paymentMethod = method;
            foreach (var b in new[] { _btnCash, _btnGcash, _btnCard })
            {
                b.BackColor = Palette.Background;
                b.ForeColor = Palette.TextPrimary;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Palette.Border;
            }
            activeBtn.BackColor = Palette.Maroon;
            activeBtn.ForeColor = Color.White;
            activeBtn.FlatAppearance.BorderColor = Palette.Maroon;
        }

        private void RenderFeeAssessment()
        {
            int fy = 48;
            decimal total = 0;
            decimal deduct = 0;

            foreach (var (name, amt, isDed) in _fees)
            {
                bool isDeduction = isDed;
                if (isDeduction) deduct += amt; else total += amt;
                AddPayRow(cardFee, name, (isDeduction ? "− " : "") + "₱" + amt.ToString("N2"), fy, isDeduction);
                fy += 30;
            }

            decimal net = total - deduct;

            // Dashed separator position
            sep.Top = fy;
            sep.BackColor = Palette.Border;
            sep.Height = 1;
            fy += 10;

            // Total row positioning
            lblTotalLbl.Text = "Total Due";
            lblTotalLbl.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblTotalLbl.ForeColor = Palette.TextPrimary;
            lblTotalLbl.BackColor = Color.Transparent;
            lblTotalLbl.Top = fy;
            lblTotalLbl.AutoSize = true;

            _lblTotal.Text = net <= 0 ? "₱0.00  (Covered)" : "₱" + net.ToString("N2");
            _lblTotal.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            _lblTotal.ForeColor = Palette.Maroon;
            _lblTotal.BackColor = Color.Transparent;
            _lblTotal.Top = fy - 2;
            _lblTotal.AutoSize = true;

            fy += 36;

            UIHelper.StyleSuccessBtn(btnPost);
            btnPost.Text = "🖨  Post Payment & Print OR";
            btnPost.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnPost.Top = fy;
            btnPost.Left = 12;
            btnPost.Click += BtnPostPayment_Click;
        }

        private void AddPayRow(Panel card, string name, string amount, int top, bool isDeduction)
        {
            var row = new Panel { Top = top, Left = 12, Height = 26, BackColor = Color.Transparent };
            var lblN = new Label { Text = name, Font = Palette.FontBase, ForeColor = isDeduction ? Palette.Success : Palette.TextPrimary, BackColor = Color.Transparent, Left = 0, Top = 5, AutoSize = true };
            var lblA = new Label { Text = amount, Font = Palette.FontBold, ForeColor = isDeduction ? Palette.Success : Palette.Maroon, BackColor = Color.Transparent, Top = 5, AutoSize = true };
            row.Controls.Add(lblN);
            row.Controls.Add(lblA);
            card.Controls.Add(row);

            card.Resize += (s, e) =>
            {
                row.Width = card.Width - 24;
                lblA.Left = row.Width - lblA.PreferredWidth;
            };

            row.Width = card.Width - 24;
            lblA.Left = row.Width - lblA.PreferredWidth;
            
            row.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 25, row.Width, 25);
            };
        }

        private void RefreshFromState()
        {
            if (_main != null)
            {
                if (!string.IsNullOrEmpty(_main.CurrentGradeLevel))
                {
                    _txtGradeLevel.Text = _main.CurrentGradeLevel;
                    
                    // Assign default sections based on grade level
                    _cboSection.Items.Clear();
                    _cboSection.Items.Add("— Assign Section —");
                    
                    if (_main.CurrentGradeLevel.Contains("Grade 7"))
                    {
                        _cboSection.Items.AddRange(new object[] { "7 - San Francisco", "7 - San Antonio", "7 - San Jose" });
                    }
                    else if (_main.CurrentGradeLevel.Contains("Grade 11") || _main.CurrentGradeLevel.Contains("Grade 12"))
                    {
                        _cboSection.Items.AddRange(new object[] { "Strand A - Sec 1", "Strand B - Sec 2" });
                    }
                    else
                    {
                        _cboSection.Items.AddRange(new object[] { "Section A", "Section B" });
                    }
                    _cboSection.SelectedIndex = 0;
                }

                if (!string.IsNullOrEmpty(_main.CurrentStudentType))
                {
                    _cboEnrollType.Text = _main.CurrentStudentType;
                }
            }
        }

        private void Cols_Resize(object sender, EventArgs e)
        {
            leftCol.Width = (cols.Width * 55) / 100;
            rightCol.Left = leftCol.Width + 10;
            rightCol.Width = cols.Width - leftCol.Width - 10;
        }

        private void LeftCol_Resize(object sender, EventArgs e)
        {
            cardReg.Width = leftCol.Width;
            cardPay.Width = leftCol.Width;
        }

        private void RightCol_Resize(object sender, EventArgs e)
        {
            cardFee.Width = rightCol.Width;
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            cols.Width = avail;
            btnNext.Left = footer.Width - btnNext.Width - 12;

            // Recenter labels and buttons in cardFee
            _lblTotal.Left = cardFee.Width - _lblTotal.PreferredWidth - 12;
            btnPost.Width = cardFee.Width - 24;
            sep.Width = cardFee.Width - 24;

            // Position cardPay elements
            int pad = 24;
            int gap = 16;
            int innerW = cardPay.Width - pad * 2;

            int btnW = (innerW - gap * 2) / 3;
            _btnCash.SetBounds(pad, 50, btnW, 36);
            _btnGcash.SetBounds(pad + btnW + gap, 50, btnW, 36);
            _btnCard.SetBounds(pad + (btnW + gap) * 2, 50, btnW, 36);

            int amtW = (int)((innerW - gap) * 0.40);
            int orW = innerW - gap - amtW;

            lblAmount.SetBounds(pad, 96, amtW, 16);
            _txtAmountTendered.SetBounds(pad, 114, amtW, 36);

            lblOR.SetBounds(pad + amtW + gap, 96, orW, 16);
            _txtORNumber.SetBounds(pad + amtW + gap, 114, orW, 36);

            lblDate.SetBounds(pad, 160, amtW, 16);
            _dtpPaymentDate.SetBounds(pad, 178, amtW, 36);

            lblCashier.SetBounds(pad + amtW + gap, 160, orW, 16);
            _txtCashierName.SetBounds(pad + amtW + gap, 178, orW, 36);

            // Position cardReg elements
            int innerRegW = cardReg.Width - pad * 2;
            int halfRegW = (innerRegW - gap) / 2;

            lblGrade.SetBounds(pad, 50, halfRegW, 16);
            _txtGradeLevel.SetBounds(pad, 68, halfRegW, 36);

            lblSection.SetBounds(pad + halfRegW + gap, 50, halfRegW, 16);
            _cboSection.SetBounds(pad + halfRegW + gap, 68, halfRegW, 36);

            lblSY.SetBounds(pad, 108, halfRegW, 16);
            txtSY.SetBounds(pad, 126, halfRegW, 36);

            lblEnrollType.SetBounds(pad + halfRegW + gap, 108, halfRegW, 16);
            _cboEnrollType.SetBounds(pad + halfRegW + gap, 126, halfRegW, 36);
        }

        private void BtnPostPayment_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_cboSection.SelectedIndex < 1)
            {
                MessageBox.Show("Please assign a section to the student.", "Section Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value, 5, "Enrolled");
                string section = _cboSection.SelectedItem.ToString();
                EnrollmentDAL.AssignSection(_main.CurrentEnrollmentId.Value, section);

                // ── Update flowchart state ────────────────────────────────
                _main.PaymentDone = true;

                MessageBox.Show("Payment posted successfully! Student is now enrolled.\n\nProceeding to Uniform & ID stage.", "Payment Posted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _main.ShowForm("Uniform");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
