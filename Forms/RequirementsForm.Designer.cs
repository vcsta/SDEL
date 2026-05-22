using System;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class RequirementsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblStep5Text = new System.Windows.Forms.Label();
            this.lblStep5Circle = new System.Windows.Forms.Label();
            this.lblStep4Text = new System.Windows.Forms.Label();
            this.lblStep4Circle = new System.Windows.Forms.Label();
            this.lblStep3Text = new System.Windows.Forms.Label();
            this.lblStep3Circle = new System.Windows.Forms.Label();
            this.lblStep2Text = new System.Windows.Forms.Label();
            this.lblStep2Circle = new System.Windows.Forms.Label();
            this.lblStep1Text = new System.Windows.Forms.Label();
            this.lblStep1Circle = new System.Windows.Forms.Label();
            this.stepBar = new System.Windows.Forms.Panel();
            this._flow = new System.Windows.Forms.FlowLayoutPanel();
            this.footer = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.colContainer = new System.Windows.Forms.Panel();
            this.cardRight = new System.Windows.Forms.Panel();
            this._dtpReceived = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this._txtRegistrar = new System.Windows.Forms.TextBox();
            this.lblRegName = new System.Windows.Forms.Label();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.sepLine = new System.Windows.Forms.Panel();
            this._checklistRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCardRightSub = new System.Windows.Forms.Label();
            this.lblCardRightTitle = new System.Windows.Forms.Label();
            this.cardLeft = new System.Windows.Forms.Panel();
            this._checklistLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCardLeftSub = new System.Windows.Forms.Label();
            this.lblCardLeftTitle = new System.Windows.Forms.Label();
            this.alert = new System.Windows.Forms.Panel();
            this.lblAlertText = new System.Windows.Forms.Label();
            this._scroll = new System.Windows.Forms.Panel();
            this.stepBar.SuspendLayout();
            this._flow.SuspendLayout();
            this.footer.SuspendLayout();
            this.colContainer.SuspendLayout();
            this.cardRight.SuspendLayout();
            this.cardLeft.SuspendLayout();
            this.alert.SuspendLayout();
            this._scroll.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStep5Text
            // 
            this.lblStep5Text.BackColor = System.Drawing.Color.White;
            this.lblStep5Text.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStep5Text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblStep5Text.Location = new System.Drawing.Point(1375, 68);
            this.lblStep5Text.Name = "lblStep5Text";
            this.lblStep5Text.Size = new System.Drawing.Size(140, 22);
            this.lblStep5Text.TabIndex = 9;
            this.lblStep5Text.Text = "Uniform & ID";
            this.lblStep5Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep5Circle
            // 
            this.lblStep5Circle.BackColor = System.Drawing.Color.White;
            this.lblStep5Circle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStep5Circle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblStep5Circle.Location = new System.Drawing.Point(1421, 24);
            this.lblStep5Circle.Name = "lblStep5Circle";
            this.lblStep5Circle.Size = new System.Drawing.Size(36, 36);
            this.lblStep5Circle.TabIndex = 8;
            this.lblStep5Circle.Text = "5";
            this.lblStep5Circle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep4Text
            // 
            this.lblStep4Text.BackColor = System.Drawing.Color.White;
            this.lblStep4Text.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStep4Text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblStep4Text.Location = new System.Drawing.Point(1059, 68);
            this.lblStep4Text.Name = "lblStep4Text";
            this.lblStep4Text.Size = new System.Drawing.Size(120, 22);
            this.lblStep4Text.TabIndex = 7;
            this.lblStep4Text.Text = "Payment";
            this.lblStep4Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep4Circle
            // 
            this.lblStep4Circle.BackColor = System.Drawing.Color.White;
            this.lblStep4Circle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStep4Circle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblStep4Circle.Location = new System.Drawing.Point(1101, 24);
            this.lblStep4Circle.Name = "lblStep4Circle";
            this.lblStep4Circle.Size = new System.Drawing.Size(36, 36);
            this.lblStep4Circle.TabIndex = 6;
            this.lblStep4Circle.Text = "4";
            this.lblStep4Circle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep3Text
            // 
            this.lblStep3Text.BackColor = System.Drawing.Color.White;
            this.lblStep3Text.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStep3Text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblStep3Text.Location = new System.Drawing.Point(739, 68);
            this.lblStep3Text.Name = "lblStep3Text";
            this.lblStep3Text.Size = new System.Drawing.Size(120, 22);
            this.lblStep3Text.TabIndex = 5;
            this.lblStep3Text.Text = "Requirements";
            this.lblStep3Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep3Circle
            // 
            this.lblStep3Circle.BackColor = System.Drawing.Color.White;
            this.lblStep3Circle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStep3Circle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblStep3Circle.Location = new System.Drawing.Point(781, 24);
            this.lblStep3Circle.Name = "lblStep3Circle";
            this.lblStep3Circle.Size = new System.Drawing.Size(36, 36);
            this.lblStep3Circle.TabIndex = 4;
            this.lblStep3Circle.Text = "3";
            this.lblStep3Circle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep2Text
            // 
            this.lblStep2Text.BackColor = System.Drawing.Color.White;
            this.lblStep2Text.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStep2Text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblStep2Text.Location = new System.Drawing.Point(419, 68);
            this.lblStep2Text.Name = "lblStep2Text";
            this.lblStep2Text.Size = new System.Drawing.Size(120, 22);
            this.lblStep2Text.TabIndex = 3;
            this.lblStep2Text.Text = "Testing";
            this.lblStep2Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep2Circle
            // 
            this.lblStep2Circle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblStep2Circle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStep2Circle.ForeColor = System.Drawing.Color.White;
            this.lblStep2Circle.Location = new System.Drawing.Point(461, 24);
            this.lblStep2Circle.Name = "lblStep2Circle";
            this.lblStep2Circle.Size = new System.Drawing.Size(36, 36);
            this.lblStep2Circle.TabIndex = 2;
            this.lblStep2Circle.Text = "✓";
            this.lblStep2Circle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep1Text
            // 
            this.lblStep1Text.BackColor = System.Drawing.Color.White;
            this.lblStep1Text.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStep1Text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblStep1Text.Location = new System.Drawing.Point(99, 68);
            this.lblStep1Text.Name = "lblStep1Text";
            this.lblStep1Text.Size = new System.Drawing.Size(120, 22);
            this.lblStep1Text.TabIndex = 1;
            this.lblStep1Text.Text = "Application";
            this.lblStep1Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep1Circle
            // 
            this.lblStep1Circle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblStep1Circle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStep1Circle.ForeColor = System.Drawing.Color.White;
            this.lblStep1Circle.Location = new System.Drawing.Point(141, 24);
            this.lblStep1Circle.Name = "lblStep1Circle";
            this.lblStep1Circle.Size = new System.Drawing.Size(36, 36);
            this.lblStep1Circle.TabIndex = 0;
            this.lblStep1Circle.Text = "✓";
            this.lblStep1Circle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.stepBar.Size = new System.Drawing.Size(1600, 100);
            this.stepBar.TabIndex = 0;
            // 
            // _flow
            // 
            this._flow.AutoSize = true;
            this._flow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._flow.Controls.Add(this.alert);
            this._flow.Controls.Add(this.colContainer);
            this._flow.Dock = System.Windows.Forms.DockStyle.Top;
            this._flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flow.Location = new System.Drawing.Point(32, 20);
            this._flow.Name = "_flow";
            this._flow.Size = new System.Drawing.Size(1536, 584);
            this._flow.TabIndex = 0;
            this._flow.WrapContents = false;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.White;
            this.footer.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this.btnNext);
            this.footer.Location = new System.Drawing.Point(32, 720);
            this.footer.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(1536, 68);
            this.footer.TabIndex = 2;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(1124, 13);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(396, 42);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Confirm & Proceed to Payment →";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.btnBack.Location = new System.Drawing.Point(16, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 42);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // colContainer
            // 
            this.colContainer.Controls.Add(this.cardLeft);
            this.colContainer.Controls.Add(this.cardRight);
            this.colContainer.Location = new System.Drawing.Point(0, 68);
            this.colContainer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.colContainer.Name = "colContainer";
            this.colContainer.Size = new System.Drawing.Size(1536, 500);
            this.colContainer.TabIndex = 1;
            // 
            // cardRight
            // 
            this.cardRight.BackColor = System.Drawing.Color.White;
            this.cardRight.Controls.Add(this.lblCardRightTitle);
            this.cardRight.Controls.Add(this.lblCardRightSub);
            this.cardRight.Controls.Add(this._checklistRight);
            this.cardRight.Controls.Add(this.sepLine);
            this.cardRight.Controls.Add(this.lblRegTitle);
            this.cardRight.Controls.Add(this.lblRegName);
            this.cardRight.Controls.Add(this._txtRegistrar);
            this.cardRight.Controls.Add(this.lblDate);
            this.cardRight.Controls.Add(this._dtpReceived);
            this.cardRight.Location = new System.Drawing.Point(778, 0);
            this.cardRight.Name = "cardRight";
            this.cardRight.Size = new System.Drawing.Size(758, 500);
            this.cardRight.TabIndex = 1;
            // 
            // _dtpReceived
            // 
            this._dtpReceived.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._dtpReceived.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpReceived.Location = new System.Drawing.Point(378, 456);
            this._dtpReceived.Name = "_dtpReceived";
            this._dtpReceived.Size = new System.Drawing.Size(340, 34);
            this._dtpReceived.TabIndex = 6;
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblDate.Location = new System.Drawing.Point(378, 436);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(340, 18);
            this.lblDate.TabIndex = 5;
            this.lblDate.Text = "Date Received";
            // 
            // _txtRegistrar
            // 
            this._txtRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtRegistrar.Location = new System.Drawing.Point(20, 456);
            this._txtRegistrar.Name = "_txtRegistrar";
            this._txtRegistrar.Size = new System.Drawing.Size(340, 34);
            this._txtRegistrar.TabIndex = 4;
            // 
            // lblRegName
            // 
            this.lblRegName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRegName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblRegName.Location = new System.Drawing.Point(20, 436);
            this.lblRegName.Name = "lblRegName";
            this.lblRegName.Size = new System.Drawing.Size(340, 18);
            this.lblRegName.TabIndex = 3;
            this.lblRegName.Text = "Registrar Name";
            // 
            // lblRegTitle
            // 
            this.lblRegTitle.AutoSize = true;
            this.lblRegTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRegTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblRegTitle.Location = new System.Drawing.Point(20, 412);
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Size = new System.Drawing.Size(219, 25);
            this.lblRegTitle.TabIndex = 2;
            this.lblRegTitle.Text = "Submitted by registrar:";
            // 
            // sepLine
            // 
            this.sepLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.sepLine.Location = new System.Drawing.Point(0, 400);
            this.sepLine.Name = "sepLine";
            this.sepLine.Size = new System.Drawing.Size(758, 1);
            this.sepLine.TabIndex = 1;
            // 
            // _checklistRight
            // 
            this._checklistRight.BackColor = System.Drawing.Color.White;
            this._checklistRight.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._checklistRight.Location = new System.Drawing.Point(20, 56);
            this._checklistRight.Name = "_checklistRight";
            this._checklistRight.Size = new System.Drawing.Size(718, 340);
            this._checklistRight.TabIndex = 0;
            this._checklistRight.WrapContents = false;
            // 
            // lblCardRightSub
            // 
            this.lblCardRightSub.BackColor = System.Drawing.Color.Transparent;
            this.lblCardRightSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCardRightSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCardRightSub.Location = new System.Drawing.Point(20, 32);
            this.lblCardRightSub.Name = "lblCardRightSub";
            this.lblCardRightSub.Size = new System.Drawing.Size(700, 16);
            this.lblCardRightSub.TabIndex = 1;
            this.lblCardRightSub.Text = "Tap to mark as submitted.";
            // 
            // lblCardRightTitle
            // 
            this.lblCardRightTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardRightTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardRightTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCardRightTitle.Location = new System.Drawing.Point(20, 12);
            this.lblCardRightTitle.Name = "lblCardRightTitle";
            this.lblCardRightTitle.Size = new System.Drawing.Size(700, 24);
            this.lblCardRightTitle.TabIndex = 0;
            this.lblCardRightTitle.Text = "Additional Documents";
            // 
            // cardLeft
            // 
            this.cardLeft.BackColor = System.Drawing.Color.White;
            this.cardLeft.Controls.Add(this.lblCardLeftTitle);
            this.cardLeft.Controls.Add(this.lblCardLeftSub);
            this.cardLeft.Controls.Add(this._checklistLeft);
            this.cardLeft.Location = new System.Drawing.Point(0, 0);
            this.cardLeft.Name = "cardLeft";
            this.cardLeft.Size = new System.Drawing.Size(758, 566);
            this.cardLeft.TabIndex = 0;
            // 
            // _checklistLeft
            // 
            this._checklistLeft.BackColor = System.Drawing.Color.White;
            this._checklistLeft.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._checklistLeft.Location = new System.Drawing.Point(20, 56);
            this._checklistLeft.Name = "_checklistLeft";
            this._checklistLeft.Size = new System.Drawing.Size(718, 434);
            this._checklistLeft.TabIndex = 0;
            this._checklistLeft.WrapContents = false;
            // 
            // lblCardLeftSub
            // 
            this.lblCardLeftSub.BackColor = System.Drawing.Color.Transparent;
            this.lblCardLeftSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCardLeftSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCardLeftSub.Location = new System.Drawing.Point(21, 37);
            this.lblCardLeftSub.Name = "lblCardLeftSub";
            this.lblCardLeftSub.Size = new System.Drawing.Size(700, 16);
            this.lblCardLeftSub.TabIndex = 1;
            this.lblCardLeftSub.Text = "Tap to mark as submitted. Old students: Letter A only.";
            // 
            // lblCardLeftTitle
            // 
            this.lblCardLeftTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardLeftTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardLeftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblCardLeftTitle.Location = new System.Drawing.Point(20, 12);
            this.lblCardLeftTitle.Name = "lblCardLeftTitle";
            this.lblCardLeftTitle.Size = new System.Drawing.Size(700, 24);
            this.lblCardLeftTitle.TabIndex = 0;
            this.lblCardLeftTitle.Text = "Requirements Checklist";
            // 
            // alert
            // 
            this.alert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.alert.Controls.Add(this.lblAlertText);
            this.alert.Location = new System.Drawing.Point(0, 0);
            this.alert.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(1536, 52);
            this.alert.TabIndex = 0;
            // 
            // lblAlertText
            // 
            this.lblAlertText.BackColor = System.Drawing.Color.Transparent;
            this.lblAlertText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAlertText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAlertText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(105)))), ((int)(((byte)(51)))));
            this.lblAlertText.Location = new System.Drawing.Point(0, 0);
            this.lblAlertText.Name = "lblAlertText";
            this.lblAlertText.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblAlertText.Size = new System.Drawing.Size(1536, 52);
            this.lblAlertText.TabIndex = 0;
            this.lblAlertText.Text = "Exam result: PASSED. Please submit the required documents at the Registrar\'s Offi" +
    "ce to proceed with enrollment.";
            this.lblAlertText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _scroll
            // 
            this._scroll.AutoScroll = true;
            this._scroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._scroll.Controls.Add(this._flow);
            this._scroll.Controls.Add(this.footer);
            this._scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scroll.Location = new System.Drawing.Point(0, 100);
            this._scroll.Name = "_scroll";
            this._scroll.Padding = new System.Windows.Forms.Padding(32, 20, 32, 20);
            this._scroll.Size = new System.Drawing.Size(1600, 1100);
            this._scroll.TabIndex = 1;
            this._scroll.Paint += new System.Windows.Forms.PaintEventHandler(this._scroll_Paint);
            // 
            // RequirementsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1600, 1200);
            this.Controls.Add(this._scroll);
            this.Controls.Add(this.stepBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RequirementsForm";
            this.Text = "Stage 3 — Submission of Requirements";
            this.stepBar.ResumeLayout(false);
            this._flow.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.colContainer.ResumeLayout(false);
            this.cardRight.ResumeLayout(false);
            this.cardRight.PerformLayout();
            this.cardLeft.ResumeLayout(false);
            this.alert.ResumeLayout(false);
            this._scroll.ResumeLayout(false);
            this._scroll.PerformLayout();
            this.ResumeLayout(false);

        }

        private Label lblStep5Text;
        private Label lblStep5Circle;
        private Label lblStep4Text;
        private Label lblStep4Circle;
        private Label lblStep3Text;
        private Label lblStep3Circle;
        private Label lblStep2Text;
        private Label lblStep2Circle;
        private Label lblStep1Text;
        private Label lblStep1Circle;
        private Panel stepBar;
        private FlowLayoutPanel _flow;
        private Panel alert;
        private Label lblAlertText;
        private Panel colContainer;
        private Panel cardLeft;
        private Label lblCardLeftTitle;
        private Label lblCardLeftSub;
        private FlowLayoutPanel _checklistLeft;
        private Panel cardRight;
        private Label lblCardRightTitle;
        private Label lblCardRightSub;
        private FlowLayoutPanel _checklistRight;
        private Panel sepLine;
        private Label lblRegTitle;
        private Label lblRegName;
        private TextBox _txtRegistrar;
        private Label lblDate;
        private DateTimePicker _dtpReceived;
        private Panel footer;
        private Button btnBack;
        private Button btnNext;
        private Panel _scroll;
    }
}