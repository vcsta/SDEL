using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class ApplicationForm
    {
        private System.ComponentModel.IContainer components = null;

        // Container panels
        private System.Windows.Forms.Panel stepBar;
        private System.Windows.Forms.Panel scroll;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Panel footer;

        // Step bar sub-panels
        private System.Windows.Forms.Panel pnlStepBarTop;
        private System.Windows.Forms.Panel pnlStepBarBottom;
        private System.Windows.Forms.Label lblFormTitle;
        private StepProgressControl stepProgress;

        // Form buttons
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSubmit;

        // Card title labels
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard3Title;

        // Card 1 — Personal Information
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox _txtLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox _txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox _txtMiddleName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.DateTimePicker _dtpDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox _cboGender;
        private System.Windows.Forms.Label lblLRN;
        private System.Windows.Forms.TextBox _txtLRN;

        // Card 2 — Enrollment Details
        private System.Windows.Forms.Label lblGradeLevel;
        private System.Windows.Forms.ComboBox _cboGradeLevel;
        private System.Windows.Forms.Label lblStrand;
        private System.Windows.Forms.ComboBox _cboStrand;
        private System.Windows.Forms.Label lblStudentType;
        private System.Windows.Forms.ComboBox _cboStudentType;
        private System.Windows.Forms.Label lblPreviousSchool;
        private System.Windows.Forms.TextBox _txtPreviousSchool;
        private System.Windows.Forms.Label lblLastYearLevel;
        private System.Windows.Forms.TextBox _txtLastYearLevel;

        // Card 3 — Guardian & Contact Information
        private System.Windows.Forms.Label lblGuardian;
        private System.Windows.Forms.TextBox _txtGuardian;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox _txtContact;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox _txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox _txtAddress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void pnlStepBarTop_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            using (var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(230, 225, 220), 1))
                e.Graphics.DrawLine(pen, 0, pnlStepBarTop.Height - 1,
                                          pnlStepBarTop.Width, pnlStepBarTop.Height - 1);
        }

        private void InitializeComponent()
        {
            this.stepBar = new System.Windows.Forms.Panel();
            this.pnlStepBarTop = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlStepBarBottom = new System.Windows.Forms.Panel();
            this.stepProgress = new CSFEnrollmentSystem.Forms.StepProgressControl();
            this.scroll = new System.Windows.Forms.Panel();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this._txtLastName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this._txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this._txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this._dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this._cboGender = new System.Windows.Forms.ComboBox();
            this.lblLRN = new System.Windows.Forms.Label();
            this._txtLRN = new System.Windows.Forms.TextBox();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblGradeLevel = new System.Windows.Forms.Label();
            this._cboGradeLevel = new System.Windows.Forms.ComboBox();
            this.lblStrand = new System.Windows.Forms.Label();
            this._cboStrand = new System.Windows.Forms.ComboBox();
            this.lblStudentType = new System.Windows.Forms.Label();
            this._cboStudentType = new System.Windows.Forms.ComboBox();
            this.lblPreviousSchool = new System.Windows.Forms.Label();
            this._txtPreviousSchool = new System.Windows.Forms.TextBox();
            this.lblLastYearLevel = new System.Windows.Forms.Label();
            this._txtLastYearLevel = new System.Windows.Forms.TextBox();
            this.card3 = new System.Windows.Forms.Panel();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblGuardian = new System.Windows.Forms.Label();
            this._txtGuardian = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this._txtContact = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this._txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this._txtAddress = new System.Windows.Forms.TextBox();
            this.footer = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.stepBar.SuspendLayout();
            this.pnlStepBarTop.SuspendLayout();
            this.pnlStepBarBottom.SuspendLayout();
            this.scroll.SuspendLayout();
            this.flow.SuspendLayout();
            this.card1.SuspendLayout();
            this.card2.SuspendLayout();
            this.card3.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // stepBar
            // 
            this.stepBar.BackColor = System.Drawing.Color.White;
            this.stepBar.Controls.Add(this.pnlStepBarTop);
            this.stepBar.Controls.Add(this.pnlStepBarBottom);
            this.stepBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stepBar.Location = new System.Drawing.Point(0, 0);
            this.stepBar.Name = "stepBar";
            this.stepBar.Size = new System.Drawing.Size(2061, 220);
            this.stepBar.TabIndex = 0;
            // 
            // pnlStepBarTop
            // 
            this.pnlStepBarTop.BackColor = System.Drawing.Color.White;
            this.pnlStepBarTop.Controls.Add(this.lblFormTitle);
            this.pnlStepBarTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStepBarTop.Location = new System.Drawing.Point(0, 0);
            this.pnlStepBarTop.Name = "pnlStepBarTop";
            this.pnlStepBarTop.Size = new System.Drawing.Size(2061, 78);
            this.pnlStepBarTop.TabIndex = 0;
            this.pnlStepBarTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStepBarTop_Paint);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblFormTitle.Location = new System.Drawing.Point(48, 9);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(651, 59);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Stage 1 — Application Form";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStepBarBottom
            // 
            this.pnlStepBarBottom.BackColor = System.Drawing.Color.White;
            this.pnlStepBarBottom.Controls.Add(this.stepProgress);
            this.pnlStepBarBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStepBarBottom.Location = new System.Drawing.Point(0, 0);
            this.pnlStepBarBottom.Name = "pnlStepBarBottom";
            this.pnlStepBarBottom.Size = new System.Drawing.Size(2061, 220);
            this.pnlStepBarBottom.TabIndex = 1;
            // 
            // stepProgress
            // 
            this.stepProgress.ActiveStep = 1;
            this.stepProgress.BackColor = System.Drawing.Color.White;
            this.stepProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stepProgress.Location = new System.Drawing.Point(0, 0);
            this.stepProgress.Name = "stepProgress";
            this.stepProgress.Size = new System.Drawing.Size(2061, 220);
            this.stepProgress.TabIndex = 0;
            this.stepProgress.Click += new System.EventHandler(this.stepProgress_Click_1);
            // 
            // scroll
            // 
            this.scroll.AutoScroll = true;
            this.scroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.scroll.Controls.Add(this.flow);
            this.scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scroll.Location = new System.Drawing.Point(0, 220);
            this.scroll.Name = "scroll";
            this.scroll.Padding = new System.Windows.Forms.Padding(55, 26, 55, 26);
            this.scroll.Size = new System.Drawing.Size(2061, 1012);
            this.scroll.TabIndex = 1;
            // 
            // flow
            // 
            this.flow.AutoSize = true;
            this.flow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flow.Controls.Add(this.card1);
            this.flow.Controls.Add(this.card2);
            this.flow.Controls.Add(this.card3);
            this.flow.Controls.Add(this.footer);
            this.flow.Dock = System.Windows.Forms.DockStyle.Top;
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.Location = new System.Drawing.Point(55, 26);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(1925, 1054);
            this.flow.TabIndex = 0;
            this.flow.WrapContents = false;
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.Controls.Add(this.lblCard1Title);
            this.card1.Controls.Add(this.lblLastName);
            this.card1.Controls.Add(this._txtLastName);
            this.card1.Controls.Add(this.lblFirstName);
            this.card1.Controls.Add(this._txtFirstName);
            this.card1.Controls.Add(this.lblMiddleName);
            this.card1.Controls.Add(this._txtMiddleName);
            this.card1.Controls.Add(this.lblDOB);
            this.card1.Controls.Add(this._dtpDOB);
            this.card1.Controls.Add(this.lblGender);
            this.card1.Controls.Add(this._cboGender);
            this.card1.Controls.Add(this.lblLRN);
            this.card1.Controls.Add(this._txtLRN);
            this.card1.Location = new System.Drawing.Point(0, 0);
            this.card1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.card1.Name = "card1";
            this.card1.Size = new System.Drawing.Size(1951, 303);
            this.card1.TabIndex = 0;
            // 
            // lblCard1Title
            // 
            this.lblCard1Title.BackColor = System.Drawing.Color.White;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 11.9F, System.Drawing.FontStyle.Bold);
            this.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCard1Title.Location = new System.Drawing.Point(39, 0);
            this.lblCard1Title.Name = "lblCard1Title";
            this.lblCard1Title.Size = new System.Drawing.Size(813, 57);
            this.lblCard1Title.TabIndex = 20;
            this.lblCard1Title.Text = "Personal Information";
            this.lblCard1Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLastName
            // 
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblLastName.Location = new System.Drawing.Point(39, 76);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(607, 23);
            this.lblLastName.TabIndex = 0;
            this.lblLastName.Text = "Last Name *";
            this.lblLastName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtLastName
            // 
            this._txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLastName.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtLastName.Location = new System.Drawing.Point(39, 107);
            this._txtLastName.Name = "_txtLastName";
            this._txtLastName.Size = new System.Drawing.Size(607, 37);
            this._txtLastName.TabIndex = 1;
            // 
            // lblFirstName
            // 
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblFirstName.Location = new System.Drawing.Point(672, 76);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(607, 23);
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Text = "First Name *";
            this.lblFirstName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtFirstName
            // 
            this._txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtFirstName.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtFirstName.Location = new System.Drawing.Point(672, 107);
            this._txtFirstName.Name = "_txtFirstName";
            this._txtFirstName.Size = new System.Drawing.Size(607, 37);
            this._txtFirstName.TabIndex = 3;
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMiddleName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblMiddleName.Location = new System.Drawing.Point(1305, 76);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(607, 23);
            this.lblMiddleName.TabIndex = 4;
            this.lblMiddleName.Text = "Middle Name";
            this.lblMiddleName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtMiddleName
            // 
            this._txtMiddleName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtMiddleName.Location = new System.Drawing.Point(1305, 107);
            this._txtMiddleName.Name = "_txtMiddleName";
            this._txtMiddleName.Size = new System.Drawing.Size(607, 37);
            this._txtMiddleName.TabIndex = 5;
            // 
            // lblDOB
            // 
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDOB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblDOB.Location = new System.Drawing.Point(39, 180);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(607, 23);
            this.lblDOB.TabIndex = 6;
            this.lblDOB.Text = "Date of Birth *";
            this.lblDOB.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _dtpDOB
            // 
            this._dtpDOB.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._dtpDOB.Location = new System.Drawing.Point(39, 211);
            this._dtpDOB.Name = "_dtpDOB";
            this._dtpDOB.Size = new System.Drawing.Size(607, 37);
            this._dtpDOB.TabIndex = 7;
            // 
            // lblGender
            // 
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblGender.Location = new System.Drawing.Point(672, 180);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(607, 23);
            this.lblGender.TabIndex = 8;
            this.lblGender.Text = "Gender *";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _cboGender
            // 
            this._cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboGender.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._cboGender.Items.AddRange(new object[] {
            "— Select —",
            "Male",
            "Female",
            "Other"});
            this._cboGender.Location = new System.Drawing.Point(672, 211);
            this._cboGender.Name = "_cboGender";
            this._cboGender.Size = new System.Drawing.Size(607, 38);
            this._cboGender.TabIndex = 9;
            // 
            // lblLRN
            // 
            this.lblLRN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLRN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblLRN.Location = new System.Drawing.Point(1305, 180);
            this.lblLRN.Name = "lblLRN";
            this.lblLRN.Size = new System.Drawing.Size(607, 23);
            this.lblLRN.TabIndex = 10;
            this.lblLRN.Text = "LRN (if existing)";
            this.lblLRN.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtLRN
            // 
            this._txtLRN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLRN.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtLRN.Location = new System.Drawing.Point(1305, 211);
            this._txtLRN.Name = "_txtLRN";
            this._txtLRN.Size = new System.Drawing.Size(607, 37);
            this._txtLRN.TabIndex = 11;
            // 
            // card2
            // 
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.Controls.Add(this.lblCard2Title);
            this.card2.Controls.Add(this.lblGradeLevel);
            this.card2.Controls.Add(this._cboGradeLevel);
            this.card2.Controls.Add(this.lblStrand);
            this.card2.Controls.Add(this._cboStrand);
            this.card2.Controls.Add(this.lblStudentType);
            this.card2.Controls.Add(this._cboStudentType);
            this.card2.Controls.Add(this.lblPreviousSchool);
            this.card2.Controls.Add(this._txtPreviousSchool);
            this.card2.Controls.Add(this.lblLastYearLevel);
            this.card2.Controls.Add(this._txtLastYearLevel);
            this.card2.Location = new System.Drawing.Point(0, 321);
            this.card2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.card2.Name = "card2";
            this.card2.Size = new System.Drawing.Size(1951, 303);
            this.card2.TabIndex = 1;
            // 
            // lblCard2Title
            // 
            this.lblCard2Title.BackColor = System.Drawing.Color.White;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 11.9F, System.Drawing.FontStyle.Bold);
            this.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCard2Title.Location = new System.Drawing.Point(39, 0);
            this.lblCard2Title.Name = "lblCard2Title";
            this.lblCard2Title.Size = new System.Drawing.Size(813, 57);
            this.lblCard2Title.TabIndex = 20;
            this.lblCard2Title.Text = "Enrollment Details";
            this.lblCard2Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGradeLevel
            // 
            this.lblGradeLevel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGradeLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblGradeLevel.Location = new System.Drawing.Point(39, 76);
            this.lblGradeLevel.Name = "lblGradeLevel";
            this.lblGradeLevel.Size = new System.Drawing.Size(607, 23);
            this.lblGradeLevel.TabIndex = 0;
            this.lblGradeLevel.Text = "Grade Level Applying *";
            this.lblGradeLevel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _cboGradeLevel
            // 
            this._cboGradeLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboGradeLevel.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._cboGradeLevel.Items.AddRange(new object[] {
            "— Select —",
            "Kindergarten",
            "Grade 1",
            "Grade 2",
            "Grade 3",
            "Grade 4",
            "Grade 5",
            "Grade 6",
            "Grade 7",
            "Grade 8",
            "Grade 9",
            "Grade 10",
            "Grade 11 (SHS)",
            "Grade 12 (SHS)"});
            this._cboGradeLevel.Location = new System.Drawing.Point(39, 107);
            this._cboGradeLevel.Name = "_cboGradeLevel";
            this._cboGradeLevel.Size = new System.Drawing.Size(607, 38);
            this._cboGradeLevel.TabIndex = 1;
            // 
            // lblStrand
            // 
            this.lblStrand.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblStrand.Location = new System.Drawing.Point(672, 76);
            this.lblStrand.Name = "lblStrand";
            this.lblStrand.Size = new System.Drawing.Size(607, 23);
            this.lblStrand.TabIndex = 2;
            this.lblStrand.Text = "Strand / Track (SHS)";
            this.lblStrand.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _cboStrand
            // 
            this._cboStrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboStrand.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._cboStrand.Items.AddRange(new object[] {
            "— N/A —",
            "ABM",
            "HUMSS",
            "STEM",
            "TVL"});
            this._cboStrand.Location = new System.Drawing.Point(672, 107);
            this._cboStrand.Name = "_cboStrand";
            this._cboStrand.Size = new System.Drawing.Size(607, 38);
            this._cboStrand.TabIndex = 3;
            // 
            // lblStudentType
            // 
            this.lblStudentType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblStudentType.Location = new System.Drawing.Point(1305, 76);
            this.lblStudentType.Name = "lblStudentType";
            this.lblStudentType.Size = new System.Drawing.Size(607, 23);
            this.lblStudentType.TabIndex = 4;
            this.lblStudentType.Text = "Student Type *";
            this.lblStudentType.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _cboStudentType
            // 
            this._cboStudentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboStudentType.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._cboStudentType.Items.AddRange(new object[] {
            "New Student",
            "Old Student",
            "Transferee"});
            this._cboStudentType.Location = new System.Drawing.Point(1305, 107);
            this._cboStudentType.Name = "_cboStudentType";
            this._cboStudentType.Size = new System.Drawing.Size(607, 38);
            this._cboStudentType.TabIndex = 5;
            // 
            // lblPreviousSchool
            // 
            this.lblPreviousSchool.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPreviousSchool.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblPreviousSchool.Location = new System.Drawing.Point(39, 180);
            this.lblPreviousSchool.Name = "lblPreviousSchool";
            this.lblPreviousSchool.Size = new System.Drawing.Size(1171, 23);
            this.lblPreviousSchool.TabIndex = 6;
            this.lblPreviousSchool.Tag = "prev";
            this.lblPreviousSchool.Text = "Previous School";
            this.lblPreviousSchool.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtPreviousSchool
            // 
            this._txtPreviousSchool.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtPreviousSchool.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtPreviousSchool.Location = new System.Drawing.Point(39, 211);
            this._txtPreviousSchool.Name = "_txtPreviousSchool";
            this._txtPreviousSchool.Size = new System.Drawing.Size(1149, 37);
            this._txtPreviousSchool.TabIndex = 7;
            // 
            // lblLastYearLevel
            // 
            this.lblLastYearLevel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastYearLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblLastYearLevel.Location = new System.Drawing.Point(1173, 180);
            this.lblLastYearLevel.Name = "lblLastYearLevel";
            this.lblLastYearLevel.Size = new System.Drawing.Size(738, 23);
            this.lblLastYearLevel.TabIndex = 8;
            this.lblLastYearLevel.Tag = "last";
            this.lblLastYearLevel.Text = "Last Grade / Year Completed";
            this.lblLastYearLevel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtLastYearLevel
            // 
            this._txtLastYearLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLastYearLevel.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtLastYearLevel.Location = new System.Drawing.Point(1173, 211);
            this._txtLastYearLevel.Name = "_txtLastYearLevel";
            this._txtLastYearLevel.Size = new System.Drawing.Size(738, 37);
            this._txtLastYearLevel.TabIndex = 9;
            // 
            // card3
            // 
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.Controls.Add(this.lblCard3Title);
            this.card3.Controls.Add(this.lblGuardian);
            this.card3.Controls.Add(this._txtGuardian);
            this.card3.Controls.Add(this.lblContact);
            this.card3.Controls.Add(this._txtContact);
            this.card3.Controls.Add(this.lblEmail);
            this.card3.Controls.Add(this._txtEmail);
            this.card3.Controls.Add(this.lblAddress);
            this.card3.Controls.Add(this._txtAddress);
            this.card3.Location = new System.Drawing.Point(0, 642);
            this.card3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.card3.Name = "card3";
            this.card3.Size = new System.Drawing.Size(1951, 303);
            this.card3.TabIndex = 2;
            // 
            // lblCard3Title
            // 
            this.lblCard3Title.BackColor = System.Drawing.Color.White;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 11.9F, System.Drawing.FontStyle.Bold);
            this.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCard3Title.Location = new System.Drawing.Point(39, 0);
            this.lblCard3Title.Name = "lblCard3Title";
            this.lblCard3Title.Size = new System.Drawing.Size(813, 57);
            this.lblCard3Title.TabIndex = 20;
            this.lblCard3Title.Text = "Guardian & Contact Information";
            this.lblCard3Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGuardian
            // 
            this.lblGuardian.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGuardian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblGuardian.Location = new System.Drawing.Point(39, 76);
            this.lblGuardian.Name = "lblGuardian";
            this.lblGuardian.Size = new System.Drawing.Size(607, 23);
            this.lblGuardian.TabIndex = 0;
            this.lblGuardian.Text = "Parent / Guardian Name *";
            this.lblGuardian.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtGuardian
            // 
            this._txtGuardian.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtGuardian.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtGuardian.Location = new System.Drawing.Point(39, 107);
            this._txtGuardian.Name = "_txtGuardian";
            this._txtGuardian.Size = new System.Drawing.Size(607, 37);
            this._txtGuardian.TabIndex = 1;
            // 
            // lblContact
            // 
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblContact.Location = new System.Drawing.Point(672, 76);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(607, 23);
            this.lblContact.TabIndex = 2;
            this.lblContact.Text = "Contact Number *";
            this.lblContact.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtContact
            // 
            this._txtContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtContact.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtContact.Location = new System.Drawing.Point(672, 107);
            this._txtContact.Name = "_txtContact";
            this._txtContact.Size = new System.Drawing.Size(607, 37);
            this._txtContact.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblEmail.Location = new System.Drawing.Point(1305, 76);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(607, 23);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email Address";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtEmail
            // 
            this._txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtEmail.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtEmail.Location = new System.Drawing.Point(1305, 107);
            this._txtEmail.Name = "_txtEmail";
            this._txtEmail.Size = new System.Drawing.Size(607, 37);
            this._txtEmail.TabIndex = 5;
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(95)))), ((int)(((byte)(90)))));
            this.lblAddress.Location = new System.Drawing.Point(39, 180);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(1873, 23);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Home Address *";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtAddress
            // 
            this._txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtAddress.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this._txtAddress.Location = new System.Drawing.Point(39, 211);
            this._txtAddress.Name = "_txtAddress";
            this._txtAddress.Size = new System.Drawing.Size(1873, 37);
            this._txtAddress.TabIndex = 7;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.footer.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this.btnSubmit);
            this.footer.Location = new System.Drawing.Point(0, 973);
            this.footer.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(1951, 81);
            this.footer.TabIndex = 3;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11.2F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.btnBack.Location = new System.Drawing.Point(18, 19);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(147, 50);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 11.9F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(1472, 28);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(439, 50);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "Submit to Guidance Counselor";
            this.btnSubmit.UseVisualStyleBackColor = false;
            // 
            // ApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(2061, 1232);
            this.Controls.Add(this.scroll);
            this.Controls.Add(this.stepBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ApplicationForm";
            this.Text = "Stage 1 — Application Form";
            this.stepBar.ResumeLayout(false);
            this.pnlStepBarTop.ResumeLayout(false);
            this.pnlStepBarBottom.ResumeLayout(false);
            this.scroll.ResumeLayout(false);
            this.scroll.PerformLayout();
            this.flow.ResumeLayout(false);
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}