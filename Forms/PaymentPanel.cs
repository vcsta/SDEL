using System;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public class PaymentPanel : Panel
    {
        private readonly MainForm _main;

        private Panel _scroll;
        private FlowLayoutPanel _flow;

        // Registration form
        private TextBox   _txtGradeLevel;
        private ComboBox  _cboSection, _cboEnrollType;

        // Payment fields
        private TextBox   _txtAmountTendered, _txtORNumber, _txtCashierName;
        private DateTimePicker _dtpPaymentDate;
        private Button    _btnCash, _btnGcash, _btnCard;
        private string    _paymentMethod = "Cash";

        // Fee labels
        private Label     _lblTotal;

        // Fee data matching the HTML mockup
        private readonly (string Name, decimal Amount, bool IsDeduction)[] _fees = {
            ("Tuition Fee",           5200m,   false),
            ("Miscellaneous Fee",      850m,   false),
            ("Laboratory Fee",         500m,   false),
            ("PTA Contribution",       300m,   false),
            ("ID Fee",                 150m,   false),
            ("Books & Modules",       1200m,   false),
            ("ESC Voucher Deduction", 14500m,  true),
        };

        public PaymentPanel(MainForm main)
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
            var stepBar = UIHelper.MakeStepBar(4);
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

            // ── Two-column container ──────────────────────────────────────
            var cols = new Panel
            {
                Height    = 440,
                BackColor = Color.Transparent,
                Margin    = new Padding(0, 0, 0, 16)
            };
            cols.Tag = "cols";

            // Left column
            var leftCol = new Panel { Left = 0, Top = 0, Width = 530, Height = 430, BackColor = Color.Transparent };
            cols.Controls.Add(leftCol);

            // Right column
            var rightCol = new Panel { Left = 540, Top = 0, Width = 350, Height = 430, BackColor = Color.Transparent };
            cols.Controls.Add(rightCol);

            cols.Resize += (s, e) =>
            {
                leftCol.Width  = (cols.Width * 55) / 100;
                rightCol.Left  = leftCol.Width + 10;
                rightCol.Width = cols.Width - leftCol.Width - 10;
            };

            // Registration Form card
            var cardReg = BuildSmallCard("📄  Registration Form", 0, 160, leftCol);

            var lblGrade = UIHelper.MakeFieldLabel("Grade Level"); cardReg.Controls.Add(lblGrade);
            var lblSection = UIHelper.MakeFieldLabel("Section Assigned"); cardReg.Controls.Add(lblSection);

            _txtGradeLevel = UIHelper.MakeTextBox("");
            _txtGradeLevel.Text     = "Grade 7";
            _txtGradeLevel.ReadOnly = true;
            _txtGradeLevel.BackColor = Palette.Background;
            _txtGradeLevel.Height   = 36;
            cardReg.Controls.Add(_txtGradeLevel);

            _cboSection = UIHelper.MakeComboBox(new[] { "— Assign Section —", "7 - San Francisco", "7 - San Antonio", "7 - San Jose" });
            _cboSection.Height = 36;
            cardReg.Controls.Add(_cboSection);

            var lblSY = UIHelper.MakeFieldLabel("School Year"); cardReg.Controls.Add(lblSY);
            var lblEnrollType = UIHelper.MakeFieldLabel("Enrollment Type"); cardReg.Controls.Add(lblEnrollType);

            var txtSY = UIHelper.MakeTextBox(""); txtSY.Text = "2025–2026"; txtSY.ReadOnly = true; txtSY.BackColor = Palette.Background;
            txtSY.Height = 36;
            cardReg.Controls.Add(txtSY);

            _cboEnrollType = UIHelper.MakeComboBox(new[] { "New Student", "Old Student", "Transferee" });
            _cboEnrollType.Height = 36;
            cardReg.Controls.Add(_cboEnrollType);

            cardReg.Resize += (s, e) =>
            {
                int pad = 24;
                int gap = 16;
                int innerW = cardReg.Width - pad * 2;
                int halfW = (innerW - gap) / 2;

                lblGrade.SetBounds(pad, 50, halfW, 16);
                _txtGradeLevel.SetBounds(pad, 68, halfW, 36);

                lblSection.SetBounds(pad + halfW + gap, 50, halfW, 16);
                _cboSection.SetBounds(pad + halfW + gap, 68, halfW, 36);

                lblSY.SetBounds(pad, 108, halfW, 16);
                txtSY.SetBounds(pad, 126, halfW, 36);

                lblEnrollType.SetBounds(pad + halfW + gap, 108, halfW, 16);
                _cboEnrollType.SetBounds(pad + halfW + gap, 126, halfW, 36);
            };

            // Payment Method card
            var cardPay = BuildSmallCard("🧾  Payment Method", 170, 240, leftCol);

            _btnCash  = MakePayMethodBtn("💵  Cash",   true);
            _btnGcash = MakePayMethodBtn("📱  GCash",  false);
            _btnCard  = MakePayMethodBtn("💳  Card",   false);
            cardPay.Controls.Add(_btnCash);
            cardPay.Controls.Add(_btnGcash);
            cardPay.Controls.Add(_btnCard);

            _btnCash.Click  += (s, e) => SetPayMethod("Cash",  _btnCash);
            _btnGcash.Click += (s, e) => SetPayMethod("GCash", _btnGcash);
            _btnCard.Click  += (s, e) => SetPayMethod("Card",  _btnCard);

            var lblAmount = UIHelper.MakeFieldLabel("Amount Tendered"); cardPay.Controls.Add(lblAmount);
            var lblOR = UIHelper.MakeFieldLabel("Official Receipt No."); cardPay.Controls.Add(lblOR);

            _txtAmountTendered = UIHelper.MakeTextBox("0.00");
            _txtAmountTendered.Height = 36;
            cardPay.Controls.Add(_txtAmountTendered);

            _txtORNumber       = UIHelper.MakeTextBox("OR-2025-XXXXX");
            _txtORNumber.Height = 36;
            cardPay.Controls.Add(_txtORNumber);

            var lblDate = UIHelper.MakeFieldLabel("Payment Date"); cardPay.Controls.Add(lblDate);
            var lblCashier = UIHelper.MakeFieldLabel("Cashier Name"); cardPay.Controls.Add(lblCashier);

            _dtpPaymentDate = UIHelper.MakeDatePicker();
            _dtpPaymentDate.Height = 36;
            cardPay.Controls.Add(_dtpPaymentDate);

            _txtCashierName = UIHelper.MakeTextBox("Cashier on duty");
            _txtCashierName.Height = 36;
            cardPay.Controls.Add(_txtCashierName);

            cardPay.Resize += (s, e) =>
            {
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
            };

            leftCol.Resize += (s, e) =>
            {
                cardReg.Width = leftCol.Width;
                cardPay.Top = 170;
                cardPay.Width = leftCol.Width;
            };

            // ── Right column — Fee Assessment ────────────────────────────
            var cardFee = BuildSmallCard("🧮  Fee Assessment", 0, 420, rightCol);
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

            // Dashed separator
            var sep = new Panel { Top = fy, Left = 12, Height = 1, BackColor = Palette.Border };
            sep.Width = 300; cardFee.Controls.Add(sep); cardFee.Resize += (s, e) => sep.Width = cardFee.Width - 24;
            fy += 10;

            // Total row
            var lblTotalLbl = new Label { Text = "Total Due", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Palette.TextPrimary, BackColor = Color.Transparent, Left = 12, Top = fy, AutoSize = true };
            _lblTotal = new Label
            {
                Text      = net <= 0 ? "₱0.00  (Covered)" : "₱" + net.ToString("N2"),
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Palette.Maroon,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Top       = fy - 2
            };
            cardFee.Controls.Add(lblTotalLbl);
            cardFee.Controls.Add(_lblTotal);
            cardFee.Resize += (s, e) => _lblTotal.Left = cardFee.Width - _lblTotal.PreferredWidth - 12;

            fy += 36;
            var btnPost = UIHelper.MakeSuccessBtn("🖨  Post Payment & Print OR", 260);
            btnPost.Top   = fy;
            btnPost.Left  = 12;
            btnPost.Click += BtnPostPayment_Click;
            cardFee.Controls.Add(btnPost);
            cardFee.Resize += (s, e) => btnPost.Width = cardFee.Width - 24;

            rightCol.Resize += (s, e) =>
            {
                cardFee.Width = rightCol.Width;
            };

            _flow.Controls.Add(cols);

            // ── Footer ───────────────────────────────────────────────────
            var footer = AddFooter("← Back", "Requirements", "Proceed to Uniform & ID →", "Uniform");
            footer.Tag = "footer";
            _flow.Controls.Add(footer);

            // ── Trigger layout on show + resize ──────────────────────────
            VisibleChanged += (s, e) => { if (Visible) DoLayout(); };
            _scroll.Resize  += (s, e) =>
            {
                int w = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
                _flow.Width = w;
                foreach (Control c in _flow.Controls) c.Width = w;
                DoLayout();
            };
        }

        private void DoLayout()
        {
            if (_scroll == null || _flow == null) return;
            int avail = _flow.Width;
            if (avail <= 10) return;

            Panel cols = null;
            Panel footer = null;

            foreach (Control c in _flow.Controls)
            {
                if (c is Panel p)
                {
                    if (p.Tag as string == "cols") cols = p;
                    else if (p.Tag as string == "footer") footer = p;
                }
            }

            if (cols != null)
            {
                cols.Width = avail;
            }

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
                row.Width  = card.Width - 24;
                lblA.Left  = row.Width - lblA.PreferredWidth;
            };
            row.Width = 310;
            lblA.Left = row.Width - lblA.PreferredWidth;
            row.Paint += (s, e) =>
            {
                using (var pen = new Pen(Palette.Border, 1))
                    e.Graphics.DrawLine(pen, 0, 25, row.Width, 25);
            };
        }

        private void BtnPostPayment_Click(object sender, EventArgs e)
        {
            if (_main.CurrentEnrollmentId == null)
            {
                MessageBox.Show("No active enrollment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                EnrollmentDAL.UpdateEnrollmentStep(_main.CurrentEnrollmentId.Value, 5, "Enrolled");
                string section = _cboSection.SelectedIndex > 0 ? _cboSection.SelectedItem.ToString() : null;
                if (section != null)
                    EnrollmentDAL.AssignSection(_main.CurrentEnrollmentId.Value, section);

                MessageBox.Show("Payment posted successfully! Student is now enrolled.\n\nProceeding to Uniform & ID stage.", "Payment Posted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _main.ShowPanel("Uniform");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetPayMethod(string method, Button activeBtn)
        {
            _paymentMethod = method;
            foreach (var b in new[] { _btnCash, _btnGcash, _btnCard })
            {
                b.BackColor = Palette.Background;
                b.ForeColor = Palette.TextPrimary;
                b.FlatAppearance.BorderSize  = 1;
                b.FlatAppearance.BorderColor = Palette.Border;
            }
            activeBtn.BackColor = Palette.Maroon;
            activeBtn.ForeColor = Color.White;
            activeBtn.FlatAppearance.BorderColor = Palette.Maroon;
        }

        private Button MakePayMethodBtn(string text, bool active)
        {
            var b = new Button
            {
                Text      = text,
                Font      = Palette.FontBase,
                BackColor = active ? Palette.Maroon : Palette.Background,
                ForeColor = active ? Color.White    : Palette.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Height    = 34
            };
            b.FlatAppearance.BorderSize  = 1;
            b.FlatAppearance.BorderColor = active ? Palette.Maroon : Palette.Border;
            return b;
        }

        private Panel BuildSmallCard(string title, int top, int height, Panel parent)
        {
            var card = new Panel { Top = top, Left = 0, Height = height, BackColor = Palette.Surface };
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
            card.Dock   = DockStyle.None;
            card.Width  = parent.Width;
            parent.Controls.Add(card);
            parent.Resize += (s, e) => card.Width = parent.Width;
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

            var btnNext = UIHelper.MakePrimaryBtn(nextText, 260);
            btnNext.Height = 38; btnNext.Top = 9;
            btnNext.Click += (s, e) => _main.ShowPanel(nextScreen);

            footer.Controls.Add(btnBack);
            footer.Controls.Add(btnNext);
            return footer;
        }
    }
}
