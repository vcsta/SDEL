using System;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class TestingForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Layout containers
        private System.Windows.Forms.Panel stepBar;
        private System.Windows.Forms.Panel _scroll;
        private System.Windows.Forms.FlowLayoutPanel _flow;

        // ── Step bar child labels (visible in designer)
        private System.Windows.Forms.Label lblStep1Circle;
        private System.Windows.Forms.Label lblStep1Text;
        private System.Windows.Forms.Label lblStep2Circle;
        private System.Windows.Forms.Label lblStep2Text;
        private System.Windows.Forms.Label lblStep3Circle;
        private System.Windows.Forms.Label lblStep3Text;
        private System.Windows.Forms.Label lblStep4Circle;
        private System.Windows.Forms.Label lblStep4Text;
        private System.Windows.Forms.Label lblStep5Circle;
        private System.Windows.Forms.Label lblStep5Text;

        // ── Alert banner
        private System.Windows.Forms.Panel alert;

        // ── Stat cards row
        private System.Windows.Forms.Panel statRow;

        private System.Windows.Forms.Panel statCard1;
        private System.Windows.Forms.Label _lblStatGradeValue;
        private System.Windows.Forms.Label lblStatGradeLabel;

        private System.Windows.Forms.Panel statCard2;
        private System.Windows.Forms.Label _lblStatFeeValue;
        private System.Windows.Forms.Label _lblStatFeeLabel;

        private System.Windows.Forms.Panel statCard3;
        private System.Windows.Forms.Label lblStatStatusValue;
        private System.Windows.Forms.Label lblStatStatusLabel;

        // ── Examination Process card
        private System.Windows.Forms.Panel cardSteps;
        private System.Windows.Forms.Label lblCardStepsTitle;
        private System.Windows.Forms.DataGridView _dgvSteps;

        // ── Exam Result Entry card
        private System.Windows.Forms.Panel cardResult;
        private System.Windows.Forms.Label lblCardResultTitle;
        private System.Windows.Forms.Label lblExamDate;
        private System.Windows.Forms.DateTimePicker _dtpExamDate;
        private System.Windows.Forms.Label lblRawScore;
        private System.Windows.Forms.TextBox _txtRawScore;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.ComboBox _cboResult;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox _txtRemarks;
        private System.Windows.Forms.Label _lblStatusBadge;
        private System.Windows.Forms.Button btnSave;

        // ── Footer
        private System.Windows.Forms.Panel footer;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button _btnProceed;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.stepBar = new System.Windows.Forms.Panel();
            this.lblStep1Circle = new System.Windows.Forms.Label();
            this.lblStep1Text = new System.Windows.Forms.Label();
            this.lblStep2Circle = new System.Windows.Forms.Label();
            this.lblStep2Text = new System.Windows.Forms.Label();
            this.lblStep3Circle = new System.Windows.Forms.Label();
            this.lblStep3Text = new System.Windows.Forms.Label();
            this.lblStep4Circle = new System.Windows.Forms.Label();
            this.lblStep4Text = new System.Windows.Forms.Label();
            this.lblStep5Circle = new System.Windows.Forms.Label();
            this.lblStep5Text = new System.Windows.Forms.Label();
            this._scroll = new System.Windows.Forms.Panel();
            this._flow = new System.Windows.Forms.FlowLayoutPanel();
            this.alert = new System.Windows.Forms.Panel();
            this.statRow = new System.Windows.Forms.Panel();
            this.statCard1 = new System.Windows.Forms.Panel();
            this._lblStatGradeValue = new System.Windows.Forms.Label();
            this.lblStatGradeLabel = new System.Windows.Forms.Label();
            this.statCard2 = new System.Windows.Forms.Panel();
            this._lblStatFeeValue = new System.Windows.Forms.Label();
            this._lblStatFeeLabel = new System.Windows.Forms.Label();
            this.statCard3 = new System.Windows.Forms.Panel();
            this.lblStatStatusValue = new System.Windows.Forms.Label();
            this.lblStatStatusLabel = new System.Windows.Forms.Label();
            this.cardSteps = new System.Windows.Forms.Panel();
            this.lblCardStepsTitle = new System.Windows.Forms.Label();
            this._dgvSteps = new System.Windows.Forms.DataGridView();
            this.cardResult = new System.Windows.Forms.Panel();
            this.lblCardResultTitle = new System.Windows.Forms.Label();
            this.lblExamDate = new System.Windows.Forms.Label();
            this._dtpExamDate = new System.Windows.Forms.DateTimePicker();
            this.lblRawScore = new System.Windows.Forms.Label();
            this._txtRawScore = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this._cboResult = new System.Windows.Forms.ComboBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this._txtRemarks = new System.Windows.Forms.TextBox();
            this._lblStatusBadge = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.footer = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this._btnProceed = new System.Windows.Forms.Button();
            this.stepBar.SuspendLayout();
            this._scroll.SuspendLayout();
            this._flow.SuspendLayout();
            this.statRow.SuspendLayout();
            this.statCard1.SuspendLayout();
            this.statCard2.SuspendLayout();
            this.statCard3.SuspendLayout();
            this.cardSteps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvSteps)).BeginInit();
            this.cardResult.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // stepBar
            // 
            this.stepBar.BackColor = System.Drawing.Color.White;
            this.stepBar.Controls.Add(this.lblStep1Circle);
            this.stepBar.Controls.Add(this.lblStep1Text);
            this.stepBar.Controls.Add(this.lblStep2Circle);
            this.stepBar.Controls.Add(this.lblStep2Text);
            this.stepBar.Controls.Add(this.lblStep3Circle);
            this.stepBar.Controls.Add(this.lblStep3Text);
            this.stepBar.Controls.Add(this.lblStep4Circle);
            this.stepBar.Controls.Add(this.lblStep4Text);
            this.stepBar.Controls.Add(this.lblStep5Circle);
            this.stepBar.Controls.Add(this.lblStep5Text);
            this.stepBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stepBar.Location = new System.Drawing.Point(0, 0);
            this.stepBar.Name = "stepBar";
            this.stepBar.Size = new System.Drawing.Size(1600, 96);
            this.stepBar.TabIndex = 0;
            this.stepBar.Paint += new System.Windows.Forms.PaintEventHandler(this.stepBar_Paint);
            // 
            // lblStep1Circle
            // 
            this.lblStep1Circle.Location = new System.Drawing.Point(144, 22);
            this.lblStep1Circle.Name = "lblStep1Circle";
            this.lblStep1Circle.Size = new System.Drawing.Size(100, 23);
            this.lblStep1Circle.TabIndex = 0;
            // 
            // lblStep1Text
            // 
            this.lblStep1Text.Location = new System.Drawing.Point(100, 62);
            this.lblStep1Text.Name = "lblStep1Text";
            this.lblStep1Text.Size = new System.Drawing.Size(100, 23);
            this.lblStep1Text.TabIndex = 1;
            // 
            // lblStep2Circle
            // 
            this.lblStep2Circle.Location = new System.Drawing.Point(464, 22);
            this.lblStep2Circle.Name = "lblStep2Circle";
            this.lblStep2Circle.Size = new System.Drawing.Size(100, 23);
            this.lblStep2Circle.TabIndex = 2;
            // 
            // lblStep2Text
            // 
            this.lblStep2Text.Location = new System.Drawing.Point(420, 62);
            this.lblStep2Text.Name = "lblStep2Text";
            this.lblStep2Text.Size = new System.Drawing.Size(100, 23);
            this.lblStep2Text.TabIndex = 3;
            // 
            // lblStep3Circle
            // 
            this.lblStep3Circle.Location = new System.Drawing.Point(784, 22);
            this.lblStep3Circle.Name = "lblStep3Circle";
            this.lblStep3Circle.Size = new System.Drawing.Size(100, 23);
            this.lblStep3Circle.TabIndex = 4;
            // 
            // lblStep3Text
            // 
            this.lblStep3Text.Location = new System.Drawing.Point(740, 62);
            this.lblStep3Text.Name = "lblStep3Text";
            this.lblStep3Text.Size = new System.Drawing.Size(100, 23);
            this.lblStep3Text.TabIndex = 5;
            // 
            // lblStep4Circle
            // 
            this.lblStep4Circle.Location = new System.Drawing.Point(1104, 22);
            this.lblStep4Circle.Name = "lblStep4Circle";
            this.lblStep4Circle.Size = new System.Drawing.Size(100, 23);
            this.lblStep4Circle.TabIndex = 6;
            // 
            // lblStep4Text
            // 
            this.lblStep4Text.Location = new System.Drawing.Point(1060, 62);
            this.lblStep4Text.Name = "lblStep4Text";
            this.lblStep4Text.Size = new System.Drawing.Size(100, 23);
            this.lblStep4Text.TabIndex = 7;
            // 
            // lblStep5Circle
            // 
            this.lblStep5Circle.Location = new System.Drawing.Point(1424, 22);
            this.lblStep5Circle.Name = "lblStep5Circle";
            this.lblStep5Circle.Size = new System.Drawing.Size(100, 23);
            this.lblStep5Circle.TabIndex = 8;
            // 
            // lblStep5Text
            // 
            this.lblStep5Text.Location = new System.Drawing.Point(1380, 62);
            this.lblStep5Text.Name = "lblStep5Text";
            this.lblStep5Text.Size = new System.Drawing.Size(100, 23);
            this.lblStep5Text.TabIndex = 9;
            // 
            // _scroll
            // 
            this._scroll.AutoScroll = true;
            this._scroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._scroll.Controls.Add(this._flow);
            this._scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scroll.Location = new System.Drawing.Point(0, 96);
            this._scroll.Name = "_scroll";
            this._scroll.Padding = new System.Windows.Forms.Padding(36, 24, 36, 24);
            this._scroll.Size = new System.Drawing.Size(1600, 1104);
            this._scroll.TabIndex = 1;
            this._scroll.Paint += new System.Windows.Forms.PaintEventHandler(this._scroll_Paint);
            // 
            // _flow
            // 
            this._flow.AutoSize = true;
            this._flow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._flow.Controls.Add(this.alert);
            this._flow.Controls.Add(this.statRow);
            this._flow.Controls.Add(this.cardSteps);
            this._flow.Controls.Add(this.cardResult);
            this._flow.Controls.Add(this.footer);
            this._flow.Dock = System.Windows.Forms.DockStyle.Top;
            this._flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flow.Location = new System.Drawing.Point(36, 24);
            this._flow.Name = "_flow";
            this._flow.Size = new System.Drawing.Size(1528, 942);
            this._flow.TabIndex = 0;
            this._flow.WrapContents = false;
            // 
            // alert
            // 
            this.alert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.alert.Location = new System.Drawing.Point(0, 0);
            this.alert.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(1528, 52);
            this.alert.TabIndex = 0;
            // 
            // statRow
            // 
            this.statRow.Controls.Add(this.statCard1);
            this.statRow.Controls.Add(this.statCard2);
            this.statRow.Controls.Add(this.statCard3);
            this.statRow.Location = new System.Drawing.Point(0, 68);
            this.statRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.statRow.Name = "statRow";
            this.statRow.Size = new System.Drawing.Size(1528, 100);
            this.statRow.TabIndex = 1;
            // 
            // statCard1
            // 
            this.statCard1.BackColor = System.Drawing.Color.White;
            this.statCard1.Controls.Add(this._lblStatGradeValue);
            this.statCard1.Controls.Add(this.lblStatGradeLabel);
            this.statCard1.Location = new System.Drawing.Point(0, 0);
            this.statCard1.Name = "statCard1";
            this.statCard1.Size = new System.Drawing.Size(490, 100);
            this.statCard1.TabIndex = 0;
            // 
            // _lblStatGradeValue
            // 
            this._lblStatGradeValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblStatGradeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this._lblStatGradeValue.Location = new System.Drawing.Point(20, 14);
            this._lblStatGradeValue.Name = "_lblStatGradeValue";
            this._lblStatGradeValue.Size = new System.Drawing.Size(450, 40);
            this._lblStatGradeValue.TabIndex = 0;
            this._lblStatGradeValue.Text = "—";
            // 
            // lblStatGradeLabel
            // 
            this.lblStatGradeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatGradeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatGradeLabel.Location = new System.Drawing.Point(20, 60);
            this.lblStatGradeLabel.Name = "lblStatGradeLabel";
            this.lblStatGradeLabel.Size = new System.Drawing.Size(450, 24);
            this.lblStatGradeLabel.TabIndex = 1;
            this.lblStatGradeLabel.Text = "Applying for Level";
            // 
            // statCard2
            // 
            this.statCard2.BackColor = System.Drawing.Color.White;
            this.statCard2.Controls.Add(this._lblStatFeeValue);
            this.statCard2.Controls.Add(this._lblStatFeeLabel);
            this.statCard2.Location = new System.Drawing.Point(514, 0);
            this.statCard2.Name = "statCard2";
            this.statCard2.Size = new System.Drawing.Size(490, 100);
            this.statCard2.TabIndex = 1;
            // 
            // _lblStatFeeValue
            // 
            this._lblStatFeeValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblStatFeeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this._lblStatFeeValue.Location = new System.Drawing.Point(20, 14);
            this._lblStatFeeValue.Name = "_lblStatFeeValue";
            this._lblStatFeeValue.Size = new System.Drawing.Size(450, 40);
            this._lblStatFeeValue.TabIndex = 0;
            this._lblStatFeeValue.Text = "₱150";
            // 
            // _lblStatFeeLabel
            // 
            this._lblStatFeeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._lblStatFeeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this._lblStatFeeLabel.Location = new System.Drawing.Point(20, 60);
            this._lblStatFeeLabel.Name = "_lblStatFeeLabel";
            this._lblStatFeeLabel.Size = new System.Drawing.Size(450, 24);
            this._lblStatFeeLabel.TabIndex = 1;
            this._lblStatFeeLabel.Text = "Exam Fee (Grades 1–10)";
            // 
            // statCard3
            // 
            this.statCard3.BackColor = System.Drawing.Color.White;
            this.statCard3.Controls.Add(this.lblStatStatusValue);
            this.statCard3.Controls.Add(this.lblStatStatusLabel);
            this.statCard3.Location = new System.Drawing.Point(1028, 0);
            this.statCard3.Name = "statCard3";
            this.statCard3.Size = new System.Drawing.Size(490, 100);
            this.statCard3.TabIndex = 2;
            // 
            // lblStatStatusValue
            // 
            this.lblStatStatusValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatStatusValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.lblStatStatusValue.Location = new System.Drawing.Point(20, 14);
            this.lblStatStatusValue.Name = "lblStatStatusValue";
            this.lblStatStatusValue.Size = new System.Drawing.Size(450, 40);
            this.lblStatStatusValue.TabIndex = 0;
            this.lblStatStatusValue.Text = "Pending";
            // 
            // lblStatStatusLabel
            // 
            this.lblStatStatusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatStatusLabel.Location = new System.Drawing.Point(20, 60);
            this.lblStatStatusLabel.Name = "lblStatStatusLabel";
            this.lblStatStatusLabel.Size = new System.Drawing.Size(450, 24);
            this.lblStatStatusLabel.TabIndex = 1;
            this.lblStatStatusLabel.Text = "Exam Status";
            // 
            // cardSteps
            // 
            this.cardSteps.BackColor = System.Drawing.Color.White;
            this.cardSteps.Controls.Add(this.lblCardStepsTitle);
            this.cardSteps.Controls.Add(this._dgvSteps);
            this.cardSteps.Location = new System.Drawing.Point(0, 184);
            this.cardSteps.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardSteps.Name = "cardSteps";
            this.cardSteps.Size = new System.Drawing.Size(1528, 340);
            this.cardSteps.TabIndex = 2;
            // 
            // lblCardStepsTitle
            // 
            this.lblCardStepsTitle.BackColor = System.Drawing.Color.White;
            this.lblCardStepsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardStepsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardStepsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCardStepsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardStepsTitle.Name = "lblCardStepsTitle";
            this.lblCardStepsTitle.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblCardStepsTitle.Size = new System.Drawing.Size(1528, 48);
            this.lblCardStepsTitle.TabIndex = 0;
            this.lblCardStepsTitle.Text = "   Examination Process";
            this.lblCardStepsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _dgvSteps
            // 
            this._dgvSteps.AllowUserToAddRows = false;
            this._dgvSteps.AllowUserToDeleteRows = false;
            this._dgvSteps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._dgvSteps.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._dgvSteps.Location = new System.Drawing.Point(0, 49);
            this._dgvSteps.Name = "_dgvSteps";
            this._dgvSteps.ReadOnly = true;
            this._dgvSteps.RowHeadersVisible = false;
            this._dgvSteps.RowHeadersWidth = 4;
            this._dgvSteps.RowTemplate.Height = 48;
            this._dgvSteps.Size = new System.Drawing.Size(1528, 290);
            this._dgvSteps.TabIndex = 0;
            // 
            // cardResult
            // 
            this.cardResult.BackColor = System.Drawing.Color.White;
            this.cardResult.Controls.Add(this.lblCardResultTitle);
            this.cardResult.Controls.Add(this.lblExamDate);
            this.cardResult.Controls.Add(this._dtpExamDate);
            this.cardResult.Controls.Add(this.lblRawScore);
            this.cardResult.Controls.Add(this._txtRawScore);
            this.cardResult.Controls.Add(this.lblResult);
            this.cardResult.Controls.Add(this._cboResult);
            this.cardResult.Controls.Add(this.lblRemarks);
            this.cardResult.Controls.Add(this._txtRemarks);
            this.cardResult.Controls.Add(this._lblStatusBadge);
            this.cardResult.Controls.Add(this.btnSave);
            this.cardResult.Location = new System.Drawing.Point(0, 540);
            this.cardResult.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardResult.Name = "cardResult";
            this.cardResult.Size = new System.Drawing.Size(1528, 310);
            this.cardResult.TabIndex = 3;
            // 
            // lblCardResultTitle
            // 
            this.lblCardResultTitle.BackColor = System.Drawing.Color.White;
            this.lblCardResultTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardResultTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardResultTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCardResultTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardResultTitle.Name = "lblCardResultTitle";
            this.lblCardResultTitle.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblCardResultTitle.Size = new System.Drawing.Size(1528, 48);
            this.lblCardResultTitle.TabIndex = 0;
            this.lblCardResultTitle.Text = "   Exam Result Entry  (Registrar / Guidance Use)";
            this.lblCardResultTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExamDate
            // 
            this.lblExamDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblExamDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblExamDate.Location = new System.Drawing.Point(28, 62);
            this.lblExamDate.Name = "lblExamDate";
            this.lblExamDate.Size = new System.Drawing.Size(200, 20);
            this.lblExamDate.TabIndex = 1;
            this.lblExamDate.Text = "Exam Date";
            // 
            // _dtpExamDate
            // 
            this._dtpExamDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._dtpExamDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpExamDate.Location = new System.Drawing.Point(28, 84);
            this._dtpExamDate.Name = "_dtpExamDate";
            this._dtpExamDate.Size = new System.Drawing.Size(290, 37);
            this._dtpExamDate.TabIndex = 1;
            // 
            // lblRawScore
            // 
            this.lblRawScore.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRawScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblRawScore.Location = new System.Drawing.Point(342, 62);
            this.lblRawScore.Name = "lblRawScore";
            this.lblRawScore.Size = new System.Drawing.Size(200, 20);
            this.lblRawScore.TabIndex = 2;
            this.lblRawScore.Text = "Raw Score";
            // 
            // _txtRawScore
            // 
            this._txtRawScore.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._txtRawScore.Location = new System.Drawing.Point(342, 84);
            this._txtRawScore.Name = "_txtRawScore";
            this._txtRawScore.Size = new System.Drawing.Size(290, 37);
            this._txtRawScore.TabIndex = 3;
            // 
            // lblResult
            // 
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblResult.Location = new System.Drawing.Point(656, 62);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(200, 20);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "Result";
            // 
            // _cboResult
            // 
            this._cboResult.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._cboResult.FormattingEnabled = true;
            this._cboResult.Location = new System.Drawing.Point(656, 84);
            this._cboResult.Name = "_cboResult";
            this._cboResult.Size = new System.Drawing.Size(290, 38);
            this._cboResult.TabIndex = 5;
            // 
            // lblRemarks
            // 
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblRemarks.Location = new System.Drawing.Point(28, 140);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(300, 20);
            this.lblRemarks.TabIndex = 6;
            this.lblRemarks.Text = "Remarks / Notes";
            // 
            // _txtRemarks
            // 
            this._txtRemarks.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._txtRemarks.Location = new System.Drawing.Point(28, 162);
            this._txtRemarks.Multiline = true;
            this._txtRemarks.Name = "_txtRemarks";
            this._txtRemarks.Size = new System.Drawing.Size(1472, 60);
            this._txtRemarks.TabIndex = 7;
            // 
            // _lblStatusBadge
            // 
            this._lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(220)))));
            this._lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this._lblStatusBadge.Location = new System.Drawing.Point(28, 242);
            this._lblStatusBadge.Name = "_lblStatusBadge";
            this._lblStatusBadge.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblStatusBadge.Size = new System.Drawing.Size(260, 36);
            this._lblStatusBadge.TabIndex = 8;
            this._lblStatusBadge.Text = "⚠  Awaiting exam result";
            this._lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(1312, 238);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(188, 44);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "💾  Save Result";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.White;
            this.footer.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this._btnProceed);
            this.footer.Location = new System.Drawing.Point(0, 874);
            this.footer.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(1528, 68);
            this.footer.TabIndex = 4;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.btnBack.Location = new System.Drawing.Point(16, 14);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 42);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // _btnProceed
            // 
            this._btnProceed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this._btnProceed.FlatAppearance.BorderSize = 0;
            this._btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnProceed.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._btnProceed.ForeColor = System.Drawing.Color.White;
            this._btnProceed.Location = new System.Drawing.Point(1090, 14);
            this._btnProceed.Name = "_btnProceed";
            this._btnProceed.Size = new System.Drawing.Size(422, 42);
            this._btnProceed.TabIndex = 1;
            this._btnProceed.Text = "Confirm & Proceed to Requirements →";
            this._btnProceed.UseVisualStyleBackColor = false;
            // 
            // TestingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1600, 1200);
            this.Controls.Add(this._scroll);
            this.Controls.Add(this.stepBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TestingForm";
            this.Text = "Stage 2 — Testing & Evaluation";
            this.stepBar.ResumeLayout(false);
            this._scroll.ResumeLayout(false);
            this._scroll.PerformLayout();
            this._flow.ResumeLayout(false);
            this.statRow.ResumeLayout(false);
            this.statCard1.ResumeLayout(false);
            this.statCard2.ResumeLayout(false);
            this.statCard3.ResumeLayout(false);
            this.cardSteps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvSteps)).EndInit();
            this.cardResult.ResumeLayout(false);
            this.cardResult.PerformLayout();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        // Shared helper — positions a step circle label
        private void SetStepCircle(System.Windows.Forms.Label lbl,
            int x, int y, string num, bool activeOrDone, bool done)
        {
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Size = new System.Drawing.Size(32, 32);
            lbl.Name = "lblStep" + num + "Circle";
            lbl.Text = done ? "✓" : num;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9f,
                activeOrDone ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
            lbl.BackColor = activeOrDone
                ? System.Drawing.Color.FromArgb(107, 26, 42)
                : System.Drawing.Color.White;
            lbl.ForeColor = activeOrDone
                ? System.Drawing.Color.White
                : System.Drawing.Color.FromArgb(150, 150, 150);
        }

        // Shared helper — positions a step text label
        private void SetStepText(System.Windows.Forms.Label lbl,
            int x, int y, int w, string text, bool activeOrDone, bool done)
        {
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Size = new System.Drawing.Size(w, 22);
            lbl.Name = "lblStep" + text.Replace(" ", "") + "Text";
            lbl.Text = text;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Font = new System.Drawing.Font("Segoe UI", 8.5f,
                activeOrDone ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
            lbl.BackColor = System.Drawing.Color.White;
            lbl.ForeColor = activeOrDone
                ? System.Drawing.Color.FromArgb(107, 26, 42)
                : System.Drawing.Color.FromArgb(150, 150, 150);
        }
    }
}