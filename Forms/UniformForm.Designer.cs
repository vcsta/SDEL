using System;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class UniformForm
    {
        private System.ComponentModel.IContainer components = null;

        // Container Panels
        private System.Windows.Forms.Panel stepBar;
        private System.Windows.Forms.Panel _scroll;
        private System.Windows.Forms.FlowLayoutPanel _flow;
        private System.Windows.Forms.Panel alert;
        private System.Windows.Forms.Panel cols;
        private System.Windows.Forms.Panel leftCard;
        private System.Windows.Forms.Panel rightCol;
        private System.Windows.Forms.Panel cardSched;
        private System.Windows.Forms.Panel cardLib;
        private System.Windows.Forms.Panel footer;

        // Left Card — Uniform Fitting controls
        private System.Windows.Forms.Panel gridUpper;
        private System.Windows.Forms.Panel gridLower;
        private System.Windows.Forms.Panel gridPE;
        private System.Windows.Forms.Label lblWaist;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.TextBox _txtWaist;
        private System.Windows.Forms.TextBox _txtHeight;
        private System.Windows.Forms.Label lblTailorNotes;
        private System.Windows.Forms.TextBox _txtTailorNotes;

        // Right Card 1 — ID Schedule controls
        private System.Windows.Forms.Label subLbl;
        private System.Windows.Forms.Panel _schedPanel;

        // Right Card 2 — Library Card controls
        private System.Windows.Forms.Label libSub;
        
        // Footer buttons
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnFinalize;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.stepBar = new System.Windows.Forms.Panel();
            this._scroll = new System.Windows.Forms.Panel();
            this._flow = new System.Windows.Forms.FlowLayoutPanel();
            this.alert = new System.Windows.Forms.Panel();
            this.cols = new System.Windows.Forms.Panel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.rightCol = new System.Windows.Forms.Panel();
            this.cardSched = new System.Windows.Forms.Panel();
            this.cardLib = new System.Windows.Forms.Panel();
            this.footer = new System.Windows.Forms.Panel();

            // Left Card UI
            this.gridUpper = new System.Windows.Forms.Panel();
            this.gridLower = new System.Windows.Forms.Panel();
            this.gridPE = new System.Windows.Forms.Panel();
            this.lblWaist = new System.Windows.Forms.Label();
            this.lblHeight = new System.Windows.Forms.Label();
            this._txtWaist = new System.Windows.Forms.TextBox();
            this._txtHeight = new System.Windows.Forms.TextBox();
            this.lblTailorNotes = new System.Windows.Forms.Label();
            this._txtTailorNotes = new System.Windows.Forms.TextBox();

            // Right Card 1 UI
            this.subLbl = new System.Windows.Forms.Label();
            this._schedPanel = new System.Windows.Forms.Panel();

            // Right Card 2 UI
            this.libSub = new System.Windows.Forms.Label();

            // Footer
            this.btnBack = new System.Windows.Forms.Button();
            this.btnFinalize = new System.Windows.Forms.Button();

            this._scroll.SuspendLayout();
            this._flow.SuspendLayout();
            this.cols.SuspendLayout();
            this.leftCard.SuspendLayout();
            this.rightCol.SuspendLayout();
            this.cardSched.SuspendLayout();
            this.cardLib.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();

            // 
            // stepBar
            // 
            this.stepBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stepBar.Location = new System.Drawing.Point(0, 0);
            this.stepBar.Name = "stepBar";
            this.stepBar.Size = new System.Drawing.Size(960, 72);
            this.stepBar.TabIndex = 0;
            // 
            // _scroll
            // 
            this._scroll.AutoScroll = true;
            this._scroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._scroll.Controls.Add(this._flow);
            this._scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scroll.Location = new System.Drawing.Point(0, 72);
            this._scroll.Name = "_scroll";
            this._scroll.Padding = new System.Windows.Forms.Padding(32, 20, 32, 20);
            this._scroll.Size = new System.Drawing.Size(960, 568);
            this._scroll.TabIndex = 1;
            // 
            // _flow
            // 
            this._flow.AutoSize = true;
            this._flow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._flow.Controls.Add(this.alert);
            this._flow.Controls.Add(this.cols);
            this._flow.Controls.Add(this.footer);
            this._flow.Dock = System.Windows.Forms.DockStyle.Top;
            this._flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flow.Location = new System.Drawing.Point(32, 20);
            this._flow.Name = "_flow";
            this._flow.Size = new System.Drawing.Size(896, 610);
            this._flow.TabIndex = 0;
            this._flow.WrapContents = false;
            // 
            // alert
            // 
            this.alert.Location = new System.Drawing.Point(0, 0);
            this.alert.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(896, 44);
            this.alert.TabIndex = 0;
            // 
            // cols
            // 
            this.cols.Controls.Add(this.leftCard);
            this.cols.Controls.Add(this.rightCol);
            this.cols.Location = new System.Drawing.Point(0, 60);
            this.cols.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cols.Name = "cols";
            this.cols.Size = new System.Drawing.Size(896, 480);
            this.cols.TabIndex = 1;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.Controls.Add(this.gridUpper);
            this.leftCard.Controls.Add(this.gridLower);
            this.leftCard.Controls.Add(this.gridPE);
            this.leftCard.Controls.Add(this.lblWaist);
            this.leftCard.Controls.Add(this.lblHeight);
            this.leftCard.Controls.Add(this._txtWaist);
            this.leftCard.Controls.Add(this._txtHeight);
            this.leftCard.Controls.Add(this.lblTailorNotes);
            this.leftCard.Controls.Add(this._txtTailorNotes);
            this.leftCard.Location = new System.Drawing.Point(0, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Size = new System.Drawing.Size(430, 470);
            this.leftCard.TabIndex = 0;
            // 
            // gridUpper
            // 
            this.gridUpper.Location = new System.Drawing.Point(12, 70);
            this.gridUpper.Name = "gridUpper";
            this.gridUpper.Size = new System.Drawing.Size(406, 36);
            this.gridUpper.TabIndex = 0;
            // 
            // gridLower
            // 
            this.gridLower.Location = new System.Drawing.Point(12, 140);
            this.gridLower.Name = "gridLower";
            this.gridLower.Size = new System.Drawing.Size(406, 36);
            this.gridLower.TabIndex = 1;
            // 
            // gridPE
            // 
            this.gridPE.Location = new System.Drawing.Point(12, 210);
            this.gridPE.Name = "gridPE";
            this.gridPE.Size = new System.Drawing.Size(406, 36);
            this.gridPE.TabIndex = 2;
            // 
            // lblWaist
            // 
            this.lblWaist.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblWaist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblWaist.Location = new System.Drawing.Point(12, 260);
            this.lblWaist.Name = "lblWaist";
            this.lblWaist.Size = new System.Drawing.Size(190, 16);
            this.lblWaist.TabIndex = 3;
            // 
            // lblHeight
            // 
            this.lblHeight.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblHeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblHeight.Location = new System.Drawing.Point(224, 260);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(190, 16);
            this.lblHeight.TabIndex = 4;
            // 
            // _txtWaist
            // 
            this._txtWaist.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtWaist.Location = new System.Drawing.Point(12, 278);
            this._txtWaist.Name = "_txtWaist";
            this._txtWaist.Size = new System.Drawing.Size(190, 26);
            this._txtWaist.TabIndex = 5;
            // 
            // _txtHeight
            // 
            this._txtHeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtHeight.Location = new System.Drawing.Point(224, 278);
            this._txtHeight.Name = "_txtHeight";
            this._txtHeight.Size = new System.Drawing.Size(190, 26);
            this._txtHeight.TabIndex = 6;
            // 
            // lblTailorNotes
            // 
            this.lblTailorNotes.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTailorNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblTailorNotes.Location = new System.Drawing.Point(12, 320);
            this.lblTailorNotes.Name = "lblTailorNotes";
            this.lblTailorNotes.Size = new System.Drawing.Size(404, 16);
            this.lblTailorNotes.TabIndex = 7;
            // 
            // _txtTailorNotes
            // 
            this._txtTailorNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtTailorNotes.Location = new System.Drawing.Point(12, 338);
            this._txtTailorNotes.Multiline = true;
            this._txtTailorNotes.Name = "_txtTailorNotes";
            this._txtTailorNotes.Size = new System.Drawing.Size(404, 60);
            this._txtTailorNotes.TabIndex = 8;
            // 
            // rightCol
            // 
            this.rightCol.Controls.Add(this.cardSched);
            this.rightCol.Controls.Add(this.cardLib);
            this.rightCol.Location = new System.Drawing.Point(440, 0);
            this.rightCol.Name = "rightCol";
            this.rightCol.Size = new System.Drawing.Size(450, 470);
            this.rightCol.TabIndex = 1;
            // 
            // cardSched
            // 
            this.cardSched.BackColor = System.Drawing.Color.White;
            this.cardSched.Controls.Add(this.subLbl);
            this.cardSched.Controls.Add(this._schedPanel);
            this.cardSched.Location = new System.Drawing.Point(0, 0);
            this.cardSched.Name = "cardSched";
            this.cardSched.Size = new System.Drawing.Size(450, 280);
            this.cardSched.TabIndex = 0;
            // 
            // subLbl
            // 
            this.subLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.subLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.subLbl.Location = new System.Drawing.Point(12, 40);
            this.subLbl.Name = "subLbl";
            this.subLbl.Size = new System.Drawing.Size(400, 16);
            this.subLbl.TabIndex = 0;
            // 
            // _schedPanel
            // 
            this._schedPanel.Location = new System.Drawing.Point(12, 56);
            this._schedPanel.Name = "_schedPanel";
            this._schedPanel.Size = new System.Drawing.Size(426, 210);
            this._schedPanel.TabIndex = 1;
            // 
            // cardLib
            // 
            this.cardLib.BackColor = System.Drawing.Color.White;
            this.cardLib.Controls.Add(this.libSub);
            this.cardLib.Location = new System.Drawing.Point(0, 290);
            this.cardLib.Name = "cardLib";
            this.cardLib.Size = new System.Drawing.Size(450, 178);
            this.cardLib.TabIndex = 1;
            // 
            // libSub
            // 
            this.libSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.libSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.libSub.Location = new System.Drawing.Point(12, 40);
            this.libSub.Name = "libSub";
            this.libSub.Size = new System.Drawing.Size(400, 26);
            this.libSub.TabIndex = 0;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.White;
            this.footer.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this.btnFinalize);
            this.footer.Location = new System.Drawing.Point(0, 546);
            this.footer.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(896, 56);
            this.footer.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.btnBack.Location = new System.Drawing.Point(12, 9);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 38);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // btnFinalize
            // 
            this.btnFinalize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(150)))), ((int)(((byte)(30)))));
            this.btnFinalize.FlatAppearance.BorderSize = 0;
            this.btnFinalize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFinalize.ForeColor = System.Drawing.Color.White;
            this.btnFinalize.Location = new System.Drawing.Point(584, 9);
            this.btnFinalize.Name = "btnFinalize";
            this.btnFinalize.Size = new System.Drawing.Size(300, 38);
            this.btnFinalize.TabIndex = 1;
            this.btnFinalize.Text = "✔ Finalize Enrollment — ENROLLED!";
            this.btnFinalize.UseVisualStyleBackColor = false;
            // 
            // UniformForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this._scroll);
            this.Controls.Add(this.stepBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "UniformForm";
            this.Text = "Stage 5 — Uniform Fitting & ID Picture";
            this._scroll.ResumeLayout(false);
            this._scroll.PerformLayout();
            this._flow.ResumeLayout(false);
            this.cols.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            this.leftCard.PerformLayout();
            this.rightCol.ResumeLayout(false);
            this.cardSched.ResumeLayout(false);
            this.cardSched.PerformLayout();
            this.cardLib.ResumeLayout(false);
            this.cardLib.PerformLayout();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
