using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    public partial class ProgressForm : Form
    {
        private Panel pnlTrack = null!;
        private Panel pnlProgress = null!;
        private System.Windows.Forms.Timer? animationTimer;
        private CancellationTokenSource? _cancellationTokenSource;
        private float currentWidth;
        private float targetWidth;

        public event EventHandler? CancelRequested;

        public ProgressForm()
        {
            InitializeComponent();
            ConfigureProgressBar();
        }

        private void ConfigureProgressBar()
        {
            pnlTrack = new Panel
            {
                Size = new Size(460, 8),
                Location = new Point(20, 58),
                BackColor = Color.FromArgb(243, 244, 246),
                Parent = this
            };

            pnlProgress = new Panel
            {
                Height = 8,
                Width = 0,
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(59, 130, 246),
                Parent = pnlTrack
            };

            animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        public void AttachCancellation(CancellationTokenSource cts)
        {
            _cancellationTokenSource = cts;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
        }

        public IProgress<ProgressReport> CreateProgress()
        {
            return new Progress<ProgressReport>(report =>
            {
                if (IsDisposed)
                {
                    return;
                }

                if (report.Total > 0)
                {
                    UpdateProgress(report.Current, report.Total, report.FileName);
                }
                else if (!string.IsNullOrWhiteSpace(report.Status))
                {
                    UpdateStatus(report.Status);
                }
            });
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (Math.Abs(currentWidth - targetWidth) > 0.1f)
            {
                currentWidth += (targetWidth - currentWidth) * 0.15f;
                pnlProgress.Width = (int)currentWidth;
            }
            else
            {
                pnlProgress.Width = (int)targetWidth;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var pen = new Pen(Color.FromArgb(229, 231, 235), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        public void UpdateProgress(int current, int total, string filename)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                Invoke(() => UpdateProgress(current, total, filename));
                return;
            }

            float percentage = total > 0 ? Math.Clamp((float)current / total, 0f, 1f) : 0f;
            targetWidth = pnlTrack.Width * percentage;

            lblProgress.Text = $"Procesando... {Math.Round(percentage * 100)}%";
            lblFile.Text = filename;

            lblProgress.Update();
            lblFile.Update();
        }

        public void UpdateStatus(string status)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                Invoke(() => UpdateStatus(status));
                return;
            }

            lblProgress.Text = status;
            lblProgress.Update();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            UpdateStatus("Cancelando...");
            _cancellationTokenSource?.Cancel();
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CleanupTimer();
            base.OnFormClosed(e);
        }

        private void CleanupTimer()
        {
            if (animationTimer != null)
            {
                animationTimer.Stop();
                animationTimer.Tick -= AnimationTimer_Tick;
                animationTimer.Dispose();
                animationTimer = null;
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x84)
            {
                m.Result = (IntPtr)0x2;
            }
        }
    }
}
