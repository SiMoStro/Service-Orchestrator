using ServiceOrchestrator;
using System.Diagnostics;

namespace SvcOktTester
{
    public partial class MainForm : Form
    {

        System.Windows.Forms.Timer _timer;

        public MainForm()
        {
            InitializeComponent();

            Orchestrator.Instance.Initialize();

            _timer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            _timer.Tick += _timer_Tick;
            _timer.Start();
        }

        private void _timer_Tick(object? sender, EventArgs e)
        {
            var stats = Orchestrator.Instance.HttpServerStats;
            w_lblConnections.Text = stats.ConnectionsCount.ToString();
            w_lblBytesIn.Text = stats.BytesReceived.ToString();
            w_lblZeroBytesConnections.Text = stats.ZeroBytesReadCount.ToString();
            w_lblTimeOut.Text = stats.TimeoutReadErrorCount.ToString();
            w_lblConnExcpt.Text = stats.ClientExceptionCount.ToString();
        }

        private void w_btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void w_btnLogs_Click(object sender, EventArgs e)
        {
            string lfn = Orchestrator.Instance.GetLogFilename();
            if (File.Exists(lfn))
            {
                Process.Start("notepad.exe", lfn);
            }
        }
    }
}
