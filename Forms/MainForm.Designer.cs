using CSFEnrollmentSystem.Forms;

namespace CSFEnrollmentSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Layout panels ─────────────────────────────────────────────────
        private System.Windows.Forms.Panel _sidebar;
        private System.Windows.Forms.Panel _topbar;
        private System.Windows.Forms.Panel _contentArea;

        // ── Topbar controls ───────────────────────────────────────────────
        private System.Windows.Forms.Label _lblTopbarTitle;
        private System.Windows.Forms.Label _lblTopbarStep;
        private System.Windows.Forms.Label _lblAvatar;

        // ── Sidebar nav buttons ───────────────────────────────────────────
        private System.Windows.Forms.Button _navApplication;
        private System.Windows.Forms.Button _navTesting;
        private System.Windows.Forms.Button _navRequirements;
        private System.Windows.Forms.Button _navPayment;
        private System.Windows.Forms.Button _navUniform;
        private System.Windows.Forms.Button _activeNav;

        // ── Content Forms (Stage Forms) ──────────────────────────────────
        private ApplicationForm _formApplication;
        private TestingForm _formTesting;
        private RequirementsForm _formRequirements;
        private PaymentForm _formPayment;
        private UniformForm _formUniform;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1952, 1127);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CSF Enrollment System — Colegio de San Francisco (Gen. Trias Cavite) Inc.";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }
    }
}