namespace CSFEnrollmentSystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.card = new System.Windows.Forms.Panel();
            this.header = new System.Windows.Forms.Panel();
            this.crest = new System.Windows.Forms.Panel();
            this.lblSchool = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.tabPanel = new System.Windows.Forms.Panel();
            this._btnStudent = new System.Windows.Forms.Button();
            this._btnStaff = new System.Windows.Forms.Button();
            this._btnRegistrar = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this._txtUsername = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this._txtPassword = new System.Windows.Forms.TextBox();
            this.lblForgot = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblNew = new System.Windows.Forms.Label();
            this.card.SuspendLayout();
            this.header.SuspendLayout();
            this.tabPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.Controls.Add(this.header);
            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.lblSub);
            this.card.Controls.Add(this.tabPanel);
            this.card.Controls.Add(this.lblUser);
            this.card.Controls.Add(this._txtUsername);
            this.card.Controls.Add(this.lblPass);
            this.card.Controls.Add(this._txtPassword);
            this.card.Controls.Add(this.lblForgot);
            this.card.Controls.Add(this.btnLogin);
            this.card.Controls.Add(this.lblNew);
            this.card.Location = new System.Drawing.Point(90, 80);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(420, 560);
            this.card.TabIndex = 0;
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.header.Controls.Add(this.crest);
            this.header.Controls.Add(this.lblSchool);
            this.header.Controls.Add(this.lblTagline);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(420, 150);
            this.header.TabIndex = 0;
            // 
            // crest
            // 
            this.crest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(150)))), ((int)(((byte)(30)))));
            this.crest.Location = new System.Drawing.Point(175, 20);
            this.crest.Name = "crest";
            this.crest.Size = new System.Drawing.Size(70, 70);
            this.crest.TabIndex = 0;
            // 
            // lblSchool
            // 
            this.lblSchool.BackColor = System.Drawing.Color.Transparent;
            this.lblSchool.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSchool.ForeColor = System.Drawing.Color.White;
            this.lblSchool.Location = new System.Drawing.Point(10, 96);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(400, 32);
            this.lblSchool.TabIndex = 1;
            this.lblSchool.Text = "Colegio de San Francisco\r\n(Gen. Trias Cavite) Inc.";
            this.lblSchool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTagline
            // 
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblTagline.Location = new System.Drawing.Point(10, 126);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(400, 18);
            this.lblTagline.TabIndex = 2;
            this.lblTagline.Text = "\"Building a solid foundation towards excellence...\"";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblTitle.Location = new System.Drawing.Point(32, 165);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(182, 28);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Enrollment System";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location = new System.Drawing.Point(32, 193);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(241, 20);
            this.lblSub.TabIndex = 2;
            this.lblSub.Text = "Sign in to your account to continue";
            // 
            // tabPanel
            // 
            this.tabPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabPanel.Controls.Add(this._btnStudent);
            this.tabPanel.Controls.Add(this._btnStaff);
            this.tabPanel.Controls.Add(this._btnRegistrar);
            this.tabPanel.Location = new System.Drawing.Point(32, 226);
            this.tabPanel.Name = "tabPanel";
            this.tabPanel.Size = new System.Drawing.Size(356, 36);
            this.tabPanel.TabIndex = 3;
            // 
            // _btnStudent
            // 
            this._btnStudent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(16)))), ((int)(((byte)(16)))));
            this._btnStudent.FlatAppearance.BorderSize = 0;
            this._btnStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnStudent.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._btnStudent.ForeColor = System.Drawing.Color.White;
            this._btnStudent.Location = new System.Drawing.Point(0, 0);
            this._btnStudent.Name = "_btnStudent";
            this._btnStudent.Size = new System.Drawing.Size(118, 36);
            this._btnStudent.TabIndex = 0;
            this._btnStudent.Text = "Student / Applicant";
            this._btnStudent.UseVisualStyleBackColor = false;
            // 
            // _btnStaff
            // 
            this._btnStaff.BackColor = System.Drawing.Color.Transparent;
            this._btnStaff.FlatAppearance.BorderSize = 0;
            this._btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnStaff.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._btnStaff.ForeColor = System.Drawing.Color.Gray;
            this._btnStaff.Location = new System.Drawing.Point(118, 0);
            this._btnStaff.Name = "_btnStaff";
            this._btnStaff.Size = new System.Drawing.Size(118, 36);
            this._btnStaff.TabIndex = 1;
            this._btnStaff.Text = "Staff / Admin";
            this._btnStaff.UseVisualStyleBackColor = true;
            // 
            // _btnRegistrar
            // 
            this._btnRegistrar.BackColor = System.Drawing.Color.Transparent;
            this._btnRegistrar.FlatAppearance.BorderSize = 0;
            this._btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._btnRegistrar.ForeColor = System.Drawing.Color.Gray;
            this._btnRegistrar.Location = new System.Drawing.Point(236, 0);
            this._btnRegistrar.Name = "_btnRegistrar";
            this._btnRegistrar.Size = new System.Drawing.Size(120, 36);
            this._btnRegistrar.TabIndex = 2;
            this._btnRegistrar.Text = "Registrar";
            this._btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUser.Location = new System.Drawing.Point(32, 280);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(125, 20);
            this.lblUser.TabIndex = 4;
            this.lblUser.Text = "Student ID / LRN";
            // 
            // _txtUsername
            // 
            this._txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this._txtUsername.Location = new System.Drawing.Point(32, 304);
            this._txtUsername.Name = "_txtUsername";
            this._txtUsername.Size = new System.Drawing.Size(356, 30);
            this._txtUsername.TabIndex = 5;
            this._txtUsername.Text = "e.g. 20250001";
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPass.Location = new System.Drawing.Point(32, 348);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(76, 20);
            this.lblPass.TabIndex = 6;
            this.lblPass.Text = "Password";
            // 
            // _txtPassword
            // 
            this._txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this._txtPassword.Location = new System.Drawing.Point(32, 372);
            this._txtPassword.Name = "_txtPassword";
            this._txtPassword.PasswordChar = '●';
            this._txtPassword.Size = new System.Drawing.Size(356, 30);
            this._txtPassword.TabIndex = 7;
            // 
            // lblForgot
            // 
            this.lblForgot.AutoSize = true;
            this.lblForgot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblForgot.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblForgot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.lblForgot.Location = new System.Drawing.Point(260, 410);
            this.lblForgot.Name = "lblForgot";
            this.lblForgot.Size = new System.Drawing.Size(128, 20);
            this.lblForgot.TabIndex = 8;
            this.lblForgot.Text = "Forgot password?";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(26)))), ((int)(((byte)(42)))));
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(32, 450);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(356, 42);
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Text = "Sign In to Enrollment Portal";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.BackColor = System.Drawing.Color.Transparent;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNew.ForeColor = System.Drawing.Color.Gray;
            this.lblNew.Location = new System.Drawing.Point(32, 510);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(242, 20);
            this.lblNew.TabIndex = 10;
            this.lblNew.Text = "New applicant?  Create an account";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(600, 720);
            this.Controls.Add(this.card);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(540, 680);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CSF Enrollment System – Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.header.ResumeLayout(false);
            this.tabPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel card;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Panel crest;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel tabPanel;
        private System.Windows.Forms.Button _btnStudent;
        private System.Windows.Forms.Button _btnStaff;
        private System.Windows.Forms.Button _btnRegistrar;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox _txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.Label lblForgot;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblNew;
    }
}