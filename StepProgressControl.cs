using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CSFEnrollmentSystem.Forms
{
    /// <summary>
    /// Custom owner-drawn step-progress bar.
    /// Steps: 1=Application  2=Testing  3=Requirements  4=Payment  5=Uniform &amp; ID
    /// Set ActiveStep (1-based) to highlight the current step.
    /// </summary>
    internal class StepProgressControl : Control
    {
        private static readonly string[] _labels =
            { "Application", "Testing", "Requirements", "Payment", "Uniform & ID" };

        private int _activeStep = 1;
        public int ActiveStep
        {
            get { return _activeStep; }
            set { _activeStep = value; Invalidate(); }
        }

        public StepProgressControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint            |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int count   = _labels.Length;
            int circleD = 32;
            int circleR = circleD / 2;
            int centerY = Height / 2 - 10;
            int labelY  = centerY + circleR + 8;

            int padX  = 80;
            float slot = (Width - 2 * padX) / (float)(count - 1);

            int[] cx = new int[count];
            for (int i = 0; i < count; i++)
                cx[i] = padX + (int)(i * slot);

            // ── Connector lines ──────────────────────────────────────────
            for (int i = 0; i < count - 1; i++)
            {
                int x1   = cx[i]     + circleR;
                int x2   = cx[i + 1] - circleR;
                bool done = (i + 1) < _activeStep;

                using (var pen = new Pen(
                    done ? Color.FromArgb(107, 26, 42)
                         : Color.FromArgb(210, 205, 200), 2))
                {
                    g.DrawLine(pen, x1, centerY, x2, centerY);
                }
            }

            // ── Circles + labels ─────────────────────────────────────────
            using (var activePen   = new Pen(Color.FromArgb(107, 26, 42), 2))
            using (var inactivePen = new Pen(Color.FromArgb(200, 195, 190), 1.5f))
            using (var fontNum     = new Font("Segoe UI", 9f,   FontStyle.Regular, GraphicsUnit.Point))
            using (var fontNumBold = new Font("Segoe UI", 9f,   FontStyle.Bold,    GraphicsUnit.Point))
            using (var fontLbl     = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point))
            using (var fontLblBold = new Font("Segoe UI", 8.5f, FontStyle.Bold,    GraphicsUnit.Point))
            using (var sfCenter    = new StringFormat())
            {
                sfCenter.Alignment     = StringAlignment.Center;
                sfCenter.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < count; i++)
                {
                    int step    = i + 1;
                    var rect    = new RectangleF(cx[i] - circleR, centerY - circleR, circleD, circleD);
                    var lblRect = new RectangleF(cx[i] - 70, labelY, 140, 20);

                    bool isActive = step == _activeStep;
                    bool isPast   = step <  _activeStep;

                    if (isActive)
                    {
                        g.FillEllipse(Brushes.White, rect);
                        g.DrawEllipse(activePen, rect);

                        using (var numBrush = new SolidBrush(Color.FromArgb(107, 26, 42)))
                            g.DrawString(step.ToString(), fontNumBold, numBrush, rect, sfCenter);

                        using (var lblBrush = new SolidBrush(Color.FromArgb(107, 26, 42)))
                            g.DrawString(_labels[i], fontLblBold, lblBrush, lblRect, sfCenter);
                    }
                    else if (isPast)
                    {
                        using (var pastFill = new SolidBrush(Color.FromArgb(107, 26, 42)))
                            g.FillEllipse(pastFill, rect);

                        g.DrawString(step.ToString(), fontNumBold, Brushes.White, rect, sfCenter);

                        using (var lblBrush = new SolidBrush(Color.FromArgb(80, 75, 70)))
                            g.DrawString(_labels[i], fontLbl, lblBrush, lblRect, sfCenter);
                    }
                    else
                    {
                        g.FillEllipse(Brushes.White, rect);
                        g.DrawEllipse(inactivePen, rect);

                        using (var numBrush = new SolidBrush(Color.FromArgb(160, 155, 150)))
                            g.DrawString(step.ToString(), fontNum, numBrush, rect, sfCenter);

                        using (var lblBrush = new SolidBrush(Color.FromArgb(160, 155, 150)))
                            g.DrawString(_labels[i], fontLbl, lblBrush, lblRect, sfCenter);
                    }
                }
            }
        }
    }
}
