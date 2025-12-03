using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestartManager
{
    public partial class MainForm : Form
    {
        private Label lblTitle;
        private Label lblMessage;
        private Label lblTimer;
        private Button btnRestart;
        private Button btnPostpone;
        private System.Windows.Forms.Timer countdownTimer;
        private int remainingSeconds;
        private bool allowPostpone;

        public MainForm(string title, string message, int timeoutSeconds, bool canPostpone)
        {
            // Initialize Component manually to avoid Designer complexity
            InitializeCustomComponent();

            this.Text = "IT Policy - System Restart";
            lblTitle.Text = title;
            lblMessage.Text = message;
            remainingSeconds = timeoutSeconds;
            allowPostpone = canPostpone;

            btnPostpone.Enabled = allowPostpone;
            btnPostpone.Visible = allowPostpone;

            UpdateTimerLabel();

            if (remainingSeconds > 0)
            {
                countdownTimer = new System.Windows.Forms.Timer();
                countdownTimer.Interval = 1000;
                countdownTimer.Tick += CountdownTimer_Tick;
                countdownTimer.Start();
            }
        }

        private void InitializeCustomComponent()
        {
            this.Size = new Size(500, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;

            lblTitle = new Label();
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(440, 40);
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkRed;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            lblMessage = new Label();
            lblMessage.Location = new Point(20, 70);
            lblMessage.Size = new Size(440, 100);
            lblMessage.Font = new Font("Segoe UI", 10);
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            this.Controls.Add(lblMessage);

            lblTimer = new Label();
            lblTimer.Location = new Point(20, 180);
            lblTimer.Size = new Size(440, 40);
            lblTimer.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTimer);

            btnRestart = new Button();
            btnRestart.Text = "Restart Now";
            btnRestart.Location = new Point(100, 240);
            btnRestart.Size = new Size(120, 40);
            btnRestart.BackColor = Color.DarkRed;
            btnRestart.ForeColor = Color.White;
            btnRestart.Click += BtnRestart_Click;
            this.Controls.Add(btnRestart);

            btnPostpone = new Button();
            btnPostpone.Text = "Postpone";
            btnPostpone.Location = new Point(260, 240);
            btnPostpone.Size = new Size(120, 40);
            btnPostpone.Click += BtnPostpone_Click;
            this.Controls.Add(btnPostpone);
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;
            UpdateTimerLabel();

            if (remainingSeconds <= 0)
            {
                countdownTimer.Stop();
                RestartLogic.Log("Countdown expired. Auto-restarting.");
                RestartLogic.ForceRestart(0);
                Application.Exit();
            }
        }

        private void UpdateTimerLabel()
        {
            if (remainingSeconds <= 0)
            {
                lblTimer.Text = "No Auto-Restart Scheduled";
                lblTimer.ForeColor = Color.Black;
                return;
            }

            TimeSpan ts = TimeSpan.FromSeconds(remainingSeconds);
            lblTimer.Text = $"Auto-Restart in: {ts.Minutes:D2}:{ts.Seconds:D2}";
            
            // Flash color if critical
            if (remainingSeconds < 60 && remainingSeconds % 2 == 0)
                lblTimer.ForeColor = Color.Red;
            else
                lblTimer.ForeColor = Color.Black;
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            RestartLogic.Log("User clicked Restart Now.");
            RestartLogic.ForceRestart(0);
            Application.Exit();
        }

        private void BtnPostpone_Click(object sender, EventArgs e)
        {
            if (allowPostpone)
            {
                RestartLogic.Log("User postponed restart.");
                Application.Exit();
            }
        }

        // Prevent closing via X button unless it's a postpone action
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (allowPostpone)
                {
                    RestartLogic.Log("User closed window (Postponed).");
                }
                else
                {
                    e.Cancel = true;
                    MessageBox.Show("A mandatory restart is required. You cannot close this window.", "Restart Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            base.OnFormClosing(e);
        }
    }
}
