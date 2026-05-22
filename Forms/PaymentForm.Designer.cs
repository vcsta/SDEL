using System;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null;

        // Container Panels
        private System.Windows.Forms.Panel stepBar;
        private System.Windows.Forms.Panel _scroll;
        private System.Windows.Forms.FlowLayoutPanel _flow;
        private System.Windows.Forms.Panel cols;
        private System.Windows.Forms.Panel leftCol;
        private System.Windows.Forms.Panel rightCol;
        private System.Windows.Forms.Panel cardReg;
        private System.Windows.Forms.Panel cardPay;
        private System.Windows.Forms.Panel cardFee;
        private System.Windows.Forms.Panel footer;

        // Registration Form Card Controls
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lblSY;
        private System.Windows.Forms.Label lblEnrollType;
        private System.Windows.Forms.TextBox _txtGradeLevel;
        private System.Windows.Forms.ComboBox _cboSection;
        private System.Windows.Forms.TextBox txtSY;
        private System.Windows.Forms.ComboBox _cboEnrollType;

        // Payment Method Card Controls
        private System.Windows.Forms.Button _btnCash;
        private System.Windows.Forms.Button _btnGcash;
        private System.Windows.Forms.Button _btnCard;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblOR;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.TextBox _txtAmountTendered;
        private System.Windows.Forms.TextBox _txtORNumber;
        private System.Windows.Forms.DateTimePicker _dtpPaymentDate;
        private System.Windows.Forms.TextBox _txtCashierName;

        // Fee Assessment Card Controls
        private System.Windows.Forms.Label lblTotalLbl;
        private System.Windows.Forms.Label _lblTotal;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.Panel sep;

        // Footer buttons
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;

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
            this.cols = new System.Windows.Forms.Panel();
            this.leftCol = new System.Windows.Forms.Panel();
            this.cardReg = new System.Windows.Forms.Panel();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblSection = new System.Windows.Forms.Label();
            this.lblSY = new System.Windows.Forms.Label();
            this.lblEnrollType = new System.Windows.Forms.Label();
            this._txtGradeLevel = new System.Windows.Forms.TextBox();
            this._cboSection = new System.Windows.Forms.ComboBox();
            this.txtSY = new System.Windows.Forms.TextBox();
            this._cboEnrollType = new System.Windows.Forms.ComboBox();
            this.cardPay = new System.Windows.Forms.Panel();
            this._btnCash = new System.Windows.Forms.Button();
            this._btnGcash = new System.Windows.Forms.Button();
            this._btnCard = new System.Windows.Forms.Button();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblOR = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this._txtAmountTendered = new System.Windows.Forms.TextBox();
            this._txtORNumber = new System.Windows.Forms.TextBox();
            this._dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this._txtCashierName = new System.Windows.Forms.TextBox();
            this.rightCol = new System.Windows.Forms.Panel();
            this.cardFee = new System.Windows.Forms.Panel();
            this.lblTotalLbl = new System.Windows.Forms.Label();
            this._lblTotal = new System.Windows.Forms.Label();
            this.btnPost = new System.Windows.Forms.Button();
            this.sep = new System.Windows.Forms.Panel();
            this.footer = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this._scroll.SuspendLayout();
            this._flow.SuspendLayout();
            this.cols.SuspendLayout();
            this.leftCol.SuspendLayout();
            this.cardReg.SuspendLayout();
            this.cardPay.SuspendLayout();
            this.rightCol.SuspendLayout();
            this.cardFee.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // stepBar
            // 
            this.stepBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stepBar.Location = new System.Drawing.Point(0, 0);
            this.stepBar.Name = "stepBar";
            this.stepBar.Size = new System.Drawing.Size(2099, 72);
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
            this._scroll.Size = new System.Drawing.Size(2099, 1143);
            this._scroll.TabIndex = 1;
            // 
            // _flow
            // 
            this._flow.AutoSize = true;
            this._flow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._flow.Controls.Add(this.cols);
            this._flow.Controls.Add(this.footer);
            this._flow.Dock = System.Windows.Forms.DockStyle.Top;
            this._flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flow.Location = new System.Drawing.Point(32, 20);
            this._flow.Name = "_flow";
            this._flow.Size = new System.Drawing.Size(2035, 520);
            this._flow.TabIndex = 0;
            this._flow.WrapContents = false;
            // 
            // cols
            // 
            this.cols.Controls.Add(this.leftCol);
            this.cols.Controls.Add(this.rightCol);
            this.cols.Location = new System.Drawing.Point(0, 0);
            this.cols.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cols.Name = "cols";
            this.cols.Size = new System.Drawing.Size(896, 440);
            this.cols.TabIndex = 0;
            // 
            // leftCol
            // 
            this.leftCol.Controls.Add(this.cardReg);
            this.leftCol.Controls.Add(this.cardPay);
            this.leftCol.Location = new System.Drawing.Point(0, 0);
            this.leftCol.Name = "leftCol";
            this.leftCol.Size = new System.Drawing.Size(530, 430);
            this.leftCol.TabIndex = 0;
            // 
            // cardReg
            // 
            this.cardReg.BackColor = System.Drawing.Color.White;
            this.cardReg.Controls.Add(this.lblGrade);
            this.cardReg.Controls.Add(this.lblSection);
            this.cardReg.Controls.Add(this.lblSY);
            this.cardReg.Controls.Add(this.lblEnrollType);
            this.cardReg.Controls.Add(this._txtGradeLevel);
            this.cardReg.Controls.Add(this._cboSection);
            this.cardReg.Controls.Add(this.txtSY);
            this.cardReg.Controls.Add(this._cboEnrollType);
            this.cardReg.Location = new System.Drawing.Point(0, 0);
            this.cardReg.Name = "cardReg";
            this.cardReg.Size = new System.Drawing.Size(530, 160);
            this.cardReg.TabIndex = 0;
            // 
            // lblGrade
            // 
            this.lblGrade.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblGrade.Location = new System.Drawing.Point(24, 50);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(200, 16);
            this.lblGrade.TabIndex = 0;
            // 
            // lblSection
            // 
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblSection.Location = new System.Drawing.Point(240, 50);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(200, 16);
            this.lblSection.TabIndex = 1;
            // 
            // lblSY
            // 
            this.lblSY.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblSY.Location = new System.Drawing.Point(24, 108);
            this.lblSY.Name = "lblSY";
            this.lblSY.Size = new System.Drawing.Size(200, 16);
            this.lblSY.TabIndex = 2;
            // 
            // lblEnrollType
            // 
            this.lblEnrollType.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblEnrollType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblEnrollType.Location = new System.Drawing.Point(240, 108);
            this.lblEnrollType.Name = "lblEnrollType";
            this.lblEnrollType.Size = new System.Drawing.Size(200, 16);
            this.lblEnrollType.TabIndex = 3;
            // 
            // _txtGradeLevel
            // 
            this._txtGradeLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtGradeLevel.Location = new System.Drawing.Point(24, 68);
            this._txtGradeLevel.Name = "_txtGradeLevel";
            this._txtGradeLevel.Size = new System.Drawing.Size(200, 31);
            this._txtGradeLevel.TabIndex = 4;
            // 
            // _cboSection
            // 
            this._cboSection.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._cboSection.Location = new System.Drawing.Point(240, 68);
            this._cboSection.Name = "_cboSection";
            this._cboSection.Size = new System.Drawing.Size(200, 33);
            this._cboSection.TabIndex = 5;
            // 
            // txtSY
            // 
            this.txtSY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSY.Location = new System.Drawing.Point(24, 126);
            this.txtSY.Name = "txtSY";
            this.txtSY.Size = new System.Drawing.Size(200, 31);
            this.txtSY.TabIndex = 6;
            // 
            // _cboEnrollType
            // 
            this._cboEnrollType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._cboEnrollType.Location = new System.Drawing.Point(240, 126);
            this._cboEnrollType.Name = "_cboEnrollType";
            this._cboEnrollType.Size = new System.Drawing.Size(200, 33);
            this._cboEnrollType.TabIndex = 7;
            // 
            // cardPay
            // 
            this.cardPay.BackColor = System.Drawing.Color.White;
            this.cardPay.Controls.Add(this._btnCash);
            this.cardPay.Controls.Add(this._btnGcash);
            this.cardPay.Controls.Add(this._btnCard);
            this.cardPay.Controls.Add(this.lblAmount);
            this.cardPay.Controls.Add(this.lblOR);
            this.cardPay.Controls.Add(this.lblDate);
            this.cardPay.Controls.Add(this.lblCashier);
            this.cardPay.Controls.Add(this._txtAmountTendered);
            this.cardPay.Controls.Add(this._txtORNumber);
            this.cardPay.Controls.Add(this._dtpPaymentDate);
            this.cardPay.Controls.Add(this._txtCashierName);
            this.cardPay.Location = new System.Drawing.Point(0, 170);
            this.cardPay.Name = "cardPay";
            this.cardPay.Size = new System.Drawing.Size(530, 240);
            this.cardPay.TabIndex = 1;
            // 
            // _btnCash
            // 
            this._btnCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._btnCash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this._btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCash.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this._btnCash.Location = new System.Drawing.Point(24, 50);
            this._btnCash.Name = "_btnCash";
            this._btnCash.Size = new System.Drawing.Size(140, 36);
            this._btnCash.TabIndex = 0;
            this._btnCash.UseVisualStyleBackColor = false;
            // 
            // _btnGcash
            // 
            this._btnGcash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._btnGcash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this._btnGcash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnGcash.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnGcash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this._btnGcash.Location = new System.Drawing.Point(180, 50);
            this._btnGcash.Name = "_btnGcash";
            this._btnGcash.Size = new System.Drawing.Size(140, 36);
            this._btnGcash.TabIndex = 1;
            this._btnGcash.UseVisualStyleBackColor = false;
            // 
            // _btnCard
            // 
            this._btnCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this._btnCard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this._btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this._btnCard.Location = new System.Drawing.Point(336, 50);
            this._btnCard.Name = "_btnCard";
            this._btnCard.Size = new System.Drawing.Size(140, 36);
            this._btnCard.TabIndex = 2;
            this._btnCard.UseVisualStyleBackColor = false;
            // 
            // lblAmount
            // 
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblAmount.Location = new System.Drawing.Point(24, 96);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(200, 16);
            this.lblAmount.TabIndex = 3;
            // 
            // lblOR
            // 
            this.lblOR.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblOR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblOR.Location = new System.Drawing.Point(240, 96);
            this.lblOR.Name = "lblOR";
            this.lblOR.Size = new System.Drawing.Size(200, 16);
            this.lblOR.TabIndex = 4;
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblDate.Location = new System.Drawing.Point(24, 160);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(200, 16);
            this.lblDate.TabIndex = 5;
            // 
            // lblCashier
            // 
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCashier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(100)))), ((int)(((byte)(96)))));
            this.lblCashier.Location = new System.Drawing.Point(240, 160);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(200, 16);
            this.lblCashier.TabIndex = 6;
            // 
            // _txtAmountTendered
            // 
            this._txtAmountTendered.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtAmountTendered.Location = new System.Drawing.Point(24, 114);
            this._txtAmountTendered.Name = "_txtAmountTendered";
            this._txtAmountTendered.Size = new System.Drawing.Size(200, 31);
            this._txtAmountTendered.TabIndex = 7;
            // 
            // _txtORNumber
            // 
            this._txtORNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtORNumber.Location = new System.Drawing.Point(240, 114);
            this._txtORNumber.Name = "_txtORNumber";
            this._txtORNumber.Size = new System.Drawing.Size(200, 31);
            this._txtORNumber.TabIndex = 8;
            // 
            // _dtpPaymentDate
            // 
            this._dtpPaymentDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._dtpPaymentDate.Location = new System.Drawing.Point(24, 178);
            this._dtpPaymentDate.Name = "_dtpPaymentDate";
            this._dtpPaymentDate.Size = new System.Drawing.Size(200, 31);
            this._dtpPaymentDate.TabIndex = 9;
            // 
            // _txtCashierName
            // 
            this._txtCashierName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtCashierName.Location = new System.Drawing.Point(240, 178);
            this._txtCashierName.Name = "_txtCashierName";
            this._txtCashierName.Size = new System.Drawing.Size(200, 31);
            this._txtCashierName.TabIndex = 10;
            // 
            // rightCol
            // 
            this.rightCol.Controls.Add(this.cardFee);
            this.rightCol.Location = new System.Drawing.Point(540, 0);
            this.rightCol.Name = "rightCol";
            this.rightCol.Size = new System.Drawing.Size(350, 430);
            this.rightCol.TabIndex = 1;
            // 
            // cardFee
            // 
            this.cardFee.BackColor = System.Drawing.Color.White;
            this.cardFee.Controls.Add(this.lblTotalLbl);
            this.cardFee.Controls.Add(this._lblTotal);
            this.cardFee.Controls.Add(this.btnPost);
            this.cardFee.Controls.Add(this.sep);
            this.cardFee.Location = new System.Drawing.Point(0, 0);
            this.cardFee.Name = "cardFee";
            this.cardFee.Size = new System.Drawing.Size(350, 420);
            this.cardFee.TabIndex = 0;
            // 
            // lblTotalLbl
            // 
            this.lblTotalLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.lblTotalLbl.Location = new System.Drawing.Point(12, 280);
            this.lblTotalLbl.Name = "lblTotalLbl";
            this.lblTotalLbl.Size = new System.Drawing.Size(100, 20);
            this.lblTotalLbl.TabIndex = 0;
            // 
            // _lblTotal
            // 
            this._lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this._lblTotal.Location = new System.Drawing.Point(120, 280);
            this._lblTotal.Name = "_lblTotal";
            this._lblTotal.Size = new System.Drawing.Size(200, 30);
            this._lblTotal.TabIndex = 1;
            // 
            // btnPost
            // 
            this.btnPost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(107)))), ((int)(((byte)(45)))));
            this.btnPost.FlatAppearance.BorderSize = 0;
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPost.ForeColor = System.Drawing.Color.White;
            this.btnPost.Location = new System.Drawing.Point(12, 330);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(326, 44);
            this.btnPost.TabIndex = 2;
            this.btnPost.UseVisualStyleBackColor = false;
            // 
            // sep
            // 
            this.sep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.sep.Location = new System.Drawing.Point(12, 270);
            this.sep.Name = "sep";
            this.sep.Size = new System.Drawing.Size(326, 1);
            this.sep.TabIndex = 3;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.White;
            this.footer.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this.btnNext);
            this.footer.Location = new System.Drawing.Point(0, 464);
            this.footer.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(896, 56);
            this.footer.TabIndex = 1;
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
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(624, 9);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(260, 38);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Proceed to Uniform & ID →";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // PaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(2099, 1215);
            this.Controls.Add(this._scroll);
            this.Controls.Add(this.stepBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PaymentForm";
            this.Text = "Stage 4 — Payment of Fees";
            this._scroll.ResumeLayout(false);
            this._scroll.PerformLayout();
            this._flow.ResumeLayout(false);
            this.cols.ResumeLayout(false);
            this.leftCol.ResumeLayout(false);
            this.cardReg.ResumeLayout(false);
            this.cardReg.PerformLayout();
            this.cardPay.ResumeLayout(false);
            this.cardPay.PerformLayout();
            this.rightCol.ResumeLayout(false);
            this.cardFee.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
