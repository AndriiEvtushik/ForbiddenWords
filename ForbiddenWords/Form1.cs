using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace ForbiddenWords
{
    public partial class Form1 : Form
    {
        private ScannerService scanner = new();
        private int processedFiles = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void btnLoadWords_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
                txtWords.Text = File.ReadAllText(ofd.FileName);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
                txtOutputFolder.Text = fbd.SelectedPath;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            processedFiles = 0;
            progressBarFiles.Value = 0;
            dgvResults.Rows.Clear();

            var words = txtWords.Text.Split(new[] { ',', ' ', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries);

            await scanner.StartAsync(words, txtOutputFolder.Text, UpdateProgress);

            foreach (var r in scanner.Results)
                dgvResults.Rows.Add(r.FilePath, r.Size, r.Replacements);

            ReportBuilder.Build(scanner.Results,
                Path.Combine(txtOutputFolder.Text, "report.txt"));
        }

        private void UpdateProgress(int step)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<int>(UpdateProgress), step);
                return;
            }

            processedFiles += step;
            progressBarFiles.Value =
                Math.Min(progressBarFiles.Value + 1, progressBarFiles.Maximum);

            lblProgress.Text = $"Processed: {processedFiles}";
        }

        private void btnPause_Click(object sender, EventArgs e) => scanner.Pause();
        private void btnResume_Click(object sender, EventArgs e) => scanner.Resume();
        private void btnStop_Click(object sender, EventArgs e) => scanner.Stop();
    }
}
